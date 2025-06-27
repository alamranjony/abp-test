using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Localization;
using MAS.FloraFire.ClientPortal.Logs;
using MAS.FloraFire.ClientPortal.Permissions;
using MAS.FloraFire.ClientPortal.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Timing;

namespace MAS.FloraFire.ClientPortal.Discounts;

public class DiscountAppService
    : CrudAppService<
        Discount,
        DiscountDto,
        Guid,
        FilterPagedAndSortedResultRequestDto,
        CreateUpdateDiscountDto
    >,
        IDiscountAppService
{
    private readonly IStringLocalizer<ClientPortalResource> _stringLocalizer;
    private readonly IClock _clock;
    private readonly IAuditLogAppService _auditLogAppService;

    public DiscountAppService(
        IRepository<Discount, Guid> repository,
        IStringLocalizer<ClientPortalResource> stringLocalizer,
        IClock clock,
        IAuditLogAppService auditLogAppService
    )
        : base(repository)
    {
        GetPolicyName = ClientPortalPermissions.Discounts.Default;
        GetListPolicyName = ClientPortalPermissions.Discounts.Default;
        CreatePolicyName = ClientPortalPermissions.Discounts.CreateAndEdit;
        UpdatePolicyName = ClientPortalPermissions.Discounts.CreateAndEdit;
        DeletePolicyName = ClientPortalPermissions.Discounts.Delete;
        _stringLocalizer = stringLocalizer;
        _clock = clock;
        _auditLogAppService = auditLogAppService;
    }

    [Authorize(ClientPortalPermissions.Discounts.Default)]
    public override async Task<PagedResultDto<DiscountDto>> GetListAsync(
        FilterPagedAndSortedResultRequestDto input
    )
    {
        var query = await Repository.GetQueryableAsync();

        if (!string.IsNullOrEmpty(input.Filter))
            query = query.Where(x => x.DiscountCode.Contains(input.Filter));

        var totalCount = await query.CountAsync();
        var items = await query
            .OrderBy(input.Sorting ?? nameof(Discount.CreationTime))
            .PageBy(input.SkipCount, input.MaxResultCount)
            .ToListAsync();

        return new PagedResultDto<DiscountDto>(
            totalCount,
            ObjectMapper.Map<List<Discount>, List<DiscountDto>>(items)
        );
    }

    [CustomAuthorize(
        ClientPortalPermissions.Discounts.Default,
        ClientPortalPermissions.Orders.CreateAndEdit
    )]
    public async Task<List<DiscountDto>> GetApplicableDiscountCodes()
    {
        var query = await Repository.GetQueryableAsync();

        var discountDtos = await query
            .Where(x =>
                x.DiscountStatus == DiscountStatus.Active
                && x.StartDate <= _clock.Now.Date
                && _clock.Now.Date <= x.EndDate
            )
            .Select(x => ObjectMapper.Map<Discount, DiscountDto>(x))
            .ToListAsync();

        return discountDtos;
    }

    [Authorize(ClientPortalPermissions.Discounts.CreateAndEdit)]
    public override async Task<DiscountDto> CreateAsync(CreateUpdateDiscountDto input)
    {
        input.DiscountCode = input.DiscountCode.Trim();

        var discountQuery = await Repository.GetQueryableAsync();
        var discountExist = await discountQuery.AnyAsync(x =>
            x.DiscountCode.ToUpper() == input.DiscountCode.ToUpper()
        );

        if (discountExist)
            throw new UserFriendlyException(
                _stringLocalizer["Discounts:DiscountAlreadyExistException"]
            );

        input.StartDate = input.StartDate.Date;
        input.EndDate = input.EndDate.Date;

        var discountDto = await base.CreateAsync(input);

        await _auditLogAppService.InsertAuditLogAsync(
            LogTypes.AuditLogType.Discount,
            "Discount Created",
            "Discount",
            discountDto.Id
        );

        return discountDto;
    }

    [Authorize(ClientPortalPermissions.Discounts.CreateAndEdit)]
    public override async Task<DiscountDto> UpdateAsync(Guid id, CreateUpdateDiscountDto input)
    {
        var discountQuery = await Repository.GetQueryableAsync();
        var discount = await discountQuery.FirstOrDefaultAsync(x => x.Id == id);

        if (discount is null)
            throw new UserFriendlyException(
                _stringLocalizer["Discounts:DiscountNotFoundException"]
            );

        discount.StartDate = input.StartDate.Date;
        discount.EndDate = input.EndDate.Date;
        discount.DiscountAmount = input.DiscountAmount;
        discount.DiscountStatus = input.DiscountStatus;
        discount.DiscountApplicationType = input.DiscountApplicationType;
        discount.DiscountType = input.DiscountType;
        discount.Description = input.Description;
        discount.TenantId = CurrentTenant.Id;

        discount = await Repository.UpdateAsync(discount, true);

        await _auditLogAppService.InsertAuditLogAsync(
            LogTypes.AuditLogType.Discount,
            "Discount Updated",
            discount.GetType().Name,
            discount.Id
        );

        return ObjectMapper.Map<Discount, DiscountDto>(discount);
    }

    public override async Task DeleteAsync(Guid id)
    {
        await CheckDeletePolicyAsync();

        var discount = await Repository.FirstOrDefaultAsync(e => e.Id == id);
        if (discount is null)
        {
            throw new UserFriendlyException(
                _stringLocalizer["Discounts:DiscountNotFoundException"]
            );
        }

        await base.DeleteAsync(id);

        await _auditLogAppService.InsertAuditLogAsync(
            LogTypes.AuditLogType.Discount,
            "Discount Deleted",
            discount.GetType().Name,
            discount.Id
        );
    }
}
