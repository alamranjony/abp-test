using Volo.Abp.Application.Dtos;

namespace MAS.FloraFire.ClientPortal.GiftCards;

public class FilterPagedAndSortedGiftCardResultRequestDto : PagedAndSortedResultRequestDto
{
    public string? Filter { get; set; }
    public string? GiftCardNumber { get; set; }
    public string? GiftCardStatus { get; set; }
    public string? GiftCardType { get; set; }
    public decimal? OpenBalance { get; set; }
}
