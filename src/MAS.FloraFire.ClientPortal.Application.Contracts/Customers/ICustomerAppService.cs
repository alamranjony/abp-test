using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace MAS.FloraFire.ClientPortal.Customers;

public interface ICustomerAppService
    : ICrudAppService<CustomerDto, Guid, GetCustomerListDto, CreateUpdateCustomerDto>
{
    Task<CustomerDto> GetCustomerDtoValuesAsync();
    Task<bool> IsCustomerExistAsync(int customerId);
    Task<string> GetNextCustomerIdAsync();
    Task<List<CustomerSubOrderOrderHistoryDto>> GetCustomerOrderHistoryDetails(Guid customerId);
    Task<List<CustomerDto>> FetchCustomerDtosAsync();
    Task<List<CustomerDto>> GetHouseAccountCustomersAsync();
}
