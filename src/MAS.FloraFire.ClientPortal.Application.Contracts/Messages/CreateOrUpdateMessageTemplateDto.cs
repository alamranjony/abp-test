namespace MAS.FloraFire.ClientPortal.Messages;

public class CreateOrUpdateMessageTemplateDto
{
    public required string Name { get; set; }
    public string? BccEmailAddresses { get; set; }
    public required string Subject { get; set; }
    public required string Body { get; set; }
    public bool IsActive { get; set; }
    public int? DelayBeforeSend { get; set; }
    public int AttachedDownloadId { get; set; }
    public bool AllowDirectReply { get; set; }
    public bool LimitedToStores { get; set; }
    public MessageDelayPeriod DelayPeriod { get; set; }
}
