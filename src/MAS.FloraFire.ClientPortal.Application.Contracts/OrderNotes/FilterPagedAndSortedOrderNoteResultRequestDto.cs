using Volo.Abp.Application.Dtos;

namespace MAS.FloraFire.ClientPortal.OrderNotes;

public class FilterPagedAndSortedOrderNoteResultRequestDto : PagedAndSortedResultRequestDto
{
    public string? KeyWord { get; set; }
    public int? OrderNoteType { get; set; }
}
