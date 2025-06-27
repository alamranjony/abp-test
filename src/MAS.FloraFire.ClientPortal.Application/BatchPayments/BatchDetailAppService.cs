using System;
using System.Linq;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Customers;
using MAS.FloraFire.ClientPortal.Defaults;
using MAS.FloraFire.ClientPortal.Discounts;
using MAS.FloraFire.ClientPortal.Localization;
using MAS.FloraFire.ClientPortal.Permissions;
using MAS.FloraFire.ClientPortal.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Volo.Abp;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace MAS.FloraFire.ClientPortal.BatchPayments;

public class BatchDetailAppService
    : CrudAppService<
        BatchDetail,
        BatchDetailDto,
        Guid,
        FilterPagedAndSortedResultRequestDto,
        CreateUpdateBatchDetailDto
    >,
        IBatchDetailAppService
{
    private readonly IStringLocalizer<ClientPortalResource> _stringLocalizer;
    private readonly IRepository<BatchDetail, Guid> _batchDetailRepository;
    private readonly IRepository<Customer, Guid> _customerRepository;

    public BatchDetailAppService(
        IRepository<BatchDetail, Guid> batchDetailRepository,
        IStringLocalizer<ClientPortalResource> stringLocalizer,
        IRepository<Customer, Guid> customerRepository
    )
        : base(batchDetailRepository)
    {
        GetPolicyName = ClientPortalPermissions.BatchDetails.Default;
        GetListPolicyName = ClientPortalPermissions.BatchDetails.Default;
        CreatePolicyName = ClientPortalPermissions.BatchDetails.CreateAndEdit;
        UpdatePolicyName = ClientPortalPermissions.BatchDetails.CreateAndEdit;
        DeletePolicyName = ClientPortalPermissions.BatchDetails.Delete;

        _stringLocalizer = stringLocalizer;
        _batchDetailRepository = batchDetailRepository;
        _customerRepository = customerRepository;
    }

    public override async Task<BatchDetailDto> CreateAsync(CreateUpdateBatchDetailDto input)
    {
        await CheckCreatePolicyAsync();

        var batchDetail = ObjectMapper.Map<CreateUpdateBatchDetailDto, BatchDetail>(input);

        var nextBatchNo = await GetNextBatchNoAsync();
        _ = int.TryParse(nextBatchNo, out var parsedNumber);
        batchDetail.BatchNo = parsedNumber;
        batchDetail.DueAmount = input.BatchTotalAmount - input.FulfilledAmount;
        await _batchDetailRepository.InsertAsync(batchDetail);

        var batchDetailDto = ObjectMapper.Map<BatchDetail, BatchDetailDto>(batchDetail);

        return batchDetailDto;
    }

    public override async Task<BatchDetailDto> UpdateAsync(
        Guid id,
        CreateUpdateBatchDetailDto input
    )
    {
        await CheckUpdatePolicyAsync();

        var batchDetail = await _batchDetailRepository.GetAsync(id);
        if (batchDetail is null)
            throw new UserFriendlyException(
                _stringLocalizer["BatchHouseAccountPayment:BatchDetailNotFound"]
            );

        ObjectMapper.Map(input, batchDetail);

        await _batchDetailRepository.UpdateAsync(batchDetail);

        return ObjectMapper.Map<BatchDetail, BatchDetailDto>(batchDetail);
    }

    public override async Task DeleteAsync(Guid id)
    {
        await CheckDeletePolicyAsync();
        await _batchDetailRepository.DeleteAsync(id);
    }

    [Authorize(ClientPortalPermissions.BatchDetails.Default)]
    public async Task<string> GetNextBatchNoAsync()
    {
        var query = await Repository.GetQueryableAsync();

        var lastBatchNo = await query
            .Select(x => x.BatchNo)
            .OrderByDescending(x => x)
            .FirstOrDefaultAsync();

        var nextBatchNumber = lastBatchNo + 1;

        return nextBatchNumber.ToString(FinancialTransactionDefaults.BatchNumberLengthFormat);
    }

    [Authorize(ClientPortalPermissions.BatchDetails.Default)]
    public async Task<BatchDetailDto?> GetBatchDetailByBatchNoAsync(string batchNo)
    {
        var batchDetailQuery = await _batchDetailRepository.GetQueryableAsync();
        var customerQuery = await _customerRepository.GetQueryableAsync();

        if (!int.TryParse(batchNo, out var parsedBatchNo))
            throw new UserFriendlyException(_stringLocalizer["InvalidBatchNumber"]);

        var result = await (
            from batchDetail in batchDetailQuery
            where batchDetail.BatchNo == parsedBatchNo
            select new BatchDetailDto
            {
                Id = batchDetail.Id,
                BatchNo = batchDetail.BatchNo.ToString(
                    FinancialTransactionDefaults.BatchNumberLengthFormat
                ),
                BatchTotalAmount = batchDetail.BatchTotalAmount,
                FulfilledAmount = batchDetail.FulfilledAmount,
                DueAmount = batchDetail.DueAmount,
                TransactionDate = batchDetail.TransactionDate,
                PaymentTransactionCodeId = batchDetail.PaymentTransactionCodeId,
                StoreId = batchDetail.StoreId,
                BatchAccounts = (
                    from batchAccount in batchDetail.BatchAccounts
                    join customer in customerQuery
                        on batchAccount.CustomerNo equals customer.CustomerId
                    select new BatchAccountDto
                    {
                        Id = batchAccount.Id,
                        CustomerNo = batchAccount
                            .CustomerNo.ToString()
                            .PadLeft(
                                CustomerDefaults.CustomerIdLength,
                                CustomerDefaults.PaddingChar
                            ),
                        CheckNo = batchAccount.CheckNo,
                        CardNo = batchAccount.CardNo,
                        PaymentAmount = batchAccount.PaymentAmount,
                        TotalAppliedAmount = batchAccount.TotalAppliedAmount,
                        Note = batchAccount.Note,
                        CustomerName = customer.Name,
                    }
                ).ToList(),
            }
        ).FirstOrDefaultAsync();

        if (result is null)
            throw new UserFriendlyException(
                _stringLocalizer["BatchHouseAccountPayment:BatchDetailNotFound"]
            );

        return result;
    }

    [Authorize(ClientPortalPermissions.BatchDetails.CreateAndEdit)]
    public async Task<BatchDetailDto> SyncBatchBalanceDetailsAsync(
        Guid batchDetailId,
        decimal totalAppliedAmount
    )
    {
        var batchDetail = await _batchDetailRepository.FindAsync(x => x.Id == batchDetailId);
        if (batchDetail is null)
            throw new UserFriendlyException(
                _stringLocalizer["BatchHouseAccountPayment:BatchDetailNotFound"]
            );

        batchDetail.FulfilledAmount = totalAppliedAmount;
        batchDetail.DueAmount = batchDetail.BatchTotalAmount - batchDetail.FulfilledAmount;

        return ObjectMapper.Map<BatchDetail, BatchDetailDto>(batchDetail);
    }
}
