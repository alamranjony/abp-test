using System;
using System.Collections.Generic;
using MAS.FloraFire.ClientPortal.Common;
using MAS.FloraFire.ClientPortal.Discounts;

namespace MAS.FloraFire.ClientPortal.Orders;

public class OrderDto
{
    public Guid Id { get; set; }
    public int OrderNumber { get; set; }
    public decimal OrderTotal { get; set; }
    public decimal DeliveryTotal { get; set; }
    public decimal OrderDiscount { get; set; }
    public Guid? DiscountCodeId { get; set; }
    public DiscountDto? DiscountDto { get; set; }
    public bool IsPartialPaymentAllowed { get; set; }
    public Guid ShopId { get; set; }
    public Guid? CustomerId { get; set; }
    public Guid? RecipientId { get; set; }
    public required string EmployeeId { get; set; }
    public bool IsActive { get; set; }
    public Guid? CancelSaleReasonValueId { get; set; }
    public decimal TipAmount { get; set; }
    public decimal PaidAmount { get; set; }
    public decimal TaxAmount { get; set; }
    public OrderType OrderType { get; set; }
    public OrderStatus OrderStatus { get; set; }
    public PaymentStatus PaymentStatus { get; set; }
    public OrderDeliveryStatus DeliveryStatus { get; set; }
    public ReviewType ReviewType { get; set; }
    public ReviewStatus ReviewStatus { get; set; }
    public List<SubOrderDto> SubOrderDtos { get; set; } = [];
    public bool IsGiftCardOrder { get; set; }
    public WireService WireServiceType { get; set; }
    public string? WireServiceOrderId { get; set; }
    public Guid? ParentOrderId { get; set; }
    public Guid? CurrentStoreId { get; set; }
    public Guid? AssignedUserId { get; set; }
    public DateTime AssignedDateTime { get; set; }
    public Guid TipValueTypeId { get; set; }
    public Guid? ReplacementReasonValueId { get; set; }
    public string? AdditionalComment { get; set; }
    public DateTime? CanceledDateTime { get; set; }
    public decimal ChangeDueAmount { get; set; }
}
