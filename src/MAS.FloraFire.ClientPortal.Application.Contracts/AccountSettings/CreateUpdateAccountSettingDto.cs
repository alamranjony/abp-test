namespace MAS.FloraFire.ClientPortal.AccountSettings;

public class CreateUpdateAccountSettingDto
{
    public required string AccountHolder { get; set; }
    public string? NoteAndHistory { get; set; }
    public string? NoteAndHistories { get; set; }
}
