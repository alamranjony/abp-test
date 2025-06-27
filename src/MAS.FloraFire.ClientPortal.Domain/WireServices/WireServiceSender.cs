using System;
using MAS.FloraFire.ClientPortal.Common;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.WireServices;

public class WireServiceSender : FullAuditedAggregateRoot<Guid>, IMultiTenant
{
    public string? SenderId { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Name { get; set; }
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string? Zip { get; set; }
    public string? Email { get; set; }
    public WireService WireServiceType { get; set; }
    public Guid OrderId { get; set; }
    public Guid? TenantId { get; set; }
}
