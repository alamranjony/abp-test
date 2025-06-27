using System;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.Messages;

public class MessageTemplate : AuditedAggregateRoot<Guid>, IMultiTenant, ISoftDelete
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
    public Guid? TenantId { get; set; }
    public bool IsDeleted { get; set; }
}
