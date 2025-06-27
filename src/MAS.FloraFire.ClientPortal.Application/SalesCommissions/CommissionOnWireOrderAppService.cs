using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Permissions;
using Microsoft.EntityFrameworkCore;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace MAS.FloraFire.ClientPortal.SalesCommissions;

[RemoteService(isEnabled: false)]
public class CommissionOnWireOrderAppService
    : CrudAppService<
        CommissionOnWireOrder,
        CommissionOnWireOrderDto,
        Guid,
        PagedAndSortedResultRequestDto,
        CreateUpdateCommissionOnWireOrderDto
    >,
        ICommissionOnWireOrderAppService
{
    public CommissionOnWireOrderAppService(IRepository<CommissionOnWireOrder, Guid> repository)
        : base(repository)
    {
        GetPolicyName = ClientPortalPermissions.Commissions.Default;
        GetListPolicyName = ClientPortalPermissions.Commissions.Default;
        CreatePolicyName = ClientPortalPermissions.Commissions.Edit;
        UpdatePolicyName = ClientPortalPermissions.Commissions.Edit;
        DeletePolicyName = ClientPortalPermissions.Commissions.Default;
    }

    public async Task<IList<CommissionOnWireOrderDto>> CreateListAsync(
        Guid commissionId,
        IList<CreateUpdateCommissionOnWireOrderDto> input
    )
    {
        var commissionOnWireOrders = input
            .Select(x =>
            {
                var commissionOnWireOrder = ObjectMapper.Map<
                    CreateUpdateCommissionOnWireOrderDto,
                    CommissionOnWireOrder
                >(x);
                commissionOnWireOrder.CommissionId = commissionId;
                return commissionOnWireOrder;
            })
            .ToList();

        await Repository.InsertManyAsync(commissionOnWireOrders);

        return ObjectMapper.Map<List<CommissionOnWireOrder>, List<CommissionOnWireOrderDto>>(
            commissionOnWireOrders
        );
    }

    public async Task<IList<CommissionOnWireOrderDto>> UpdateListAsync(
        Guid commissionId,
        IList<CommissionOnWireOrderDto> input
    )
    {
        var query = await Repository.GetQueryableAsync();
        var existingWireOrderCommissions = await query
            .Where(c => c.CommissionId == commissionId)
            .AsNoTracking()
            .ToListAsync();
        var commissionsToCreate = new List<CommissionOnWireOrder>();
        var commissionsToUpdate = new List<CommissionOnWireOrder>();

        var commissionOnWireOrders = input
            .Select(x =>
            {
                var commissionOnWireOrder = ObjectMapper.Map<
                    CommissionOnWireOrderDto,
                    CommissionOnWireOrder
                >(x);
                commissionOnWireOrder.CommissionId = commissionId;
                return commissionOnWireOrder;
            })
            .ToList();

        foreach (var item in commissionOnWireOrders)
        {
            var existingCommission = existingWireOrderCommissions.FirstOrDefault(c =>
                c.Id == item.Id
            );

            if (existingCommission != null)
            {
                commissionsToUpdate.Add(item);
                existingWireOrderCommissions.Remove(existingCommission);
                continue;
            }

            commissionsToCreate.Add(item);
        }

        await Repository.InsertManyAsync(commissionsToCreate);
        await Repository.UpdateManyAsync(commissionsToUpdate);
        await Repository.DeleteManyAsync(existingWireOrderCommissions);

        var createdDtos = ObjectMapper.Map<
            List<CommissionOnWireOrder>,
            List<CommissionOnWireOrderDto>
        >(commissionsToCreate);
        var updatedDtos = ObjectMapper.Map<
            List<CommissionOnWireOrder>,
            List<CommissionOnWireOrderDto>
        >(commissionsToUpdate);

        var resultDtos = createdDtos.Concat(updatedDtos).OrderBy(c => c.WireOrderMinValue).ToList();
        return resultDtos;
    }

    public async Task<IList<CommissionOnWireOrderDto>> GetListByCommissionIdAsync(Guid commissionId)
    {
        var query = await Repository.GetQueryableAsync();
        var wireOrderCommissions = await query
            .Where(c => c.CommissionId == commissionId)
            .OrderBy(c => c.WireOrderMinValue)
            .AsNoTracking()
            .ToListAsync();

        return ObjectMapper.Map<List<CommissionOnWireOrder>, List<CommissionOnWireOrderDto>>(
            wireOrderCommissions
        );
    }
}
