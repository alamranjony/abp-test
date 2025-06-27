using Volo.Abp.Application.Dtos;

namespace MAS.FloraFire.ClientPortal.MessageShortCuts
{
    public class SearchMessageShortCutDto : PagedAndSortedResultRequestDto
    {
        public string? Filter { get; set; }
    }
}
