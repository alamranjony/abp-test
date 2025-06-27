using System;
using Volo.Abp.Application.Dtos;

namespace MAS.FloraFire.ClientPortal.GlobalSearches;

public class GlobalSearchPagedResultRequestDto : PagedResultRequestDto
{
    public required string SearchText { get; set; }
    public DateTime FilterDateFrom { get; set; }
    public DateTime FilterDateTo { get; set; }
}
