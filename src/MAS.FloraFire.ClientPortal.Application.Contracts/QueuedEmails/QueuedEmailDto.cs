using System;

namespace MAS.FloraFire.ClientPortal.QueuedEmails;

public class QueuedEmailDto
{
    public Guid Id { get; set; }
    public required string From { get; set; }
    public string? FromName { get; set; }
    public required string To { get; set; }
    public string? ToName { get; set; }
    public string? Subject { get; set; }
    public string? Body { get; set; }
    public DateTime? DontSendBeforeDateUtc { get; set; }
    public int SentTries { get; set; }
    public DateTime? SentOnUtc { get; set; }
    public DateTime CreationTime { get; set; }
}
