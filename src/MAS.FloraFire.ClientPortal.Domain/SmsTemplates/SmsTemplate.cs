using System;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.SmsTemplates;

public class SmsTemplate : AuditedAggregateRoot<Guid>, IMultiTenant, ISoftDelete
{
    public Guid? TenantId { get; set; }
    public required string SystemName { get; set; }
    public required string DisplayName { get; set; }
    public required string TemplateContent { get; set; }
    public bool IsDeleted { get; set; }
}
