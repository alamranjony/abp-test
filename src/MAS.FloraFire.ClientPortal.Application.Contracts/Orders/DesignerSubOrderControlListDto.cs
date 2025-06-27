using System;
using System.Collections.Generic;
using MAS.FloraFire.ClientPortal.Deliveries;
using MAS.FloraFire.ClientPortal.ProductRecipes;

namespace MAS.FloraFire.ClientPortal.Orders;

public class DesignerSubOrderControlListDto
{
    public Guid OrderId { get; set; }
    public Guid SubOrderId { get; set; }
    public int OrderNumber { get; set; }
    public int SubOrderNumber { get; set; }
    public OrderType OrderType { get; set; }
    public string? Recipient { get; set; }
    public string? DeliveryAddress { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public Guid ProductId { get; set; }
    public DateTime? DeliveryDate { get; set; }
    public OrderStatus OrderStatus { get; set; }
    public SubOrderDeliveryStatus SubOrderDeliveryStatus { get; set; }
    public OrderDeliveryStatus OrderDeliveryStatus { get; set; }
    public DeliveryCategory DeliveryCategory { get; set; }
    public DateTime OrderDate { get; set; }
    public string ProductCode { get; set; } = string.Empty;
    public string? ProductDescription { get; set; }
    public DateTime? DeliveredDate { get; set; }
    public decimal SubTotal { get; set; }
    public PaymentStatus PaymentStatus { get; set; }
    public DeliveryType? DeliveryType { get; set; }
    public DesignStatus DesignStatus { get; set; }
    public string? RecipientAddress { get; set; }
    public string? AssignedEmployeeId { get; set; }
    public string? AssignedEmployeeName { get; set; }
    public string? OrderDetails { get; set; }
    public List<ProductRecipeDto> RecipeProductsList { get; set; } = [];
    public bool HasProductRecipe { get; set; }
}
