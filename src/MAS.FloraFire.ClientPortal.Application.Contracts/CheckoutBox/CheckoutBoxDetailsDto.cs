using System;
using MAS.FloraFire.ClientPortal.Common;
using MAS.FloraFire.ClientPortal.Orders;
using MAS.FloraFire.ClientPortal.Recipients;

namespace MAS.FloraFire.ClientPortal.CheckoutBox;

public class CheckoutBoxDetailsDto
{
    public Guid OrderId { get; set; }
    public int OrderNumber { get; set; }
    public OccasionCode OccasionCode { get; set; }
    public DateTime? DeliveryDate { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string? RecipientName { get; set; }
    public string? ProductDescription { get; set; }
    public decimal OrderAmount { get; set; }
    public WireService WireService { get; set; }
    public string? Reason { get; set; }
    public string? Florist { get; set; }
    public string? ShopCode { get; set; }
    public int MessageType { get; set; }
    public string? MessageText { get; set; }
    public string? EmployeeName { get; set; }
    public OrderStatus OrderStatus { get; set; }
    public string? ControlNo { get; set; }
    public Guid? AssignedUserId { get; set; }
}
