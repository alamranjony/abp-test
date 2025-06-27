using System;
using System.Collections.Generic;
using Volo.Abp.Application.Dtos;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.Deliveries;

public class DeliveryZoneDto : FullAuditedEntityDto<Guid>, IMultiTenant
{
    public Guid? TenantId { get; set; }
    public string Name { get; set; }
    public string? Description { get; set; }
    public ZoneType ZoneType { get; set; }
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
    public IList<DeliveryZoneCoordinateDto> DeliveryZoneCoordinates { get; set; } =
        new List<DeliveryZoneCoordinateDto>();
}
