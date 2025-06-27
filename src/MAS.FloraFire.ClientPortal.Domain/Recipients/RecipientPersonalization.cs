using System;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.Recipients;

public class RecipientPersonalization : CreationAuditedEntity<Guid>, IMultiTenant
{
    public required string RecipientName { get; set; }
    public Guid? ShortCodeId { get; set; }
    public string? CardMessage { get; set; }
    public Guid SubOrderId { get; set; }
    public Guid? TenantId { get; set; }
}
