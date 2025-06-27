using Volo.Abp.Application.Dtos;

namespace MAS.FloraFire.ClientPortal.Shared;

public class FilterPagedAndSortedResultRequestDto : PagedAndSortedResultRequestDto
{
    public string? Filter { get; set; }
}
