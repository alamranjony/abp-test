using System;
using Volo.Abp.Application.Dtos;

namespace MAS.FloraFire.ClientPortal.Logs;

public class FilterPagedAndSortedAuditLogResultRequestDto : PagedAndSortedResultRequestDto
{
    public string? SystemKeyWord { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
}
