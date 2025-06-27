namespace MAS.FloraFire.ClientPortal.OrderNotes;

public class CreateUpdateOrderNoteDto
{
    public required string Note { get; set; }
    public OrderNoteType OrderNoteType { get; set; }
    public int OrderNumber { get; set; }
}
