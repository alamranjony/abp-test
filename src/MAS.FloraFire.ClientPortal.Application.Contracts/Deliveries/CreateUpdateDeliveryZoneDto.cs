using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MAS.FloraFire.ClientPortal.Deliveries;

public class CreateUpdateDeliveryZoneDto
{
    public Guid? TenantId { get; set; }

    [Required]
    [StringLength(200)]
    public string Name { get; set; }
    public string? Description { get; set; }
    public ZoneType ZoneType { get; set; }

    [StringLength(20)]
    public string? ZipCode { get; set; }

    public bool IsAutoTransfer { get; set; }
    public Guid? StoreId { get; set; }
    public decimal DeliveryFee { get; set; }
    public decimal Within2HrDeliveryFee { get; set; }
    public decimal Within3HrDeliveryFee { get; set; }
    public decimal Within4HrDeliveryFee { get; set; }
    public decimal ExpressDeliveryFee { get; set; }
    public decimal SundayDeliveryFee { get; set; }
    public decimal WeddingDayDeliveryFee { get; set; }
    public decimal FutureDeliveryFee { get; set; }
    public decimal FutureWithin2HrDeliveryFee { get; set; }
    public decimal FutureWithin3HrDeliveryFee { get; set; }
    public decimal FutureWithin4HrDeliveryFee { get; set; }
    public decimal SalesTax { get; set; }
    public ZoneAreaSelector ZoneAreaSelector { get; set; }
    public List<DeliveryZoneCoordinateDto> Coordinates { get; set; } =
        new List<DeliveryZoneCoordinateDto>();
}
