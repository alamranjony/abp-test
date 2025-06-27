using Volo.Abp.Application.Dtos;

namespace MAS.FloraFire.ClientPortal.Recipients
{
    public class GetRecipientListDto : PagedAndSortedResultRequestDto
    {
        public string? Filter { get; set; }
    }
}
