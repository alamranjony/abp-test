using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Common;
using MAS.FloraFire.ClientPortal.Customers;
using MAS.FloraFire.ClientPortal.Defaults;
using MAS.FloraFire.ClientPortal.Localization;
using MAS.FloraFire.ClientPortal.Logs;
using MAS.FloraFire.ClientPortal.Orders;
using MAS.FloraFire.ClientPortal.Payment;
using MAS.FloraFire.ClientPortal.PaymentHistories;
using MAS.FloraFire.ClientPortal.Permissions;
using MAS.FloraFire.ClientPortal.POSPayment;
using MAS.FloraFire.ClientPortal.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Timing;

namespace MAS.FloraFire.ClientPortal.Transactions;

public class FinancialTransactionAppService
    : CrudAppService<
        FinancialTransaction,
        FinancialTransactionDto,
        Guid,
        FilterPagedAndSortedResultRequestDto,
        CreateUpdateFinancialTransactionDto
    >,
        IFinancialTransactionAppService
{
    private readonly IAuditLogAppService _auditLogAppService;
    private readonly IPaymentMasterService _paymentMasterService;
    private readonly IRepository<Customer, Guid> _customerRepository;
    private readonly IRepository<PaymentHistory, Guid> _paymentHistoryRepository;
    private readonly IStringLocalizer<ClientPortalResource> _stringLocalizer;
    private readonly IClock _clock;

    public FinancialTransactionAppService(
        IRepository<FinancialTransaction, Guid> repository,
        IAuditLogAppService auditLogAppService,
        IPaymentMasterService paymentMasterService,
        IRepository<Customer, Guid> customerRepository,
        IRepository<PaymentHistory, Guid> paymentHistoryRepository,
        IStringLocalizer<ClientPortalResource> stringLocalizer,
        IClock clock
    )
        : base(repository)
    {
        _auditLogAppService = auditLogAppService;
        _paymentMasterService = paymentMasterService;
        GetPolicyName = ClientPortalPermissions.Customers.Default;
        GetListPolicyName = ClientPortalPermissions.Customers.Default;
        _customerRepository = customerRepository;
        _paymentHistoryRepository = paymentHistoryRepository;
        _stringLocalizer = stringLocalizer;
        _clock = clock;
    }

    public override async Task<PagedResultDto<FinancialTransactionDto>> GetListAsync(
        FilterPagedAndSortedResultRequestDto input
    )
    {
        var query = await Repository.GetQueryableAsync();

        if (!string.IsNullOrEmpty(input.Filter))
        {
            if (int.TryParse(input.Filter, out var refNumber))
                query = query.Where(e => e.ReferenceNumber == refNumber);
        }

        var totalCount = await AsyncExecuter.CountAsync(query);
        query = query
            .OrderBy(input.Sorting ?? nameof(FinancialTransaction.CreationTime))
            .PageBy(input)
            .Include(e => e.Customer)
            .Include(e => e.Order);
        var financialTransactions = await AsyncExecuter.ToListAsync(query);

        return new PagedResultDto<FinancialTransactionDto>(
            totalCount,
            ObjectMapper.Map<List<FinancialTransaction>, List<FinancialTransactionDto>>(
                financialTransactions
            )
        );
    }

    [RemoteService(false)]
    public override async Task<FinancialTransactionDto> CreateAsync(
        CreateUpdateFinancialTransactionDto input
    )
    {
        var financialTransaction = ObjectMapper.Map<
            CreateUpdateFinancialTransactionDto,
            FinancialTransaction
        >(input);

        var transactionNumber = await GenerateTransactionNumberAsync(input.TransactionType);
        financialTransaction.TransactionNumber = transactionNumber;

        financialTransaction = await Repository.InsertAsync(financialTransaction);

        await _auditLogAppService.InsertAuditLogAsync(
            LogTypes.AuditLogType.Transaction,
            "Created Financial Transaction",
            nameof(FinancialTransaction),
            financialTransaction.Id
        );

        var financialTransactionDto = ObjectMapper.Map<
            FinancialTransaction,
            FinancialTransactionDto
        >(financialTransaction);
        return financialTransactionDto;
    }

    [RemoteService(false)]
    public async Task CreateManyAsync(
        List<CreateUpdateFinancialTransactionDto> createUpdateFinancialTransactionDtos
    )
    {
        foreach (var item in createUpdateFinancialTransactionDtos)
            await CreateAsync(item);
    }

    [RemoteService(false)]
    public override async Task<FinancialTransactionDto> UpdateAsync(
        Guid id,
        CreateUpdateFinancialTransactionDto input
    )
    {
        var dto = await base.UpdateAsync(id, input);

        await _auditLogAppService.InsertAuditLogAsync(
            LogTypes.AuditLogType.Transaction,
            "Updated Financial Transaction",
            nameof(FinancialTransaction),
            id
        );

        return dto;
    }

    [RemoteService(false)]
    public override async Task DeleteAsync(Guid id)
    {
        await base.DeleteAsync(id);

        await _auditLogAppService.InsertAuditLogAsync(
            LogTypes.AuditLogType.Transaction,
            "Deleted Financial Transaction",
            nameof(FinancialTransaction),
            id
        );
    }

    [Authorize(ClientPortalPermissions.Customers.Default)]
    public async Task<PagedResultDto<FinancialTransactionDto>> GetListByCustomerIdAsync(
        Guid customerId,
        FilterPagedAndSortedResultRequestDto input
    )
    {
        var query = await Repository.GetQueryableAsync();
        query = query.Where(e => e.CustomerId == customerId);

        if (!string.IsNullOrEmpty(input.Filter))
        {
            if (int.TryParse(input.Filter, out var refNumber))
                query = query.Where(e => e.ReferenceNumber == refNumber);
        }

        if (!string.IsNullOrEmpty(input.Sorting))
        {
            if (input.Sorting.Contains("orderDate"))
            {
                input.Sorting = input.Sorting.Replace("orderDate", "transactionDate");
            }
            else if (input.Sorting.Contains("orderNumber"))
            {
                input.Sorting = input.Sorting.Replace("orderNumber", "Order.OrderNumber");
            }
            else if (input.Sorting.Contains("netAmount"))
            {
                input.Sorting = input.Sorting.Replace("netAmount", "TotalAmount - PaidAmount");
            }
        }

        var totalCount = await AsyncExecuter.CountAsync(query);
        query = query
            .OrderBy(input.Sorting ?? nameof(FinancialTransaction.TransactionDate))
            .PageBy(input)
            .Include(e => e.Customer)
            .Include(e => e.Order);
        var financialTransactions = await AsyncExecuter.ToListAsync(query);

        return new PagedResultDto<FinancialTransactionDto>(
            totalCount,
            ObjectMapper.Map<List<FinancialTransaction>, List<FinancialTransactionDto>>(
                financialTransactions
            )
        );
    }

    private async Task<string> GenerateTransactionNumberAsync(TransactionType transactionType)
    {
        var defaultNumber = new string(
            '0',
            FinancialTransactionDefaults.TransactionNumberFormat.Count()
        );

        var query = await Repository.GetQueryableAsync();

        var lastTransactionNumber =
            await query
                .Select(x => new { x.TransactionNumber, x.ReferenceNumber })
                .OrderByDescending(x => x.ReferenceNumber)
                .Select(x => x.TransactionNumber)
                .FirstOrDefaultAsync() ?? defaultNumber;

        string prefix = transactionType switch
        {
            TransactionType.Invoice => FinancialTransactionDefaults.InvoiceNumberPrefix,
            TransactionType.Refund => FinancialTransactionDefaults.InvoiceNumberPrefix,
            _ => FinancialTransactionDefaults.DefaultPrefix,
        };

        _ = int.TryParse(lastTransactionNumber.AsSpan(prefix.Length), out var parsedNumber);

        int newNumber = parsedNumber + 1;

        return $"{prefix}{newNumber.ToString(FinancialTransactionDefaults.TransactionNumberFormat)}";
    }

    [Authorize(ClientPortalPermissions.Customers.Default)]
    public async Task<ICollection<FinancialTransactionDto>> GetCustomerUnInvoicedTransactionsAsync(
        Guid customerId,
        Guid? masterId
    )
    {
        if (customerId == Guid.Empty)
            return [];

        var customerQuery = await _customerRepository.GetQueryableAsync();
        var customerNo = await customerQuery
            .Where(x => x.Id == customerId)
            .Select(x => x.CustomerId)
            .FirstOrDefaultAsync();
        if (customerNo <= 0)
            return [];

        var transactions = await GetAllInvoicesByCustomerNoAsync(customerNo);

        if (masterId.HasValue)
        {
            var paymentMaster = await _paymentMasterService.GetAsync(masterId.Value);
            var paymentDetails = await _paymentMasterService.GetSinglePaymentDetailsByMasterIdAsync(
                masterId.Value
            );
            var details = paymentDetails.Select(c => new FinancialTransactionDto()
            {
                Id = c.Id,
                TransactionNumber = c.TransactionNumber,
                PaidAmount = c.Amount,
                DueAmount = c.Amount,
                CustomerId = customerId,
                TransactionDate = paymentMaster.TransactionDate,
                IsSelected = true,
                AccountingStatusName = PaymentStatus.Paid.GetEnumDescription(true),
            });

            transactions.InsertRange(0, details);
        }

        return transactions;
    }

    [Authorize(ClientPortalPermissions.Customers.Default)]
    public async Task<List<FinancialTransactionDto>> GetAllInvoicesByCustomerNoAsync(int customerNo)
    {
        var customerQuery = await _customerRepository.GetQueryableAsync();
        var financialTransactionQuery = await Repository.GetQueryableAsync();
        var paymentHistoryQuery = await _paymentHistoryRepository.GetQueryableAsync();

        var customerId = await customerQuery
            .Where(x => x.CustomerId == customerNo)
            .Select(x => x.Id)
            .FirstOrDefaultAsync();

        var query =
            from financialTransaction in financialTransactionQuery
            join paymentHistory in paymentHistoryQuery
                on financialTransaction.OrderId equals paymentHistory.OrderId
            where
                financialTransaction.CustomerId == customerId
                && financialTransaction.AccountingStatus == AccountingStatus.UnInvoiced
                && paymentHistory.PaymentMethod == PaymentMethod.HouseAccount
            select ObjectMapper.Map<FinancialTransaction, FinancialTransactionDto>(
                financialTransaction
            );

        var financialTransactionDtos = await query.AsNoTracking().ToListAsync();

        return financialTransactionDtos;
    }

    [Authorize(ClientPortalPermissions.Customers.Default)]
    public async Task<List<FinancialTransactionDto>> GetFinancialTransactionsByInvoiceNumbersAsync(
        List<string> invoiceNumbers
    )
    {
        var query = await Repository.GetQueryableAsync();
        return await query
            .AsNoTracking()
            .Where(x => invoiceNumbers.Contains(x.TransactionNumber))
            .Select(x => ObjectMapper.Map<FinancialTransaction, FinancialTransactionDto>(x))
            .ToListAsync();
    }

    [Authorize(ClientPortalPermissions.Orders.Default)]
    public async Task<FinancialTransactionDto?> GetFinancialTransactionByOrderIdAsync(Guid orderId)
    {
        var query = await Repository.GetQueryableAsync();
        return await query
            .Where(x => x.OrderId == orderId)
            .Select(x => ObjectMapper.Map<FinancialTransaction, FinancialTransactionDto>(x))
            .FirstOrDefaultAsync();
    }

    [RemoteService(false)]
    public async Task UpdateFinancialTransactionPaidAmountByOrderIdAsync(
        Guid orderId,
        decimal paidAmount,
        bool isPaymentIncrease
    )
    {
        var financialTransaction = await Repository.FindAsync(x => x.OrderId == orderId);
        if (financialTransaction is null)
            throw new UserFriendlyException(
                _stringLocalizer["BatchHouseAccountPayment:FinancialTransactionNotFound"]
            );

        if (isPaymentIncrease)
        {
            financialTransaction.PaidAmount += paidAmount;
            financialTransaction.DueAmount -= paidAmount;
        }
        else
        {
            financialTransaction.PaidAmount -= paidAmount;
            financialTransaction.DueAmount += paidAmount;
        }

        financialTransaction.AccountingStatus =
            financialTransaction.DueAmount == 0
                ? AccountingStatus.Invoiced
                : AccountingStatus.UnInvoiced;

        await Repository.UpdateAsync(financialTransaction);

        await _auditLogAppService.InsertAuditLogAsync(
            LogTypes.AuditLogType.Transaction,
            "Updated Financial Transaction",
            nameof(FinancialTransaction),
            financialTransaction.Id
        );
    }

    [RemoteService(false)]
    public async Task CreateFinancialTransactionForCROrderAsync(OrderDto orderDto)
    {
        var createUpdateFinancialTransactionDto = new CreateUpdateFinancialTransactionDto
        {
            CustomerId = orderDto.CustomerId,
            OrderId = orderDto.Id,
            TransactionDate = _clock.Now,
            TotalAmount = orderDto.OrderTotal,
            PaidAmount = orderDto.PaidAmount,
            DueAmount = orderDto.OrderTotal - orderDto.PaidAmount,
            TransactionType = TransactionType.Refund,
            AccountingStatus = AccountingStatus.Invoiced,
            IsHouseAccountTransaction = false,
        };

        await CreateAsync(createUpdateFinancialTransactionDto);
    }
}
