using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using MAS.FloraFire.ClientPortal.Defaults;
using MAS.FloraFire.ClientPortal.Stores;
using MAS.FloraFire.ClientPortal.TermsCodes;
using MAS.FloraFire.ClientPortal.Transactions;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace MAS.FloraFire.ClientPortal.Customers;

public class CustomerHouseAccountSchedulerService
    : ApplicationService,
        ICustomerHouseAccountSchedulerService
{
    private readonly IRepository<FinancialTransaction, Guid> _financialTransactionRepository;
    private readonly IRepository<CustomerHouseAccount, Guid> _customerHouseAccountRepository;
    private readonly IRepository<Customer, Guid> _customerRepository;
    private readonly IRepository<TermsCode, Guid> _termsCodeRepository;
    private readonly IRepository<Store, Guid> _storeRepository;
    private readonly IRepository<
        HouseAccountBillingHistory,
        Guid
    > _houseAccountBillingHistoryRepository;
    private readonly IFinancialTransactionAppService _financialTransactionAppService;
    private readonly IMapper _mapper;

    public CustomerHouseAccountSchedulerService(
        IRepository<FinancialTransaction, Guid> financialTransactionRepository,
        IRepository<CustomerHouseAccount, Guid> customerHouseAccountRepository,
        IRepository<Customer, Guid> customerRepository,
        IRepository<TermsCode, Guid> termsCodeRepository,
        IFinancialTransactionAppService financialTransactionAppService,
        IMapper mapper,
        IRepository<HouseAccountBillingHistory, Guid> houseAccountBillingHistoryRepository,
        IRepository<Store, Guid> storeRepository
    )
    {
        _financialTransactionRepository = financialTransactionRepository;
        _customerHouseAccountRepository = customerHouseAccountRepository;
        _customerRepository = customerRepository;
        _termsCodeRepository = termsCodeRepository;
        _financialTransactionAppService = financialTransactionAppService;
        _mapper = mapper;
        _houseAccountBillingHistoryRepository = houseAccountBillingHistoryRepository;
        _storeRepository = storeRepository;
    }

    public async Task TestSchedulerAsync(DateTime executionTimeInUtc)
    {
        var store = await _storeRepository.GetAsync(x => x.IsPrimaryStore);
        TimeZoneInfo timeZone = TimeZoneInfo.FindSystemTimeZoneById(store.TimeZone!);

        await ProcessAsync(executionTimeInUtc, timeZone);
    }

    public async Task ProcessAsync(DateTime executionTimeInUtc, TimeZoneInfo tenantTimeZone)
    {
        var firstDayOfMonth = GetFirstDayOfTheBillingMonth(executionTimeInUtc);

        var firstPreviousMonthRange = GetPreviousMonthRange(firstDayOfMonth, 2, tenantTimeZone);
        var secondPreviousMonthRange = GetPreviousMonthRange(firstDayOfMonth, 3, tenantTimeZone);
        var thirdPreviousMonthRange = GetPreviousMonthRange(firstDayOfMonth, 4, tenantTimeZone);
        var fourthPreviousMonthRange = GetPreviousMonthRange(firstDayOfMonth, 5, tenantTimeZone);
        var fifthPreviousMonthRange = GetPreviousMonthRange(firstDayOfMonth, 6, tenantTimeZone);

        var financialTransactionQuery = await _financialTransactionRepository.GetQueryableAsync();
        var customerQuery = await _customerRepository.GetQueryableAsync();
        var customerHouseAccountQuery = await _customerHouseAccountRepository.GetQueryableAsync();
        var termsCodeQuery = await _termsCodeRepository.GetQueryableAsync();

        var query =
            from financialTransaction in financialTransactionQuery
            join customer in customerQuery on financialTransaction.CustomerId equals customer.Id
            join customerHouseAccount in customerHouseAccountQuery
                on customer.Id equals customerHouseAccount.CustomerId
            join termsCode in termsCodeQuery on customerHouseAccount.TermsCodeId equals termsCode.Id
            where
                customerHouseAccount.LateFeeChargeable
                && financialTransaction.DueAmount > 0
                && financialTransaction.TransactionType == TransactionType.Invoice
            group new
            {
                financialTransaction,
                customerHouseAccount,
                termsCode,
            } by financialTransaction.CustomerId into g
            select new
            {
                CustomerId = g.Select(x => x.customerHouseAccount.CustomerId).FirstOrDefault(),
                TermsCode = g.Select(x => x.termsCode).FirstOrDefault(),
                CustomerHouseAccount = g.Select(x => x.customerHouseAccount).FirstOrDefault(),
                TotalDueAmount = g.Where(x =>
                        x.financialTransaction.TransactionDate <= firstPreviousMonthRange.End
                    )
                    .Sum(x => x.financialTransaction.DueAmount),
                OldestTransactionDate = g.Min(x => x.financialTransaction.TransactionDate),

                Balance30Days = g.Where(x =>
                        x.financialTransaction.TransactionDate >= firstPreviousMonthRange.Start
                        && x.financialTransaction.TransactionDate <= firstPreviousMonthRange.End
                    )
                    .Sum(x => x.financialTransaction.DueAmount),

                Balance60Days = g.Where(x =>
                        x.financialTransaction.TransactionDate >= secondPreviousMonthRange.Start
                        && x.financialTransaction.TransactionDate <= secondPreviousMonthRange.End
                    )
                    .Sum(x => x.financialTransaction.DueAmount),

                Balance90Days = g.Where(x =>
                        x.financialTransaction.TransactionDate >= thirdPreviousMonthRange.Start
                        && x.financialTransaction.TransactionDate <= thirdPreviousMonthRange.End
                    )
                    .Sum(x => x.financialTransaction.DueAmount),

                Balance120Days = g.Where(x =>
                        x.financialTransaction.TransactionDate >= fourthPreviousMonthRange.Start
                        && x.financialTransaction.TransactionDate <= fourthPreviousMonthRange.End
                    )
                    .Sum(x => x.financialTransaction.DueAmount),

                BalanceOver120Days = g.Where(x =>
                        x.financialTransaction.TransactionDate < fifthPreviousMonthRange.End
                    )
                    .Sum(x => x.financialTransaction.DueAmount),
            };

        var groupedResults = await query.ToListAsync();

        var (durationStartAt, durationEndAt) = GetBillingPeriod(firstDayOfMonth);

        var createUpdateFinancialTransactionDtos = new List<CreateUpdateFinancialTransactionDto>();
        var customerHouseAccountsToBeUpdated = new List<CustomerHouseAccount>();
        var houseAccountBillingHistoriesToBeAdded = new List<HouseAccountBillingHistory>();
        foreach (var groupedResult in groupedResults)
        {
            var customerHouseAccount = groupedResult.CustomerHouseAccount;
            decimal billedAmount = customerHouseAccount.BilledCharge;
            decimal unappliedAmount = customerHouseAccount.UnAppliedAmount;

            customerHouseAccount.UnBilledCharge = 0;
            customerHouseAccount.BilledCharge = customerHouseAccount.Balance;
            customerHouseAccount.UnAppliedAmount = 0;
            customerHouseAccount.Payment = 0;
            customerHouseAccount.PreviousMonthBilledAmount = billedAmount;
            customerHouseAccount.PreviousMonthUnappliedAmount = unappliedAmount;
            customerHouseAccount.Balance30Days = groupedResult.Balance30Days;
            customerHouseAccount.Balance60Days = groupedResult.Balance60Days;
            customerHouseAccount.Balance90Days = groupedResult.Balance90Days;
            customerHouseAccount.Balance120Days = groupedResult.Balance120Days;
            customerHouseAccount.BalanceOver120Days = groupedResult.BalanceOver120Days;

            customerHouseAccountsToBeUpdated.Add(customerHouseAccount);

            var houseAccountHistory = _mapper.Map<HouseAccountBillingHistory>(customerHouseAccount);

            houseAccountHistory.DurationFrom = DateOnly.FromDateTime(durationStartAt);
            houseAccountHistory.DurationTill = DateOnly.FromDateTime(durationEndAt);
            houseAccountHistory.CustomerHouseAccountId = customerHouseAccount.Id;

            houseAccountBillingHistoriesToBeAdded.Add(houseAccountHistory);

            int agingBucketInMonths = groupedResult.TermsCode.AgingBucket;
            decimal lateChargePercentage = groupedResult.TermsCode.LateChargePercentage;

            var oldestTransactionDateLocalDate = TimeZoneInfo.ConvertTimeFromUtc(
                groupedResult.OldestTransactionDate,
                tenantTimeZone
            );

            var monthDifference = Math.Abs(
                oldestTransactionDateLocalDate.Month - firstDayOfMonth.Month
            );

            decimal chargeAmount = groupedResult.TotalDueAmount * lateChargePercentage / 100;

            if (monthDifference > agingBucketInMonths && chargeAmount > 0)
            {
                var lastDayOfPreviousMonth = executionTimeInUtc.AddSeconds(-1);

                var createUpdateFinancialTransactionDto = new CreateUpdateFinancialTransactionDto
                {
                    CustomerId = groupedResult.CustomerId,
                    OrderId = null,
                    TransactionDate = lastDayOfPreviousMonth,
                    TotalAmount = chargeAmount,
                    PaidAmount = 0,
                    DueAmount = chargeAmount,
                    TransactionType = TransactionType.Invoice,
                    AccountingStatus = AccountingStatus.Invoiced,
                    IsHouseAccountTransaction = true,
                    IsFinancialChargeTransaction = true,
                };

                createUpdateFinancialTransactionDtos.Add(createUpdateFinancialTransactionDto);
            }
        }

        if (customerHouseAccountsToBeUpdated.Any())
            await _customerHouseAccountRepository.UpdateManyAsync(customerHouseAccountsToBeUpdated);

        if (createUpdateFinancialTransactionDtos.Any())
            await _financialTransactionAppService.CreateManyAsync(
                createUpdateFinancialTransactionDtos
            );

        if (houseAccountBillingHistoriesToBeAdded.Any())
            await _houseAccountBillingHistoryRepository.InsertManyAsync(
                houseAccountBillingHistoriesToBeAdded
            );
    }

    private static DateTime GetFirstDayOfTheBillingMonth(DateTime executionTimeInUtc)
    {
        DateTime firstDayOfMonth = new DateTime(
            executionTimeInUtc.Year,
            executionTimeInUtc.Month,
            executionTimeInUtc.Day,
            0,
            0,
            0,
            DateTimeKind.Local
        );

        if (executionTimeInUtc.Day != 1)
            firstDayOfMonth = firstDayOfMonth.AddDays(1);

        return firstDayOfMonth;
    }

    private static (DateTime monthStartAt, DateTime monthEndAt) GetBillingPeriod(
        DateTime firstDayOfMonth
    )
    {
        DateTime durationStartAt = new DateTime(
            firstDayOfMonth.Year,
            firstDayOfMonth.Month,
            firstDayOfMonth.Day,
            0,
            0,
            0,
            DateTimeKind.Unspecified
        ).AddMonths(-1);

        DateTime durationEndAt = durationStartAt.AddMonths(1).AddMinutes(-1);

        return (durationStartAt, durationEndAt);
    }

    private static (DateTime Start, DateTime End) GetPreviousMonthRange(
        DateTime referenceDate,
        int monthsAgo,
        TimeZoneInfo tenantTimeZone
    )
    {
        var monthStart = referenceDate.AddMonths(-monthsAgo);
        var monthEnd = referenceDate.AddMonths(-monthsAgo + 1).AddSeconds(-1);

        var monthStartInUtc = TimeZoneInfo.ConvertTimeToUtc(
            TimeZoneInfo.ConvertTime(monthStart, tenantTimeZone),
            tenantTimeZone
        );
        var monthEndInUtc = TimeZoneInfo.ConvertTimeToUtc(
            TimeZoneInfo.ConvertTime(monthEnd, tenantTimeZone),
            tenantTimeZone
        );

        return (monthStartInUtc, monthEndInUtc);
    }
}
