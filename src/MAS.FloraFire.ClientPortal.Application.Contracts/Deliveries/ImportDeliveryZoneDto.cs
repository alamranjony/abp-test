using System;
using System.Collections.Generic;

namespace MAS.FloraFire.ClientPortal.Deliveries;

public class ImportDeliveryZoneDto
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string ZoneTypeName { get; set; } = string.Empty;
    public ZoneType ZoneType { get; set; }
    public string? ZipCode { get; set; }
    public bool IsAutoTransfer { get; set; }
    public Guid? StoreId { get; set; }
    public string? StoreCode { get; set; }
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
    public decimal? Latitude { get; set; }
    public decimal? Longitude { get; set; }
    public int RowNo { get; set; }
    public string ErrorMessage { get; set; } = string.Empty;
    public List<DeliveryZoneCoordinateDto> Coordinates { get; set; } = [];
}
