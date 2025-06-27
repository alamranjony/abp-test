using System;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.Discounts;

public class Discount : FullAuditedAggregateRoot<Guid>, IMultiTenant
{
    public required string DiscountCode { get; set; }
    public DiscountType DiscountType { get; set; }
    public decimal DiscountAmount { get; set; }
    public DiscountStatus DiscountStatus { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public DiscountApplicationType DiscountApplicationType { get; set; }
    public string? Description { get; set; }
    public Guid? StoreId { get; set; }
    public Guid? TenantId { get; set; }
}
