using System;
using System.Collections.Generic;
using MAS.FloraFire.ClientPortal.Common;
using MAS.FloraFire.ClientPortal.Products;
using MAS.FloraFire.ClientPortal.Recipients;

namespace MAS.FloraFire.ClientPortal.Orders;

public class SubOrderDto
{
    public Guid Id { get; set; }
    public Guid? ProductId { get; set; }
    public int Qty { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal Subtotal { get; set; }
    public Guid? RecipientId { get; set; }
    public RecipientDto? RecipientDto { get; set; }
    public Guid? DeliveryDetailId { get; set; }
    public DeliveryDetailsDto? DeliveryDetail { get; set; }
    public RecipientDeliveryDetailDto? DeliveryDetailDto { get; set; }
    public string? SpecialInstruction { get; set; }
    public bool IsLock { get; set; }
    public DateTime? DeliveryFrom { get; set; }
    public DateTime? DeliveryTo { get; set; }
    public string? CardMsg { get; set; }
    public Guid? SlotId { get; set; }
    public Guid? ZoneId { get; set; }
    public bool IsTimeRequired { get; set; }
    public PriceType PriceType { get; set; }
    public DeliveryCategory DeliveryCategory { get; set; }
    public bool IsCheckout { get; set; }
    public decimal DeliveryFee { get; set; }
    public decimal DiscountAmount { get; set; }
    public Guid? DiscountId { get; set; }
    public decimal RelayFee { get; set; }
    public Guid ShopId { get; set; }
    public string? PickupPersonName { get; set; }
    public DateTime PickupTime { get; set; }
    public OccasionCode OccasionCode { get; set; }
    public Guid CreditReasonValueId { get; set; }
    public int SaleTypeId { get; set; }
    public Guid CancelReasonValueId { get; set; }
    public Guid ReplaceReasonValueId { get; set; }
    public bool IsWillPickup { get; set; }
    public bool IsCarryOut { get; set; }
    public string? WireOrderId { get; set; }
    public int RetryNumber { get; set; }
    public decimal CutoffFee { get; set; }
    public decimal ExpressFee { get; set; }
    public decimal WireoutFee { get; set; }
    public decimal TimeReqFee { get; set; }
    public decimal SundryFee { get; set; }
    public decimal WeddingFee { get; set; }
    public bool IsWireServiceOrder { get; set; }
    public WireService WireService { get; set; }
    public Guid OrderId { get; set; }
    public Guid StoreId { get; set; }
    public string? OrderDetails { get; set; }
    public DateTime? GiftCardExpireDate { get; set; }
    public SubOrderDeliveryStatus DeliveryStatus { get; set; }
    public ProductDto? ProductDto { get; set; }
    public DesignStatus DesignStatus { get; set; }
    public List<RecipientPersonalizationDto> RecipientPersonalizations { get; set; } = [];
}
