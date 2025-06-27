using System;
using Volo.Abp.Application.Dtos;

namespace MAS.FloraFire.ClientPortal.Discounts;

public class DiscountDto : FullAuditedEntityDto<Guid>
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
}
