using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace MAS.FloraFire.ClientPortal.Customers;

public interface ICustomerCardHistoryAppService
    : ICrudAppService<
        CustomerCardHistoryDto,
        Guid,
        PagedAndSortedResultRequestDto,
        CreateCustomerCardHistoryDto
    >
{
    Task<List<CustomerCardHistoryDto>> GetCustomerRecentCreditCardsAsync(Guid customerId);
    public Task<CustomerCardHistoryDto?> GetMostRecentCustomerCardHistoryAsync(Guid customerId);
}
