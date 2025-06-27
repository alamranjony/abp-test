using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Security.Encryption;

namespace MAS.FloraFire.ClientPortal.Customers;

[RemoteService(isEnabled: false)]
public class CustomerCardHistoryAppService
    : CrudAppService<
        CustomerCardHistory,
        CustomerCardHistoryDto,
        Guid,
        PagedAndSortedResultRequestDto,
        CreateCustomerCardHistoryDto
    >,
        ICustomerCardHistoryAppService
{
    private readonly IStringEncryptionService _stringEncryptionService;

    public CustomerCardHistoryAppService(
        IRepository<CustomerCardHistory, Guid> repository,
        IStringEncryptionService stringEncryptionService
    )
        : base(repository)
    {
        _stringEncryptionService = stringEncryptionService;
    }

    public async Task<List<CustomerCardHistoryDto>> GetCustomerRecentCreditCardsAsync(
        Guid customerId
    )
    {
        var query = await Repository.GetQueryableAsync();

        var recentCardQuery =
            from card in query
            where card.CustomerId == customerId
            where
                (
                    from c in query
                    where c.MaskedCardNumber == card.MaskedCardNumber && c.CustomerId == customerId
                    orderby c.CreationTime descending
                    select c.Id
                )
                    .Take(1)
                    .Contains(card.Id)
            orderby card.CreationTime descending
            select card;

        var result = await recentCardQuery.Take(4).ToListAsync();

        var creditCardDtos = result
            .Select(customerCardHistory =>
            {
                var customerDto = ObjectMapper.Map<CustomerCardHistory, CustomerCardHistoryDto>(
                    customerCardHistory
                );
                customerDto.MaskedCardNumber =
                    _stringEncryptionService.Decrypt(customerDto.MaskedCardNumber) ?? "";
                customerDto.CardType = _stringEncryptionService.Decrypt(customerDto.CardType) ?? "";
                customerDto.Token = _stringEncryptionService.Decrypt(customerDto.Token) ?? "";

                return customerDto;
            })
            .ToList();

        return creditCardDtos;
    }

    public async Task<CustomerCardHistoryDto?> GetMostRecentCustomerCardHistoryAsync(
        Guid customerId
    )
    {
        var query = await Repository.GetQueryableAsync();
        return await query
            .AsNoTracking()
            .OrderByDescending(x => x.CreationTime)
            .Select(x => ObjectMapper.Map<CustomerCardHistory, CustomerCardHistoryDto>(x))
            .FirstOrDefaultAsync(x => x.CustomerId == customerId);
    }
}
