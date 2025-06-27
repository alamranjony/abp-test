using System;
using Volo.Abp.Application.Dtos;

namespace MAS.FloraFire.ClientPortal.WireServices.WireServiceMessages;

public class FilterPagedAndSortedWireServiceMessageResultRequestDto : PagedAndSortedResultRequestDto
{
    public int WireServiceId { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
}
