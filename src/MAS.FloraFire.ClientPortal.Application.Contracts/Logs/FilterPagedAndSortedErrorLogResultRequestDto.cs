using System;
using Volo.Abp.Application.Dtos;

namespace MAS.FloraFire.ClientPortal.Logs;

public class FilterPagedAndSortedErrorLogResultRequestDto : PagedAndSortedResultRequestDto
{
    public int LogLevelId { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
}