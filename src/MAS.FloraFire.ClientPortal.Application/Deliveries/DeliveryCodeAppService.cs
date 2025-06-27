using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Localization;
using MAS.FloraFire.ClientPortal.Logs;
using MAS.FloraFire.ClientPortal.Permissions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace MAS.FloraFire.ClientPortal.Deliveries;

public class DeliveryCodeAppService
    : CrudAppService<
        DeliveryCode,
        DeliveryCodeDto,
        Guid,
        FilterPagedAndSortedDeliveryCodeResultRequestDto,
        CreateOrUpdateDeliveryCodeDto
    >,
        IDeliveryCodeAppService
{
    #region Fields

    private readonly IAuditLogAppService _auditLogAppService;
    private readonly IStringLocalizer<ClientPortalResource> _stringLocalizer;

    #endregion

    #region Ctor

    public DeliveryCodeAppService(
        IRepository<DeliveryCode, Guid> repository,
        IAuditLogAppService auditLogAppService,
        IStringLocalizer<ClientPortalResource> stringLocalizer
    )
        : base(repository)
    {
        GetPolicyName = ClientPortalPermissions.DeliveryCodes.Default;
        GetListPolicyName = ClientPortalPermissions.DeliveryCodes.Default;
        CreatePolicyName = ClientPortalPermissions.DeliveryCodes.CreateAndEdit;
        UpdatePolicyName = ClientPortalPermissions.DeliveryCodes.CreateAndEdit;
        DeletePolicyName = ClientPortalPermissions.DeliveryCodes.Delete;
        _auditLogAppService = auditLogAppService;
        _stringLocalizer = stringLocalizer;
    }

    #endregion

    #region Methods
    public override async Task<PagedResultDto<DeliveryCodeDto>> GetListAsync(
        FilterPagedAndSortedDeliveryCodeResultRequestDto input
    )
    {
        await CheckGetListPolicyAsync();

        var query = await Repository.GetQueryableAsync();

        if (!string.IsNullOrEmpty(input.Code))
        {
            query = query.Where(e => e.Code.Contains(input.Code));
        }

        if (input.StatusCategoryId != 0)
        {
            query = query.Where(e => (int)e.StatusCategory == input.StatusCategoryId);
        }

        var totalCount = await query.CountAsync();
        var items = await query
            .OrderBy(input.Sorting ?? $"{nameof(DeliveryCode.CreationTime)} DESC")
            .PageBy(input.SkipCount, input.MaxResultCount)
            .ToListAsync();

        return new PagedResultDto<DeliveryCodeDto>(
            totalCount,
            ObjectMapper.Map<List<DeliveryCode>, List<DeliveryCodeDto>>(items)
        );
    }

    public override async Task<DeliveryCodeDto> CreateAsync(CreateOrUpdateDeliveryCodeDto input)
    {
        var deliveryCodeDto = await base.CreateAsync(input);

        await _auditLogAppService.InsertAuditLogAsync(
            LogTypes.AuditLogType.Delivery,
            "Delivery Code Created",
            "Delivery",
            deliveryCodeDto.Id
        );

        return deliveryCodeDto;
    }

    public override async Task<DeliveryCodeDto> UpdateAsync(
        Guid id,
        CreateOrUpdateDeliveryCodeDto input
    )
    {
        var deliveryCodeDto = await base.UpdateAsync(id, input);

        await _auditLogAppService.InsertAuditLogAsync(
            LogTypes.AuditLogType.Delivery,
            "Delivery Code Updated",
            "Delivery",
            deliveryCodeDto.Id
        );

        return deliveryCodeDto;
    }

    public override async Task DeleteAsync(Guid id)
    {
        await CheckDeletePolicyAsync();

        var deliveryCode = await Repository.FirstOrDefaultAsync(e => e.Id == id);

        if (deliveryCode is null)
        {
            throw new UserFriendlyException(
                _stringLocalizer["DeliveryCode:DeliveryCodeNotFoundException"]
            );
        }

        await base.DeleteAsync(id);

        await _auditLogAppService.InsertAuditLogAsync(
            LogTypes.AuditLogType.Delivery,
            "Delivery Code Deleted",
            "Delivery",
            deliveryCode.Id
        );
    }

    #endregion
}
