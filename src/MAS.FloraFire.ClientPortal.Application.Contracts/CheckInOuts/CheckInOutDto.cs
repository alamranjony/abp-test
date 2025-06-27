using System;
using Volo.Abp.Application.Dtos;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.CheckInOuts;

public class CheckInOutDto : AuditedEntityDto<Guid>, IMultiTenant
{
    public Guid? TenantId { get; set; }
    public string EmployeeId { get; set; } = string.Empty;
    public DateTime CurrentTime { get; set; }
    public DateTime? CheckoutTime { get; set; }
    public bool IsCheckIn { get; set; }
    public bool IsCheckOut { get; set; }
    public Guid ShopId { get; set; }
    public string? StoreCode { get; set; }
    public string? StoreName { get; set; }
    public Guid DepartmentId { get; set; }
    public string? DepartmentName { get; set; }
    public string? Comment { get; set; }
    public bool IsClosed { get; set; }
    public string? DisplayName { get; set; }
}
