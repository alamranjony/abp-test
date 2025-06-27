using System;
using System.Collections.Generic;

namespace MAS.FloraFire.ClientPortal.Orders;

public class CreateUpdateOrderDto
{
    public decimal OrderTotal { get; set; }
    public decimal DeliveryFeeTotal { get; set; }
    public decimal OrderDiscount { get; set; }
    public Guid? DiscountCodeId { get; set; }
    public bool IsPartialPaymentAllowed { get; set; }
    public decimal TipAmount { get; set; }
    public decimal PaidAmount { get; set; }
    public decimal TaxAmount { get; set; }
    public Guid? ShopId { get; set; }
    public Guid? CustomerId { get; set; }
    public OrderType OrderType { get; set; }
    public OrderStatus OrderStatus { get; set; }
    public PaymentStatus PaymentStatus { get; set; }
    public OrderDeliveryStatus DeliveryStatus { get; set; }
    public ReviewType? ReviewType { get; set; }
    public List<CreateUpdateSubOrderDto> CreateUpdateSubOrderDtos { get; set; } = [];
    public string? EmployeeId { get; set; }
    public bool IsGiftCardOrder { get; set; }
    public Guid? ParentOrderId { get; set; }
    public Guid? AssignedUserId { get; set; }
    public Guid? TipValueTypeId { get; set; }
}
