using System;
using System.Collections.Generic;
using Volo.Abp.Application.Dtos;

namespace MAS.FloraFire.ClientPortal.CheckInOuts;

public class GetCheckInOutListDto : PagedAndSortedResultRequestDto
{
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string? EmployeeId { get; set; }
    public List<Guid> Stores { get; set; } = [];
}
