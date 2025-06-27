using System;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.QueuedEmails;

public class QueuedEmail : AuditedAggregateRoot<Guid>, IMultiTenant, ISoftDelete
{
    public required string From { get; set; }
    public string? FromName { get; set; }
    public required string To { get; set; }
    public string? ToName { get; set; }
    public required string Subject { get; set; }
    public required string Body { get; set; }
    public DateTime? DontSendBeforeDateUtc { get; set; }
    public int SentTries { get; set; }
    public DateTime? SentOnUtc { get; set; }
    public Guid? TenantId { get; set; }
    public bool IsDeleted { get; set; }
}
