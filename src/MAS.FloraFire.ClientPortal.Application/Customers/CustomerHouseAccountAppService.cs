using System;
using System.Linq;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Localization;
using MAS.FloraFire.ClientPortal.Permissions;
using MAS.FloraFire.ClientPortal.Transactions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace MAS.FloraFire.ClientPortal.Customers;

public class CustomerHouseAccountAppService
    : CrudAppService<
        CustomerHouseAccount,
        CustomerHouseAccountDto,
        Guid,
        PagedResultRequestDto,
        CreateUpdateCustomerHouseAccountDto
    >,
        ICustomerHouseAccountAppService
{
    private readonly IRepository<CustomerHouseAccount, Guid> _repository;
    private readonly IRepository<FinancialTransaction, Guid> _financialTransactionRepository;
    private readonly IStringLocalizer<ClientPortalResource> _stringLocalizer;
    private readonly IRepository<Customer, Guid> _customerRepository;

    public CustomerHouseAccountAppService(
        IRepository<CustomerHouseAccount, Guid> repository,
        IRepository<Customer, Guid> customerRepository,
        IStringLocalizer<ClientPortalResource> stringLocalizer,
        IRepository<FinancialTransaction, Guid> financialTransactionRepository
    )
        : base(repository)
    {
        GetPolicyName = ClientPortalPermissions.Customers.Default;
        CreatePolicyName = ClientPortalPermissions.Customers.CreateAndEdit;
        UpdatePolicyName = ClientPortalPermissions.Customers.CreateAndEdit;
        DeletePolicyName = ClientPortalPermissions.Customers.Delete;

        _repository = repository;
        _stringLocalizer = stringLocalizer;
        _customerRepository = customerRepository;
        _financialTransactionRepository = financialTransactionRepository;
    }

    [CustomAuthorize(
        ClientPortalPermissions.Customers.BalanceDetails,
        ClientPortalPermissions.Customers.CreateAndEdit
    )]
    public async Task<CustomerHouseAccountDto?> GetCustomerHouseAccountByCustomerIdAsync(
        Guid customerId
    )
    {
        var customerHouseAccount = await _repository.FirstOrDefaultAsync(x =>
            x.CustomerId == customerId
        );

        if (customerHouseAccount is null)
            return null;

        var query = await _financialTransactionRepository.GetQueryableAsync();
        var totalChargeAmount = await query
            .Where(x =>
                x.IsFinancialChargeTransaction && x.DueAmount > 0 && x.CustomerId == customerId
            )
            .SumAsync(x => x.DueAmount);

        var dto = ObjectMapper.Map<CustomerHouseAccount, CustomerHouseAccountDto>(
            customerHouseAccount
        );
        dto.TotalChargeAmount = totalChargeAmount;
        return dto;
    }

    [CustomAuthorize(
        ClientPortalPermissions.Customers.BalanceDetails,
        ClientPortalPermissions.Customers.CreateAndEdit
    )]
    public async Task<CustomerBalanceInfoDto?> GetCustomerHouseAccountBalanceAsync(int customerNo)
    {
        var customerQuery = await _customerRepository.GetQueryableAsync();
        var customerHouseAccountQuery = await _repository.GetQueryableAsync();

        var query =
            from customer in customerQuery
            join customerHouseAccount in customerHouseAccountQuery
                on customer.Id equals customerHouseAccount.CustomerId
            where customer.CustomerId == customerNo
            select new CustomerBalanceInfoDto
            {
                Id = customer.Id,
                Name = customer.Name,
                Address = customer.Address1,
                Balance = customerHouseAccount.Balance,
                CustomerId = customerHouseAccount.CustomerId,
            };

        return await query.FirstOrDefaultAsync();
    }

    public async Task UpdateHouseAccountConfigurationAsync(
        Guid houseAccountId,
        UpdateHouseAccountConfigDto updateHouseAccountConfigDto
    )
    {
        var customerHouseAccount = await Repository.GetAsync(houseAccountId);
        ObjectMapper.Map(updateHouseAccountConfigDto, customerHouseAccount);

        customerHouseAccount.CreditLimit = updateHouseAccountConfigDto.CreditLimit;
        customerHouseAccount.RemainingCreditAmount =
            updateHouseAccountConfigDto.CreditLimit - customerHouseAccount.Balance;
        customerHouseAccount.CreditLimit = updateHouseAccountConfigDto.CreditLimit;

        await Repository.UpdateAsync(customerHouseAccount);
    }

    [RemoteService(false)]
    public async Task UpdateCustomerHouseAccountUnAppliedBalanceAsync(
        int customerNo,
        decimal balance,
        bool isAddition = true
    )
    {
        var query = await _customerRepository.GetQueryableAsync();
        var customer = await query
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.CustomerId == customerNo);

        if (customer is null)
            throw new UserFriendlyException(_stringLocalizer["Customer:CustomerNotFoundException"]);

        await UpdateCustomerHouseAccountUnAppliedBalanceAsync(customer.Id, balance, isAddition);
    }

    public async Task<CustomerHouseAccountDto?> UpdateCustomerHouseAccountUnAppliedBalanceAsync(
        Guid customerId,
        decimal balance,
        bool isAddition = true
    )
    {
        if (balance <= 0)
            return null;

        var existingHouseAccount = await (await Repository.GetQueryableAsync()).FirstOrDefaultAsync(
            c => c.CustomerId == customerId && !c.IsDeleted
        );

        if (existingHouseAccount is null)
            throw new UserFriendlyException(
                _stringLocalizer["CustomerHouseAccount:AccountNotFound"]
            );

        if (isAddition)
        {
            existingHouseAccount.UnAppliedAmount += balance;
        }
        else
        {
            existingHouseAccount.UnAppliedAmount =
                existingHouseAccount.UnAppliedAmount < balance
                    ? throw new UserFriendlyException(
                        _stringLocalizer["CustomerHouseAccount:InsufficientBalance"]
                    )
                    : existingHouseAccount.UnAppliedAmount - balance;
        }

        return ObjectMapper.Map<CustomerHouseAccount, CustomerHouseAccountDto>(
            existingHouseAccount
        );
    }

    public async Task<CustomerHouseAccountDto?> UpdateHouseAccountUnBilledChargeAsync(
        Guid customerId,
        decimal amount,
        bool isAddition = true
    )
    {
        if (amount <= 0)
            return null;

        var houseAccount = await Repository.FindAsync(x => x.CustomerId == customerId);

        if (houseAccount is null)
            throw new UserFriendlyException(
                _stringLocalizer["CustomerHouseAccount:AccountNotFound"]
            );

        int sign = isAddition ? 1 : -1;
        houseAccount.UnBilledCharge += amount * sign;
        houseAccount.Balance += amount * sign;
        houseAccount.RemainingCreditAmount -= amount * sign;

        return ObjectMapper.Map<CustomerHouseAccount, CustomerHouseAccountDto>(houseAccount);
    }

    public async Task<CustomerHouseAccountDto?> UpdateHouseAccountPaymentAmountAsync(
        int customerNo,
        decimal amount,
        bool isAddition = true
    )
    {
        if (amount <= 0)
            return null;

        var customer = await _customerRepository.FindAsync(x => x.CustomerId == customerNo);
        if (customer is null)
            throw new UserFriendlyException(_stringLocalizer["Customer:CustomerNotFoundException"]);

        var houseAccount = await Repository.FindAsync(x => x.CustomerId == customer.Id);

        if (houseAccount is null)
            throw new UserFriendlyException(
                _stringLocalizer["CustomerHouseAccount:AccountNotFound"]
            );

        int sign = isAddition ? 1 : -1;
        houseAccount.Payment += amount * sign;
        houseAccount.Balance -= amount * sign;
        houseAccount.RemainingCreditAmount += amount * sign;

        return ObjectMapper.Map<CustomerHouseAccount, CustomerHouseAccountDto>(houseAccount);
    }
}
