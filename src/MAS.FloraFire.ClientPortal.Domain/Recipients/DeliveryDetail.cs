using System;
using MAS.FloraFire.ClientPortal.Common;
using MAS.FloraFire.ClientPortal.Deliveries;
using MAS.FloraFire.ClientPortal.Orders;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.Recipients;

public class DeliveryDetail : AuditedAggregateRoot<Guid>, IMultiTenant
{
    public DateTime DeliveryFromDate { get; set; }
    public DateTime DeliveryToDate { get; set; }
    public DeliveryFeeType? DeliveryFeeType { get; set; }
    public required DeliveryType DeliveryType { get; set; }
    public Guid? DeliveryZoneId { get; set; }
    public Guid? FulfillingStoreId { get; set; }
    public bool IsTimeRequired { get; set; }
    public int? DeliveryTimeHour { get; set; }
    public int? DeliveryTimeMinute { get; set; }
    public DeliveryTimeType? DeliveryTimeType { get; set; }
    public string? SpecialInstruction { get; set; }
    public decimal DeliveryFee { get; set; }
    public decimal RelayFee { get; set; }
    public int WireServiceId { get; set; }
    public string? HeadquarterCode { get; set; }
    public Guid? CustomerId { get; set; }
    public Guid? PickupLocationId { get; set; }
    public string? PersonPickingUp { get; set; }
    public bool? IsPickedUp { get; set; }
    public string? PickedUpBy { get; set; }
    public Guid? RecipientId { get; set; }
    public Guid? TenantId { get; set; }
    public Guid? DeliverySlotId { get; set; }
}
