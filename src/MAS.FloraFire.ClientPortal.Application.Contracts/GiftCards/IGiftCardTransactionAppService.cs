using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace MAS.FloraFire.ClientPortal.GiftCards
{
    public interface IGiftCardTransactionAppService
        : ICrudAppService<
            GiftCardTransactionDto,
            Guid,
            PagedAndSortedResultRequestDto,
            CreateUpdateGiftCardTransactionDto
        >
    {
        Task<PagedResultDto<GiftCardTransactionDto>> GetTransactionListAsync(Guid id);
        Task CreateBulkGiftCardAsync(
            List<int> giftCardNumbers,
            DateTime? expireDate,
            decimal balance
        );
    }
}
