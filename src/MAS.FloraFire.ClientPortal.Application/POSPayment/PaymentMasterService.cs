using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Common;
using MAS.FloraFire.ClientPortal.Customers;
using MAS.FloraFire.ClientPortal.Localization;
using MAS.FloraFire.ClientPortal.Payment;
using MAS.FloraFire.ClientPortal.PaymentHistories;
using MAS.FloraFire.ClientPortal.Permissions;
using MAS.FloraFire.ClientPortal.Transactions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using SixLabors.ImageSharp;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Uow;

namespace MAS.FloraFire.ClientPortal.POSPayment;

public class PaymentMasterService
    : CrudAppService<
        PaymentMaster,
        PaymentMasterWithDetailsDto,
        Guid,
        GetPaymentMasterListDto,
        CreateUpdatePaymentMasterDto
    >,
        IPaymentMasterService
{
    private readonly IRepository<PaymentDetail> _paymentDetailsRepository;
    private readonly IUnitOfWorkManager _unitofWorkManager;
    private readonly IRepository<FinancialTransaction> _financialTransactionRepository;
    private readonly IRepository<PaymentHistory> _paymentHistoryRepository;
    private readonly ICustomerHouseAccountAppService _customerHouseAccountAppService;
    private readonly IRepository<Customer> _customerRepository;
    private readonly IStringLocalizer<ClientPortalResource> _stringLocalizer;

    public PaymentMasterService(
        IRepository<PaymentMaster, Guid> repository,
        IRepository<PaymentDetail> paymentDetailsRepository,
        IUnitOfWorkManager unitofWorkManager,
        IRepository<FinancialTransaction> financialTransactionRepository,
        IRepository<PaymentHistory> paymentHistoryRepository,
        ICustomerHouseAccountAppService customerHouseAccountAppService,
        IRepository<Customer> customerRepository,
        IStringLocalizer<ClientPortalResource> stringLocalizer
    )
        : base(repository)
    {
        GetPolicyName = ClientPortalPermissions.SinglePayment.Default;
        GetListPolicyName = ClientPortalPermissions.SinglePayment.Default;
        CreatePolicyName = ClientPortalPermissions.SinglePayment.CreateAndEdit;
        UpdatePolicyName = ClientPortalPermissions.SinglePayment.CreateAndEdit;
        DeletePolicyName = ClientPortalPermissions.SinglePayment.Delete;

        _paymentDetailsRepository = paymentDetailsRepository;
        _unitofWorkManager = unitofWorkManager;
        _financialTransactionRepository = financialTransactionRepository;
        _paymentHistoryRepository = paymentHistoryRepository;
        _customerHouseAccountAppService = customerHouseAccountAppService;
        _customerRepository = customerRepository;
        _stringLocalizer = stringLocalizer;
    }

    public override async Task<PagedResultDto<PaymentMasterWithDetailsDto>> GetListAsync(
        GetPaymentMasterListDto input
    )
    {
        await CheckGetListPolicyAsync();

        var paymentMasterQuery = await Repository.GetQueryableAsync();
        var paymentDetailsQuery = await _paymentDetailsRepository.GetQueryableAsync();
        var customerQuery = await _customerRepository.GetQueryableAsync();

        var query =
            from master in paymentMasterQuery
            join details in paymentDetailsQuery on master.Id equals details.PaymentMasterId
            join customer in customerQuery on master.CustomerId equals customer.Id
            where !master.IsDeleted
            select new
            {
                master,
                details,
                customer,
            };

        if (!string.IsNullOrEmpty(input.Filter))
        {
            input.Filter = input.Filter.Trim();
            query = query.Where(q => q.details.TransactionNumber.Contains(input.Filter));
        }

        if (input.CustomerId.HasValue)
        {
            query = query.Where(q => q.customer.Id == input.CustomerId);
        }

        var totalCount = await query.CountAsync();

        query = query
            .OrderBy(NormalizeSorting(input.Sorting))
            .PageBy(input.SkipCount, input.MaxResultCount)
            .AsNoTracking();

        var queryResult = await AsyncExecuter.ToListAsync(query);
        var masterDetails = queryResult
            .Select(q => new PaymentMasterWithDetailsDto
            {
                Id = q.master.Id,
                DetailId = q.details.Id,
                TenantId = q.master.TenantId,
                CustomerId = q.customer.Id,
                CustomerName = q.customer.Name,
                Address = q.customer.Address1,
                PaymentTypeId = q.master.PaymentTypeId,
                TotalPaidAmount = q.master.TotalPaidAmount,
                TransactionDate = q.master.TransactionDate,
                Note = q.master.Note,
                PaymentMasterId = q.master.Id,
                TransactionNumber = q.details.TransactionNumber,
                Amount = q.details.Amount,
                PaymentStatus = q.details.PaymentStatus,
            })
            .ToList();

        return new PagedResultDto<PaymentMasterWithDetailsDto>(totalCount, masterDetails);
    }

    [Authorize(ClientPortalPermissions.SinglePayment.Default)]
    public async Task<List<PaymentDetailsDto>> GetSinglePaymentDetailsByMasterIdAsync(Guid masterId)
    {
        if (masterId == Guid.Empty)
            return [];

        var details = await (await _paymentDetailsRepository.GetQueryableAsync())
            .Where(c => c.PaymentMasterId == masterId && !c.IsDeleted)
            .AsNoTracking()
            .ToListAsync();
        return ObjectMapper.Map<List<PaymentDetail>, List<PaymentDetailsDto>>(details);
    }

    public override async Task<PaymentMasterWithDetailsDto> CreateAsync(
        CreateUpdatePaymentMasterDto input
    )
    {
        await CheckCreatePolicyAsync();

        if (input is null)
            throw new UserFriendlyException(
                _stringLocalizer["IndividualPayment:ArgumentNullException"]
            );

        var dataToSave = ObjectMapper.Map<CreateUpdatePaymentMasterDto, PaymentMaster>(input);
        var paymentDetails = ObjectMapper.Map<
            List<CreateUpdatePaymentDetailsDto>,
            List<PaymentDetail>
        >(input.PaymentDetails);

        using (var unitOfWork = _unitofWorkManager.Begin())
        {
            dataToSave = await Repository.InsertAsync(dataToSave);
            paymentDetails.ForEach(c => c.PaymentMasterId = dataToSave.Id);
            await _paymentDetailsRepository.InsertManyAsync(paymentDetails);

            if (paymentDetails.Count > 0)
            {
                await UpdateFinancialTransactionsForInvoicesAsync(paymentDetails, ActionType.Add);
                await AddPaymentHistoriesAsync(input, paymentDetails);
            }

            decimal totalAppliedBalance = input.PaymentDetails.Sum(c => c.Amount);
            decimal unAppliedBalance = input.TotalPaidAmount - totalAppliedBalance;
            if (unAppliedBalance > 0)
            {
                await AddCustomerHouseAccountBalanceAsync(input, unAppliedBalance);
            }

            await unitOfWork.CompleteAsync();
        }

        return ObjectMapper.Map<PaymentMaster, PaymentMasterWithDetailsDto>(dataToSave);
    }

    public override async Task<PaymentMasterWithDetailsDto> UpdateAsync(
        Guid id,
        CreateUpdatePaymentMasterDto input
    )
    {
        await CheckUpdatePolicyAsync();

        if (id == Guid.Empty)
            throw new UserFriendlyException(
                _stringLocalizer["IndividualPayment:ArgumentNullException"]
            );

        var existingMaster = await (await Repository.GetQueryableAsync()).FirstOrDefaultAsync(c =>
            c.Id == id && !c.IsDeleted
        );
        if (existingMaster is null)
            throw new UserFriendlyException(
                _stringLocalizer["IndividualPayment:PaymentNotFoundException"]
            );

        input.PaymentDetails = input
            .PaymentDetails.GroupBy(c => c.TransactionNumber)
            .Select(g => new CreateUpdatePaymentDetailsDto
            {
                PaymentMasterId = g.First().PaymentMasterId,
                TransactionNumber = g.Key,
                Amount = g.Sum(p => p.Amount),
                PaymentStatus = g.First().PaymentStatus,
            })
            .ToList();
        var existingDetails = await (await _paymentDetailsRepository.GetQueryableAsync())
            .Where(c => c.PaymentMasterId == id && !c.IsDeleted)
            .ToListAsync();
        var existingInvoiceWithAmount = existingDetails
            .Select(c => new PaymentDetail
            {
                TransactionNumber = c.TransactionNumber,
                Amount = c.Amount,
            })
            .ToList();

        var updatedDetails = UpsertPaymentDetails(existingDetails, input.PaymentDetails, id);

        using (var unitOfWork = _unitofWorkManager.Begin())
        {
            await _paymentDetailsRepository.UpdateManyAsync(updatedDetails.Updated);
            await _paymentDetailsRepository.InsertManyAsync(updatedDetails.New);
            await _paymentDetailsRepository.DeleteManyAsync(updatedDetails.Removed);

            if (updatedDetails.Updated.Count > 0)
            {
                await UpdateFinancialTransactionsForInvoicesAsync(
                    updatedDetails.Updated,
                    ActionType.Update,
                    existingInvoiceWithAmount
                );
                await UpdatePaymentHistoriesAsync(input, updatedDetails);
            }

            if (updatedDetails.New.Count > 0)
            {
                await UpdateFinancialTransactionsForInvoicesAsync(
                    updatedDetails.New,
                    ActionType.Add
                );
                await AddPaymentHistoriesAsync(input, updatedDetails.New);
            }

            if (updatedDetails.Removed.Count > 0)
            {
                await HandleDeletedPaymentDetailsAsync(input.PaymentTypeId, updatedDetails.Removed);
            }

            decimal totalAppliedBalance = input.PaymentDetails.Sum(c => c.Amount);
            decimal unAppliedBalance =
                input.TotalPaidAmount - (totalAppliedBalance + existingMaster.LeftAmount);
            if (unAppliedBalance > 0)
            {
                await AddCustomerHouseAccountBalanceAsync(input, unAppliedBalance);
            }
            else
            {
                if (existingMaster.LeftAmount > 0)
                {
                    await RemoveCustomerHouseAccountUnAppliedBalanceAsync(
                        input,
                        existingMaster,
                        Math.Abs(unAppliedBalance)
                    );
                }
            }

            ObjectMapper.Map(input, existingMaster);
            await Repository.UpdateAsync(existingMaster);

            await unitOfWork.CompleteAsync();
        }

        return ObjectMapper.Map<PaymentMaster, PaymentMasterWithDetailsDto>(existingMaster);
    }

    private static string NormalizeSorting(string? sorting)
    {
        if (string.IsNullOrWhiteSpace(sorting))
        {
            return $"master.{nameof(PaymentMaster.TransactionDate)} desc";
        }

        return sorting.ToLower() switch
        {
            var s when s.Contains("transactiondate") => sorting.Replace(
                "transactionDate",
                "master.transactionDate",
                StringComparison.OrdinalIgnoreCase
            ),
            var s when s.Contains("invoiceno") => sorting.Replace(
                "invoiceNo",
                "details.transactionNumber",
                StringComparison.OrdinalIgnoreCase
            ),
            var s when s.Contains("customername") => sorting.Replace(
                "customerName",
                "customer.Name",
                StringComparison.OrdinalIgnoreCase
            ),
            var s when s.Contains("amount") => sorting.Replace(
                "amount",
                "details.Amount",
                StringComparison.OrdinalIgnoreCase
            ),
            var s when s.Contains("note") => sorting.Replace(
                "note",
                "master.Note",
                StringComparison.OrdinalIgnoreCase
            ),
            _ => $"master.{sorting}",
        };
    }

    private (
        List<PaymentDetail> Updated,
        List<PaymentDetail> New,
        List<PaymentDetail> Removed
    ) UpsertPaymentDetails(
        List<PaymentDetail> existingDetails,
        List<CreateUpdatePaymentDetailsDto> newDetails,
        Guid masterId
    )
    {
        var updated = new List<PaymentDetail>();
        var newEntries = new List<PaymentDetail>();
        var removed = new List<PaymentDetail>();

        var newDetailsDictionary = newDetails.ToDictionary(d => d.TransactionNumber, d => d);

        foreach (var existing in existingDetails)
        {
            if (newDetailsDictionary.TryGetValue(existing.TransactionNumber, out var newDetail))
            {
                ObjectMapper.Map(newDetail, existing);
                updated.Add(existing);
                newDetailsDictionary.Remove(existing.TransactionNumber);
            }
            else
            {
                removed.Add(existing);
            }
        }

        foreach (var remaining in newDetailsDictionary.Values)
        {
            var newEntry = ObjectMapper.Map<CreateUpdatePaymentDetailsDto, PaymentDetail>(
                remaining
            );
            newEntry.PaymentMasterId = masterId;
            newEntries.Add(newEntry);
        }

        return (updated, newEntries, removed);
    }

    private async Task AddPaymentHistoriesAsync(
        CreateUpdatePaymentMasterDto input,
        List<PaymentDetail> paymentDetails
    )
    {
        var paymentHistories = paymentDetails.Select(c => new PaymentHistory
        {
            CustomerId = input.CustomerId,
            PaymentMethod = input.PaymentTypeId,
            CheckNumber = input.CheckNo,
            PaymentMethodAdditionalFee = input.PaymentMethodAdditionalFee ?? 0,
            ResponseCode = input.ResponseCode,
            AuthorizationCode = input.AuthorizationCode,
            ReferenceNumber = input.ReferenceNumber,
            ResponseMessage = input.ResponseMessage,
            TransactionId = input.TransactionId,
            CardType = input.CardType,
            Token = input.Token,
            CardBrandTransactionId = input.CardBrandTransactionId,
            TransactionNumber = c.TransactionNumber,
            AmountCharged = c.Amount,
        });
        await _paymentHistoryRepository.InsertManyAsync(paymentHistories);
    }

    private async Task UpdatePaymentHistoriesAsync(
        CreateUpdatePaymentMasterDto input,
        (
            List<PaymentDetail> Updated,
            List<PaymentDetail> New,
            List<PaymentDetail> Removed
        ) updatedDetails
    )
    {
        List<string> invoiceIdsToUpdate = updatedDetails
            .Updated.Select(c => c.TransactionNumber)
            .ToList();
        List<decimal> amounts = input.PaymentDetails.Select(d => d.Amount).ToList();

        var paymentHistoriesToUpdate = await (await _paymentHistoryRepository.GetQueryableAsync())
            .Where(c =>
                invoiceIdsToUpdate.Contains(c.TransactionNumber)
                && amounts.Contains(c.AmountCharged)
                && c.PaymentMethod == input.PaymentTypeId
                && !c.IsDeleted
            )
            .ToListAsync();

        foreach (var history in paymentHistoriesToUpdate)
        {
            var updatedHistory = updatedDetails.Updated.FirstOrDefault(c =>
                c.TransactionNumber == history.TransactionNumber
            );
            if (updatedHistory != null)
                history.AmountCharged = updatedHistory.Amount;
        }
    }

    private async Task DeletePaymentHistoriesAsync(
        PaymentMethod paymentMethod,
        List<string> invoices,
        List<decimal> amounts
    )
    {
        var paymentHistoriesToRemove = await (await _paymentHistoryRepository.GetQueryableAsync())
            .Where(c =>
                invoices.Contains(c.TransactionNumber)
                && amounts.Contains(c.AmountCharged)
                && c.PaymentMethod == paymentMethod
                && !c.IsDeleted
            )
            .ToListAsync();

        await _paymentHistoryRepository.DeleteManyAsync(paymentHistoriesToRemove);
    }

    private async Task UpdateFinancialTransactionsForInvoicesAsync(
        List<PaymentDetail> paymentDetails,
        ActionType action,
        List<PaymentDetail>? existingDetails = null
    )
    {
        var transactionNumbers = paymentDetails.Select(c => c.TransactionNumber);
        var existingTransactions = await (await _financialTransactionRepository.GetQueryableAsync())
            .Where(c => transactionNumbers.Contains(c.TransactionNumber))
            .ToListAsync();
        if (existingTransactions.Count > 0)
        {
            existingTransactions.ForEach(transaction =>
            {
                var updatedTransaction = paymentDetails.FirstOrDefault(c =>
                    c.TransactionNumber == transaction.TransactionNumber
                );
                if (updatedTransaction != null)
                {
                    decimal amountToUpdate = 0;
                    if (action == ActionType.Update && existingDetails?.Count > 0)
                    {
                        var existingDetail = existingDetails.FirstOrDefault(c =>
                            c.TransactionNumber == transaction.TransactionNumber
                        );
                        if (existingDetail != null)
                        {
                            amountToUpdate = updatedTransaction.Amount - existingDetail.Amount;
                        }
                    }

                    _ = action switch
                    {
                        ActionType.Add => transaction.PaidAmount += updatedTransaction.Amount,
                        ActionType.Update => transaction.PaidAmount += amountToUpdate,
                        ActionType.Delete => transaction.PaidAmount -= updatedTransaction.Amount,
                        _ => throw new UserFriendlyException(
                            _stringLocalizer["IndividualPayment:UnKnownActionType"]
                        ),
                    };

                    transaction.DueAmount = transaction.TotalAmount - transaction.PaidAmount;
                    transaction.AccountingStatus =
                        (transaction.DueAmount == 0)
                            ? AccountingStatus.Invoiced
                            : AccountingStatus.UnInvoiced;
                }
            });
        }
    }

    private async Task AddCustomerHouseAccountBalanceAsync(
        CreateUpdatePaymentMasterDto input,
        decimal unAppliedBalance
    )
    {
        await _customerHouseAccountAppService.UpdateCustomerHouseAccountUnAppliedBalanceAsync(
            input.CustomerId,
            unAppliedBalance
        );
        PaymentHistory unAppliedPaymentHistory = new()
        {
            CustomerId = input.CustomerId,
            AmountCharged = unAppliedBalance,
            PaymentMethod = input.PaymentTypeId,
        };
        await _paymentHistoryRepository.InsertAsync(unAppliedPaymentHistory);
    }

    private async Task RemoveCustomerHouseAccountUnAppliedBalanceAsync(
        CreateUpdatePaymentMasterDto input,
        PaymentMaster existingMaster,
        decimal unAppliedBalance
    )
    {
        await _customerHouseAccountAppService.UpdateCustomerHouseAccountUnAppliedBalanceAsync(
            input.CustomerId,
            unAppliedBalance,
            false
        );

        var existingPaymentHistoryToRemove = await (
            await _paymentHistoryRepository.GetQueryableAsync()
        ).FirstOrDefaultAsync(c =>
            c.CustomerId == input.CustomerId
            && c.PaymentMethod == input.PaymentTypeId
            && c.AmountCharged == existingMaster.LeftAmount
            && !c.IsDeleted
        );
        if (existingPaymentHistoryToRemove != null)
        {
            await _paymentHistoryRepository.DeleteAsync(existingPaymentHistoryToRemove);
        }
    }

    private async Task HandleDeletedPaymentDetailsAsync(
        PaymentMethod paymentMethod,
        List<PaymentDetail> detailsToRemove
    )
    {
        List<string> invoices = detailsToRemove.Select(x => x.TransactionNumber).ToList();
        List<decimal> amounts = detailsToRemove.Select(d => d.Amount).ToList();

        await UpdateFinancialTransactionsForInvoicesAsync(detailsToRemove, ActionType.Delete);
        await DeletePaymentHistoriesAsync(paymentMethod, invoices, amounts);
    }
}
