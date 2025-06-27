using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Permissions;
using Microsoft.EntityFrameworkCore;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace MAS.FloraFire.ClientPortal.SalesCommissions;

[RemoteService(isEnabled: false)]
public class CommissionOnLocalOrderAppService
    : CrudAppService<
        CommissionOnLocalOrder,
        CommissionOnLocalOrderDto,
        Guid,
        PagedAndSortedResultRequestDto,
        CreateUpdateCommissionOnLocalOrderDto
    >,
        ICommissionOnLocalOrderAppService
{
    public CommissionOnLocalOrderAppService(IRepository<CommissionOnLocalOrder, Guid> repository)
        : base(repository)
    {
        GetPolicyName = ClientPortalPermissions.Commissions.Default;
        GetListPolicyName = ClientPortalPermissions.Commissions.Default;
        CreatePolicyName = ClientPortalPermissions.Commissions.Edit;
        UpdatePolicyName = ClientPortalPermissions.Commissions.Edit;
        DeletePolicyName = ClientPortalPermissions.Commissions.Default;
    }

    [RemoteService(isEnabled: false)]
    public async Task<IList<CommissionOnLocalOrderDto>> CreateListAsync(
        Guid commissionId,
        IList<CreateUpdateCommissionOnLocalOrderDto> input
    )
    {
        var commissionOnLocalOrders = input
            .Select(x =>
            {
                var commissionOnLocalOrder = ObjectMapper.Map<
                    CreateUpdateCommissionOnLocalOrderDto,
                    CommissionOnLocalOrder
                >(x);
                commissionOnLocalOrder.CommissionId = commissionId;
                return commissionOnLocalOrder;
            })
            .ToList();

        await Repository.InsertManyAsync(commissionOnLocalOrders);

        return ObjectMapper.Map<List<CommissionOnLocalOrder>, List<CommissionOnLocalOrderDto>>(
            commissionOnLocalOrders
        );
    }

    public async Task<IList<CommissionOnLocalOrderDto>> UpdateListAsync(
        Guid commissionId,
        IList<CommissionOnLocalOrderDto> input
    )
    {
        var query = await Repository.GetQueryableAsync();
        var existingLocalOrderCommissions = await query
            .Where(c => c.CommissionId == commissionId)
            .AsNoTracking()
            .ToListAsync();
        var commissionsToCreate = new List<CommissionOnLocalOrder>();
        var commissionsToUpdate = new List<CommissionOnLocalOrder>();

        var commissionOnLocalOrders = input
            .Select(x =>
            {
                var commissionOnLocalOrder = ObjectMapper.Map<
                    CommissionOnLocalOrderDto,
                    CommissionOnLocalOrder
                >(x);
                commissionOnLocalOrder.CommissionId = commissionId;
                return commissionOnLocalOrder;
            })
            .ToList();

        foreach (var item in commissionOnLocalOrders)
        {
            var existingLocalOrderCommission = existingLocalOrderCommissions.FirstOrDefault(c =>
                c.Id == item.Id
            );

            if (existingLocalOrderCommission != null)
            {
                commissionsToUpdate.Add(item);
                existingLocalOrderCommissions.Remove(existingLocalOrderCommission);
                continue;
            }

            commissionsToCreate.Add(item);
        }

        await Repository.InsertManyAsync(commissionsToCreate);
        await Repository.UpdateManyAsync(commissionsToUpdate);
        await Repository.DeleteManyAsync(existingLocalOrderCommissions);

        var createdDtos = ObjectMapper.Map<
            List<CommissionOnLocalOrder>,
            List<CommissionOnLocalOrderDto>
        >(commissionsToCreate);
        var updatedDtos = ObjectMapper.Map<
            List<CommissionOnLocalOrder>,
            List<CommissionOnLocalOrderDto>
        >(commissionsToUpdate);

        var resultDtos = createdDtos
            .Concat(updatedDtos)
            .OrderBy(c => c.LocalOrderMinValue)
            .ToList();
        return resultDtos;
    }

    public async Task<IList<CommissionOnLocalOrderDto>> GetListByCommissionIdAsync(
        Guid commissionId
    )
    {
        var query = await Repository.GetQueryableAsync();
        var localOrderCommissions = await query
            .Where(lc => lc.CommissionId == commissionId)
            .OrderBy(lc => lc.LocalOrderMinValue)
            .AsNoTracking()
            .ToListAsync();

        return ObjectMapper.Map<List<CommissionOnLocalOrder>, List<CommissionOnLocalOrderDto>>(
            localOrderCommissions
        );
    }
}
