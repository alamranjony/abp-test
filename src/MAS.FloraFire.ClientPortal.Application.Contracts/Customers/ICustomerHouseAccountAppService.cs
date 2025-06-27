using System;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace MAS.FloraFire.ClientPortal.Customers;

public interface ICustomerHouseAccountAppService
    : ICrudAppService<
        CustomerHouseAccountDto,
        Guid,
        PagedResultRequestDto,
        CreateUpdateCustomerHouseAccountDto
    >
{
    Task<CustomerHouseAccountDto?> GetCustomerHouseAccountByCustomerIdAsync(Guid customerId);
    public Task UpdateCustomerHouseAccountUnAppliedBalanceAsync(
        int customerNo,
        decimal balance,
        bool isAddition = true
    );

    Task<CustomerHouseAccountDto?> UpdateCustomerHouseAccountUnAppliedBalanceAsync(
        Guid customerId,
        decimal balance,
        bool isAddition = true
    );

    Task<CustomerHouseAccountDto?> UpdateHouseAccountUnBilledChargeAsync(
        Guid customerId,
        decimal amount,
        bool isAddition = true
    );

    Task<CustomerHouseAccountDto?> UpdateHouseAccountPaymentAmountAsync(
        int customerNo,
        decimal amount,
        bool isAddition = true
    );
}
