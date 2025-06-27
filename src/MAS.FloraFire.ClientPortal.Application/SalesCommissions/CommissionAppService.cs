using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Permissions;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace MAS.FloraFire.ClientPortal.SalesCommissions;

public class CommissionAppService
    : CrudAppService<
        Commission,
        CommissionDto,
        Guid,
        PagedAndSortedResultRequestDto,
        CreateUpdateCommissionDto
    >,
        ICommissionAppService
{
    private readonly ICommissionOnLocalOrderAppService _commissionOnLocalOrderAppService;
    private readonly ICommissionOnWireOrderAppService _commissionOnWireOrderAppService;

    public CommissionAppService(
        IRepository<Commission, Guid> repository,
        ICommissionOnLocalOrderAppService commissionOnLocalOrderAppService,
        ICommissionOnWireOrderAppService commissionOnWireOrderAppService
    )
        : base(repository)
    {
        GetPolicyName = ClientPortalPermissions.Commissions.Default;
        GetListPolicyName = ClientPortalPermissions.Commissions.Default;
        CreatePolicyName = ClientPortalPermissions.Commissions.Edit;
        UpdatePolicyName = ClientPortalPermissions.Commissions.Edit;
        DeletePolicyName = ClientPortalPermissions.Commissions.Default;
        _commissionOnLocalOrderAppService = commissionOnLocalOrderAppService;
        _commissionOnWireOrderAppService = commissionOnWireOrderAppService;
    }

    public override async Task<CommissionDto> CreateAsync(CreateUpdateCommissionDto input)
    {
        var createdCommissionDto = await base.CreateAsync(input);

        createdCommissionDto.CommissionOnLocalOrderDtos =
            await _commissionOnLocalOrderAppService.CreateListAsync(
                createdCommissionDto.Id,
                ObjectMapper.Map<
                    IList<CommissionOnLocalOrderDto>,
                    IList<CreateUpdateCommissionOnLocalOrderDto>
                >(input.CommissionOnLocalOrderDtos)
            );

        createdCommissionDto.CommissionOnWireOrderDtos =
            await _commissionOnWireOrderAppService.CreateListAsync(
                createdCommissionDto.Id,
                ObjectMapper.Map<
                    IList<CommissionOnWireOrderDto>,
                    IList<CreateUpdateCommissionOnWireOrderDto>
                >(input.CommissionOnWireOrderDtos)
            );

        return createdCommissionDto;
    }

    public override async Task<CommissionDto> UpdateAsync(Guid id, CreateUpdateCommissionDto input)
    {
        var updatedCommissionDto = await base.UpdateAsync(id, input);

        updatedCommissionDto.CommissionOnLocalOrderDtos =
            await _commissionOnLocalOrderAppService.UpdateListAsync(
                updatedCommissionDto.Id,
                input.CommissionOnLocalOrderDtos
            );
        updatedCommissionDto.CommissionOnWireOrderDtos =
            await _commissionOnWireOrderAppService.UpdateListAsync(
                updatedCommissionDto.Id,
                input.CommissionOnWireOrderDtos
            );

        return updatedCommissionDto;
    }

    public async Task<CommissionDto?> GetCommissionByEmployeeIdAsync(CommissionFilter filter)
    {
        var commission = await Repository.FirstOrDefaultAsync(c =>
            c.EmployeeId == filter.EmployeeId
        );

        if (commission is null)
            return null;

        var commissionDto = ObjectMapper.Map<Commission, CommissionDto>(commission);
        commissionDto.CommissionOnLocalOrderDtos =
            await _commissionOnLocalOrderAppService.GetListByCommissionIdAsync(commission.Id);
        commissionDto.CommissionOnWireOrderDtos =
            await _commissionOnWireOrderAppService.GetListByCommissionIdAsync(commission.Id);

        return commissionDto;
    }
}
