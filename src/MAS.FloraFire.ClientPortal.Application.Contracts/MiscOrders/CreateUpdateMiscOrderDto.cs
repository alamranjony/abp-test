using System;
using System.ComponentModel.DataAnnotations;

namespace MAS.FloraFire.ClientPortal.MiscOrders;

public class CreateUpdateMiscOrderDto
{
    public Guid? StoreId { get; set; }

    [Required]
    [StringLength(20)]
    public required string EmployeeId { get; set; }

    [Required]
    [StringLength(10)]
    public required string Pin { get; set; }

    [Required]
    public MiscOrderType OrderTypeId { get; set; }

    [StringLength(500)]
    public string? Description { get; set; }

    [Required]
    public Guid ReasonId { get; set; }

    [Required]
    public decimal Amount { get; set; }
}
