using System;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.CheckInOuts;

public class CheckInOut : AuditedAggregateRoot<Guid>, IMultiTenant
{
    public Guid? TenantId { get; set; }
    public required string EmployeeId { get; set; }
    public DateTime CurrentTime { get; set; }
    public DateTime? CheckoutTime { get; set; }
    public bool IsCheckIn { get; set; }
    public bool IsCheckOut { get; set; }
    public Guid ShopId { get; set; }
    public Guid DepartmentId { get; set; }
    public string? Comment { get; set; }
    public bool IsClosed { get; set; }
}
