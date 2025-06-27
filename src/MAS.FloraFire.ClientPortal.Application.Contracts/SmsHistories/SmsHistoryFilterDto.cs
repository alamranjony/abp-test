using Volo.Abp.Application.Dtos;

namespace MAS.FloraFire.ClientPortal.SmsHistories
{
    public class SmsHistoryFilterDto : PagedAndSortedResultRequestDto
    {
        public string? Filter { get; set; }
        public SmsStatus? Status { get; set; }
    }
}
