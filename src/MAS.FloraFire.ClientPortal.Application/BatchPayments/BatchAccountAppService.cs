using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Customers;
using MAS.FloraFire.ClientPortal.Defaults;
using MAS.FloraFire.ClientPortal.Localization;
using MAS.FloraFire.ClientPortal.Payment;
using MAS.FloraFire.ClientPortal.PaymentHistories;
using MAS.FloraFire.ClientPortal.Permissions;
using MAS.FloraFire.ClientPortal.Shared;
using MAS.FloraFire.ClientPortal.Transactions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Volo.Abp;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace MAS.FloraFire.ClientPortal.BatchPayments;

public class BatchAccountAppService
    : CrudAppService<
        BatchAccount,
        BatchAccountDto,
        Guid,
        FilterPagedAndSortedResultRequestDto,
        CreateUpdateBatchAccountDto
    >,
        IBatchAccountAppService
{
    private readonly IPaymentHistoryAppService _paymentHistoryAppService;
    private readonly ICustomerHouseAccountAppService _customerHouseAccountAppService;
    private readonly IBatchDetailAppService _batchDetailAppService;
    private readonly IStringLocalizer<ClientPortalResource> _stringLocalizer;
    private readonly IRepository<BatchAccount, Guid> _batchAccountRepository;
    private readonly IRepository<BatchInvoice, Guid> _batchInvoiceRepository;
    private readonly IRepository<Customer, Guid> _customerRepository;
    private readonly IRepository<FinancialTransaction, Guid> _financialTransactionRepository;
    private readonly IRepository<PaymentHistory, Guid> _paymentHistoryRepository;

    public BatchAccountAppService(
        IRepository<BatchAccount, Guid> repository,
        IStringLocalizer<ClientPortalResource> stringLocalizer,
        IRepository<BatchAccount, Guid> batchAccountRepository,
        IRepository<BatchInvoice, Guid> batchInvoiceRepository,
        IRepository<Customer, Guid> customerRepository,
        IPaymentHistoryAppService paymentHistoryAppService,
        IRepository<FinancialTransaction, Guid> financialTransactionRepository,
        IRepository<PaymentHistory, Guid> paymentHistoryRepository,
        IBatchDetailAppService batchDetailAppService,
        ICustomerHouseAccountAppService customerHouseAccountAppService
    )
        : base(repository)
    {
        GetPolicyName = ClientPortalPermissions.BatchDetails.Default;
        GetListPolicyName = ClientPortalPermissions.BatchDetails.Default;
        CreatePolicyName = ClientPortalPermissions.BatchDetails.CreateAndEdit;
        UpdatePolicyName = ClientPortalPermissions.BatchDetails.CreateAndEdit;
        DeletePolicyName = ClientPortalPermissions.BatchDetails.Delete;
        _stringLocalizer = stringLocalizer;
        _batchAccountRepository = batchAccountRepository;
        _batchInvoiceRepository = batchInvoiceRepository;
        _customerRepository = customerRepository;
        _paymentHistoryAppService = paymentHistoryAppService;
        _financialTransactionRepository = financialTransactionRepository;
        _paymentHistoryRepository = paymentHistoryRepository;
        _batchDetailAppService = batchDetailAppService;
        _customerHouseAccountAppService = customerHouseAccountAppService;
    }

    public override async Task<BatchAccountDto> GetAsync(Guid id)
    {
        var batchAccountQuery = await _batchAccountRepository.GetQueryableAsync();
        var customerQuery = await _customerRepository.GetQueryableAsync();
        var query =
            from batchAccount in batchAccountQuery
            join customer in customerQuery on batchAccount.CustomerNo equals customer.CustomerId
            where batchAccount.Id == id
            select new BatchAccountDto
            {
                Id = batchAccount.Id,
                CustomerNo = batchAccount
                    .CustomerNo.ToString()
                    .PadLeft(CustomerDefaults.CustomerIdLength, CustomerDefaults.PaddingChar),
                CheckNo = batchAccount.CheckNo,
                CardNo = batchAccount.CardNo,
                PaymentAmount = batchAccount.PaymentAmount,
                TotalAppliedAmount = batchAccount.TotalAppliedAmount,
                Note = batchAccount.Note,
                CustomerName = customer.Name,
                BatchInvoices = batchAccount
                    .BatchInvoices.Select(x => new BatchInvoiceDto
                    {
                        Id = x.Id,
                        TransactionNumber = x.TransactionNumber,
                        TotalAmount = x.TotalAmount,
                        AppliedAmount = x.AppliedAmount,
                        BatchAccountId = x.BatchAccountId,
                    })
                    .ToList(),
            };

        var batchAccountDto = await query.FirstOrDefaultAsync();

        if (batchAccountDto is null)
            throw new UserFriendlyException(
                _stringLocalizer["BatchHouseAccountPayment:BatchAccountNotFound"]
            );

        return batchAccountDto;
    }

    public override async Task<BatchAccountDto> CreateAsync(CreateUpdateBatchAccountDto input)
    {
        await CheckCreatePolicyAsync();

        var customer = await _customerRepository.GetAsync(x =>
            x.CustomerId == int.Parse(input.CustomerNo)
        );

        await MakePaymentForInvoices(input, customer.Id);

        var batchAccount = ObjectMapper.Map<CreateUpdateBatchAccountDto, BatchAccount>(input);
        var batchInvoices = ObjectMapper.Map<List<CreateUpdateBatchInvoiceDto>, List<BatchInvoice>>(
            input.CreateUpdateBatchInvoiceDtos
        );

        batchAccount.TenantId = CurrentTenant.Id;
        batchAccount.CustomerNo = int.Parse(input.CustomerNo);
        batchAccount.TotalAppliedAmount = batchInvoices.Sum(x => x.AppliedAmount);
        batchAccount.LeftOverAmount = batchAccount.PaymentAmount - batchAccount.TotalAppliedAmount;
        batchAccount = await _batchAccountRepository.InsertAsync(batchAccount);

        foreach (var batchInvoice in batchInvoices)
        {
            batchInvoice.BatchAccountId = batchAccount.Id;
            batchInvoice.TenantId = CurrentTenant.Id;
        }

        await _batchInvoiceRepository.InsertManyAsync(batchInvoices);
        await _customerHouseAccountAppService.UpdateCustomerHouseAccountUnAppliedBalanceAsync(
            batchAccount.CustomerNo,
            batchAccount.LeftOverAmount
        );

        await _customerHouseAccountAppService.UpdateHouseAccountPaymentAmountAsync(
            batchAccount.CustomerNo,
            batchAccount.TotalAppliedAmount,
            true
        );

        await UpdateFinancialTransactionsAsync(batchInvoices);

        var totalAppliedAmount = batchInvoices.Sum(x => x.AppliedAmount);

        var batchAccountQuery = await _batchAccountRepository.GetQueryableAsync();
        var batchTotalAppliedAmount = await batchAccountQuery
            .Where(x => x.BatchDetailId == batchAccount.BatchDetailId)
            .SumAsync(x => x.TotalAppliedAmount);

        await _batchDetailAppService.SyncBatchBalanceDetailsAsync(
            batchAccount.BatchDetailId,
            batchTotalAppliedAmount + totalAppliedAmount
        );

        var batchAccountDto = ObjectMapper.Map<BatchAccount, BatchAccountDto>(batchAccount);
        batchAccountDto.BatchInvoices = ObjectMapper.Map<List<BatchInvoice>, List<BatchInvoiceDto>>(
            batchInvoices
        );

        return batchAccountDto;
    }

    private async Task<List<PaymentHistoryDto>> MakePaymentForInvoices(
        CreateUpdateBatchAccountDto input,
        Guid customerId
    )
    {
        var createPaymentHistoryDtos = input
            .CreateUpdateBatchInvoiceDtos.Select(x => new CreatePaymentHistoryDto
            {
                AmountCharged = x.AppliedAmount,
                CustomerId = customerId,
                CheckNumber = input.CheckNo,
                PaymentMethod = input.CheckNo == null ? PaymentMethod.Card : PaymentMethod.Check,
                TransactionNumber = x.TransactionNumber,
                TenantId = CurrentTenant.Id,
            })
            .ToList();

        return await _paymentHistoryAppService.CreateManyAsync(createPaymentHistoryDtos);
    }

    private async Task UpdateFinancialTransactionAsync(
        BatchInvoice batchInvoice,
        bool newInvoiceAdded = false
    )
    {
        var batchInvoices = new List<BatchInvoice> { batchInvoice };
        await UpdateFinancialTransactionsAsync(batchInvoices, newInvoiceAdded);
    }

    private async Task UpdateFinancialTransactionsAsync(
        List<BatchInvoice> batchInvoices,
        bool newInvoiceAdded = true
    )
    {
        var invoiceNumbers = batchInvoices.Select(x => x.TransactionNumber).ToList();
        var financialTransactionQuery = await _financialTransactionRepository.GetQueryableAsync();
        var financialTransactions = await financialTransactionQuery
            .Where(x => invoiceNumbers.Contains(x.TransactionNumber))
            .ToListAsync();

        foreach (var financialTransaction in financialTransactions)
        {
            foreach (var batchInvoice in batchInvoices)
            {
                if (batchInvoice.TransactionNumber == financialTransaction.TransactionNumber)
                {
                    if (newInvoiceAdded)
                    {
                        financialTransaction.PaidAmount += batchInvoice.AppliedAmount;
                        financialTransaction.DueAmount -= batchInvoice.AppliedAmount;
                    }
                    else
                    {
                        financialTransaction.PaidAmount -= batchInvoice.AppliedAmount;
                        financialTransaction.DueAmount += batchInvoice.AppliedAmount;
                    }
                    financialTransaction.AccountingStatus =
                        financialTransaction.DueAmount == 0
                            ? AccountingStatus.Invoiced
                            : AccountingStatus.UnInvoiced;
                }
            }
        }

        await _financialTransactionRepository.UpdateManyAsync(financialTransactions);
    }

    [Authorize(ClientPortalPermissions.BatchDetails.CreateAndEdit)]
    public async Task RemoveInvoiceFromBatchAccountAsync(
        Guid batchAccountId,
        string financialTransactionNumber
    )
    {
        var batchAccountQuery = await _batchAccountRepository.GetQueryableAsync();
        var batchAccount = await batchAccountQuery
            .Include(x => x.BatchInvoices)
            .Where(x => x.Id == batchAccountId)
            .FirstOrDefaultAsync();

        if (batchAccount is null)
            throw new UserFriendlyException(
                _stringLocalizer["BatchHouseAccountPayment:BatchAccountNotFound"]
            );

        var previousAppliedAmount = batchAccount.TotalAppliedAmount;

        var batchInvoice = batchAccount.BatchInvoices.FirstOrDefault(x =>
            x.TransactionNumber == financialTransactionNumber
        );

        if (batchInvoice is null)
            throw new UserFriendlyException(
                _stringLocalizer["BatchHouseAccountPayment:BatchInvoiceNotFound"]
            );

        batchAccount.BatchInvoices.Remove(batchInvoice);
        var currentAppliedAmount = batchAccount.BatchInvoices.Sum(x => x.AppliedAmount);
        batchAccount.TotalAppliedAmount = currentAppliedAmount;
        batchAccount.LeftOverAmount = batchAccount.PaymentAmount - batchAccount.TotalAppliedAmount;
        await _batchAccountRepository.UpdateAsync(batchAccount);

        var batchTotalAppliedAmount = await batchAccountQuery
            .Where(x => x.BatchDetailId == batchAccount.BatchDetailId)
            .SumAsync(x => x.TotalAppliedAmount);

        await _batchDetailAppService.SyncBatchBalanceDetailsAsync(
            batchAccount.BatchDetailId,
            batchTotalAppliedAmount - batchInvoice.AppliedAmount
        );

        var paymentHistoryQuery = await _paymentHistoryRepository.GetQueryableAsync();
        var paymentHistory = await paymentHistoryQuery
            .Where(x =>
                x.TransactionNumber == batchInvoice!.TransactionNumber
                && x.AmountCharged == batchInvoice.AppliedAmount
            )!
            .FirstOrDefaultAsync();

        if (paymentHistory is null)
            throw new UserFriendlyException(
                _stringLocalizer["BatchHouseAccountPayment:PaymentHistoryNotFound"]
            );

        await UpdateHouseAccountDetailsAsync(
            batchAccount,
            previousAppliedAmount,
            currentAppliedAmount,
            batchInvoice.AppliedAmount,
            true
        );

        await UpdateFinancialTransactionAsync(batchInvoice);
        await _paymentHistoryRepository.DeleteAsync(paymentHistory);
    }

    [Authorize(ClientPortalPermissions.BatchDetails.CreateAndEdit)]
    public async Task AddInvoicesToBatchAccountAsync(
        Guid batchAccountId,
        List<CreateUpdateBatchInvoiceDto> createUpdateBatchInvoiceDtos
    )
    {
        var batchAccountQuery = await _batchAccountRepository.GetQueryableAsync();
        var batchAccount = await batchAccountQuery
            .AsNoTracking()
            .Include(x => x.BatchInvoices)
            .Where(x => x.Id == batchAccountId)
            .FirstOrDefaultAsync();

        if (batchAccount is null)
            throw new UserFriendlyException(
                _stringLocalizer["BatchHouseAccountPayment:BatchAccountNotFound"]
            );

        var previousLeftOverAmount = batchAccount.LeftOverAmount;
        var previousAppliedAmount = batchAccount.TotalAppliedAmount;
        await KeepPaymentHistories(batchAccount, createUpdateBatchInvoiceDtos);
        var batchInvoices = await SaveBatchInvoices(batchAccountId, createUpdateBatchInvoiceDtos);
        batchAccount.TotalAppliedAmount =
            batchAccount.BatchInvoices.Sum(x => x.AppliedAmount)
            + createUpdateBatchInvoiceDtos.Sum(x => x.AppliedAmount);

        batchAccount.LeftOverAmount = batchAccount.PaymentAmount - batchAccount.TotalAppliedAmount;
        var currentAppliedAmount = batchAccount.TotalAppliedAmount;

        batchAccount.BatchInvoices = [];
        await _batchAccountRepository.UpdateAsync(batchAccount);

        var batchTotalAppliedAmount = await batchAccountQuery
            .Where(x => x.BatchDetailId == batchAccount.BatchDetailId)
            .SumAsync(x => x.TotalAppliedAmount);

        await _batchDetailAppService.SyncBatchBalanceDetailsAsync(
            batchAccount.BatchDetailId,
            batchTotalAppliedAmount + createUpdateBatchInvoiceDtos.Sum(x => x.AppliedAmount)
        );

        var unAppliedBalance = batchAccount.LeftOverAmount - previousLeftOverAmount;
        var willUnAppliedBalanceAdd = unAppliedBalance > 0;
        await UpdateHouseAccountDetailsAsync(
            batchAccount,
            previousAppliedAmount,
            currentAppliedAmount,
            unAppliedBalance,
            willUnAppliedBalanceAdd
        );

        await UpdateFinancialTransactionsAsync(batchInvoices);
    }

    private async Task UpdateHouseAccountDetailsAsync(
        BatchAccount batchAccount,
        decimal previousAppliedAmount,
        decimal currentAppliedAmount,
        decimal unAppliedBalance,
        bool willUnAppliedBalanceAdd
    )
    {
        await _customerHouseAccountAppService.UpdateCustomerHouseAccountUnAppliedBalanceAsync(
            batchAccount.CustomerNo,
            Math.Abs(unAppliedBalance),
            willUnAppliedBalanceAdd
        );

        var (paymentDifference, isAddition) = FindPaymentDifference(
            previousAppliedAmount,
            currentAppliedAmount
        );

        await _customerHouseAccountAppService.UpdateHouseAccountPaymentAmountAsync(
            batchAccount.CustomerNo,
            paymentDifference,
            isAddition
        );
    }

    private async Task KeepPaymentHistories(
        BatchAccount batchAccount,
        List<CreateUpdateBatchInvoiceDto> createUpdateBatchInvoiceDtos
    )
    {
        var customer = await _customerRepository.GetAsync(x =>
            x.CustomerId == batchAccount.CustomerNo
        );
        if (customer is null)
            throw new UserFriendlyException(_stringLocalizer["Customer:CustomerNotFoundException"]);

        var createUpdateBatchAccount = ObjectMapper.Map<BatchAccount, CreateUpdateBatchAccountDto>(
            batchAccount
        );
        createUpdateBatchAccount.CreateUpdateBatchInvoiceDtos = createUpdateBatchInvoiceDtos;

        await MakePaymentForInvoices(createUpdateBatchAccount, customer.Id);
    }

    private async Task<List<BatchInvoice>> SaveBatchInvoices(
        Guid batchAccountId,
        List<CreateUpdateBatchInvoiceDto> createUpdateBatchInvoiceDtos
    )
    {
        var batchInvoices = ObjectMapper.Map<List<CreateUpdateBatchInvoiceDto>, List<BatchInvoice>>(
            createUpdateBatchInvoiceDtos
        );
        batchInvoices.ForEach(item =>
        {
            item.TenantId = CurrentTenant.Id;
            item.BatchAccountId = batchAccountId;
        });
        await _batchInvoiceRepository.InsertManyAsync(batchInvoices);

        return batchInvoices;
    }

    private static (decimal, bool) FindPaymentDifference(
        decimal previouseAppliedAmout,
        decimal currentAppliedAmount
    )
    {
        var paymentDifference = currentAppliedAmount - previouseAppliedAmout;
        return (Math.Abs(paymentDifference), paymentDifference > 0);
    }
}
