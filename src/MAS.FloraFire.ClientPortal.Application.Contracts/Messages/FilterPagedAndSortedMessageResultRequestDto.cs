using MAS.FloraFire.ClientPortal.Shared;

namespace MAS.FloraFire.ClientPortal.Messages;

public class FilterPagedAndSortedMessageResultRequestDto : FilterPagedAndSortedResultRequestDto
{
    public int WireServiceId { get; set; }
}
