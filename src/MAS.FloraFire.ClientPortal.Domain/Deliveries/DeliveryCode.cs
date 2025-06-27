using System;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.Deliveries;

public class DeliveryCode : AuditedAggregateRoot<Guid>, IMultiTenant
{
    public required string Code { get; set; }
    public string? ShortDescription { get; set; }
    public string? LongDescription { get; set; }
    public StatusCategory StatusCategory { get; set; }
    public bool SendProblemBox { get; set; }
    public bool ForceSignByEntry { get; set; }
    public bool LeftAtAddressEntry { get; set; }
    public string? PhoneSystemCode { get; set; }
    public string? PhoneSystemMsgCode { get; set; }
    public string? DepartmentResponse { get; set; }
    public string? WsmCode1 { get; set; }
    public string? WsmCode2 { get; set; }
    public string? EmailFileName { get; set; }
    public string? EmailSubject { get; set; }
    public Guid? TenantId { get; set; }
}
