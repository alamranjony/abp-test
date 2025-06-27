using System;
using MAS.FloraFire.ClientPortal.Deliveries;
using MAS.FloraFire.ClientPortal.Orders;
using Volo.Abp.Application.Dtos;

namespace MAS.FloraFire.ClientPortal.Recipients;

public class RecipientDeliveryDetailDto : AuditedEntityDto<Guid>
{
    public DateTime DeliveryFromDate { get; set; }
    public DateTime DeliveryToDate { get; set; }
    public bool HasExpressFee { get; set; }
    public decimal ExpressFee { get; set; }
    public required DeliveryType DeliveryType { get; set; }
    public Guid? DeliveryZoneId { get; set; }
    public Guid? FulfillingStoreId { get; set; }
    public string? SpecialInstruction { get; set; }
    public decimal? DeliveryFee { get; set; }
    public decimal? RelayFee { get; set; }
    public int WireServiceId { get; set; }
    public string? HeadquartedCode { get; set; }
    public Guid? CustomerId { get; set; }
    public Guid? OrderId { get; set; }
    public Guid? PickupLocationId { get; set; }
    public string? PersonPickingUp { get; set; }
    public bool? IsPickedUp { get; set; }
    public string? PickedUpBy { get; set; }
    public DeliveryFeeType? DeliveryFeeType { get; set; }
    public bool IsTimeRequired { get; set; }
    public int? DeliveryTimeHour { get; set; }
    public int? DeliveryTimeMinute { get; set; }
    public DeliveryTimeType? DeliveryTimeType { get; set; }
}
