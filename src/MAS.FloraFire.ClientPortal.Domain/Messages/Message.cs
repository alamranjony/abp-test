using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using MAS.FloraFire.ClientPortal.Common;
using MAS.FloraFire.ClientPortal.Stores;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.Identity;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.Messages;

public class Message : FullAuditedAggregateRoot<Guid>, IMultiTenant
{
    public Guid? ParentMessageId { get; set; }
    public Guid StoreId { get; set; }
    public Guid? SendingUserId { get; set; }
    public WireService WireService { get; set; }
    public string Content { get; set; } = null!;
    public bool IsOutgoing { get; set; }
    public Guid? TenantId { get; set; }
    public Store Store { get; set; } = null!;
    public IdentityUser? SendingUser { get; set; }

    [JsonIgnore]
    public IList<MessageDelivery> MessageDeliveries { get; set; } = [];
}
