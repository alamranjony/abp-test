using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Discounts;
using MAS.FloraFire.ClientPortal.Localization;
using MAS.FloraFire.ClientPortal.Permissions;
using MAS.FloraFire.ClientPortal.Shared;
using MAS.FloraFire.ClientPortal.TransactionTypeCategories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace MAS.FloraFire.ClientPortal.PaymentTransactionCodes;

public class PaymentTransactionCodeAppService
    : CrudAppService<
        PaymentTransactionCode,
        PaymentTransactionCodeDto,
        Guid,
        FilterPagedAndSortedResultRequestDto,
        CreateUpdatePaymentTransactionCodeDto
    >,
        IPaymentTransactionCodeAppService
{
    private readonly IStringLocalizer<ClientPortalResource> _stringLocalizer;

    public PaymentTransactionCodeAppService(
        IRepository<PaymentTransactionCode, Guid> transactionCodeRepository,
        IStringLocalizer<ClientPortalResource> stringLocalizer
    )
        : base(transactionCodeRepository)
    {
        GetPolicyName = ClientPortalPermissions.PaymentTransactionCodes.Default;
        GetListPolicyName = ClientPortalPermissions.PaymentTransactionCodes.Default;
        CreatePolicyName = ClientPortalPermissions.PaymentTransactionCodes.CreateAndEdit;
        UpdatePolicyName = ClientPortalPermissions.PaymentTransactionCodes.CreateAndEdit;
        DeletePolicyName = ClientPortalPermissions.PaymentTransactionCodes.Delete;
        _stringLocalizer = stringLocalizer;
    }

    public override async Task<PaymentTransactionCodeDto> CreateAsync(
        CreateUpdatePaymentTransactionCodeDto input
    )
    {
        await CheckCreatePolicyAsync();

        var transactionCode = await Repository.FindAsync(x =>
            x.TransactionCode == input.TransactionCode
        );
        if (transactionCode is not null)
            throw new UserFriendlyException(
                _stringLocalizer["PaymentTransactionCode:AlreadyExist"]
            );

        return await base.CreateAsync(input);
    }

    public override async Task<PaymentTransactionCodeDto> UpdateAsync(
        Guid id,
        CreateUpdatePaymentTransactionCodeDto input
    )
    {
        await CheckUpdatePolicyAsync();

        var transactionCode = await Repository.FindAsync(id);
        if (transactionCode is null)
            throw new UserFriendlyException(_stringLocalizer["PaymentTransactionCode:NotFound"]);

        var duplicateTransactionCodeExist = await Repository.AnyAsync(x =>
            x.Id != id && x.TransactionCode == input.TransactionCode
        );

        if (duplicateTransactionCodeExist)
            throw new UserFriendlyException(
                _stringLocalizer["PaymentTransactionCode:AlreadyExist"]
            );

        transactionCode = ObjectMapper.Map(input, transactionCode);

        transactionCode = await Repository.UpdateAsync(transactionCode);
        return ObjectMapper.Map<PaymentTransactionCode, PaymentTransactionCodeDto>(transactionCode);
    }

    public override async Task<PagedResultDto<PaymentTransactionCodeDto>> GetListAsync(
        FilterPagedAndSortedResultRequestDto input
    )
    {
        await CheckGetListPolicyAsync();

        var query = await Repository.GetQueryableAsync();

        if (!string.IsNullOrEmpty(input.Filter))
            query = query.Where(x =>
                x.TransactionCode.Contains(input.Filter) || x.Title.Contains(input.Filter)
            );

        var totalCount = await query.CountAsync();

        var items = await query
            .AsNoTracking()
            .OrderBy(input.Sorting ?? nameof(Discount.CreationTime))
            .PageBy(input.SkipCount, input.MaxResultCount)
            .ToListAsync();

        return new PagedResultDto<PaymentTransactionCodeDto>(
            totalCount,
            ObjectMapper.Map<List<PaymentTransactionCode>, List<PaymentTransactionCodeDto>>(items)
        );
    }

    [CustomAuthorize(
        ClientPortalPermissions.PaymentTransactionCodes.Default,
        ClientPortalPermissions.BatchDetails.Default
    )]
    public async Task<List<PaymentTransactionCodeDto>> GetActivePaymentTransactionCodesAsync()
    {
        var query = await Repository.GetQueryableAsync();

        var paymentTransactionCodes = await query
            .AsNoTracking()
            .Where(x => x.IsActive)
            .OrderBy(c => c.Title)
            .ToListAsync();

        return ObjectMapper.Map<List<PaymentTransactionCode>, List<PaymentTransactionCodeDto>>(
            paymentTransactionCodes
        );
    }
}
