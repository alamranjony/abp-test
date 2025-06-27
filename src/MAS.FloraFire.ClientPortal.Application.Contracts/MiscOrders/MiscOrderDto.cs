using System;
using Volo.Abp.Application.Dtos;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.MiscOrders;

public class MiscOrderDto : AuditedEntityDto<Guid>, IMultiTenant
{
    public Guid? TenantId { get; set; }
    public Guid? StoreId { get; set; }
    public required string EmployeeId { get; set; }
    public MiscOrderType OrderTypeId { get; set; }
    public string? Description { get; set; }
    public Guid ReasonId { get; set; }
    public decimal Amount { get; set; }
    public string StoreName { get; set; } = string.Empty;
    public string StoreCode { get; set; } = string.Empty;
    public string EmployeeName { get; set; } = string.Empty;
    public string ReasonName { get; set; } = string.Empty;
}
