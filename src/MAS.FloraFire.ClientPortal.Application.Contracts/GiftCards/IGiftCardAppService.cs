using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace MAS.FloraFire.ClientPortal.GiftCards
{
    public interface IGiftCardAppService
        : ICrudAppService<
            GiftCardDto,
            Guid,
            FilterPagedAndSortedGiftCardResultRequestDto,
            CreateUpdateGiftCardDto
        >
    {
        Task UpdateGiftCardBalanceFromPosAsync(Guid orderId, GiftCardDto giftCardDto);
        Task<GiftCardDto> RenewAsync(GiftCardRenewDto giftCardRenewDto);
        Task CreateBulkGiftCardAsync(List<CreateUpdateGiftCardDto> giftCards);
        Task<bool> IsExistsGiftCardNumberAsync(string cardNumber);
    }
}
