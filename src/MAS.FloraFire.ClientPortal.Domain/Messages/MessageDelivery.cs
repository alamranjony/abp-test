using System;
using MAS.FloraFire.ClientPortal.Shops;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.Messages;

public class MessageDelivery : FullAuditedAggregateRoot<Guid>, IMultiTenant
{
    public Guid ShopId { get; set; }
    public Guid MessageId { get; set; }
    public bool IsRead { get; set; }
    public DateTime? ReadTime { get; set; }
    public bool IsSent { get; set; }
    public DateTime? SentTime { get; set; }
    public string? MessageNumber { get; set; }
    public Guid? TenantId { get; set; }
    public Shop Shop { get; set; } = null!;
    public Message Message { get; set; } = null!;
}
