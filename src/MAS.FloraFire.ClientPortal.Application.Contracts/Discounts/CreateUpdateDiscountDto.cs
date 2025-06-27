using System;
using System.ComponentModel.DataAnnotations;

namespace MAS.FloraFire.ClientPortal.Discounts;

public class CreateUpdateDiscountDto
{
    [Required]
    [StringLength(50)]
    public required string DiscountCode { get; set; }
    public DiscountType DiscountType { get; set; }
    public decimal DiscountAmount { get; set; }
    public DiscountStatus DiscountStatus { get; set; }
    public required DateTime StartDate { get; set; }
    public required DateTime EndDate { get; set; }
    public DiscountApplicationType DiscountApplicationType { get; set; }
    public string? Description { get; set; }
    public Guid? StoreId { get; set; }
}
