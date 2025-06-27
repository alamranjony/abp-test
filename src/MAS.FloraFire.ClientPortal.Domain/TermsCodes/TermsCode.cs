using System;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.TermsCodes;

public class TermsCode : AuditedAggregateRoot<Guid>, IMultiTenant, ISoftDelete
{
    public required string Code { get; set; }
    public string? Description { get; set; }
    public int NetDueDays { get; set; }
    public int AgingBucket { get; set; }
    public decimal LateChargePercentage { get; set; }
    public decimal MinimumLateChargeAmount { get; set; }
    public string? LateChargeStatementDescription { get; set; }
    public Guid? TenantId { get; set; }
    public bool IsDeleted { get; set; }
}
