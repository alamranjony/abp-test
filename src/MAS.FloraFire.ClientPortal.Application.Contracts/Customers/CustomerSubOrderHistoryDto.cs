using System;
using MAS.FloraFire.ClientPortal.Deliveries;
using MAS.FloraFire.ClientPortal.Orders;

namespace MAS.FloraFire.ClientPortal.Customers;

public class CustomerSubOrderOrderHistoryDto
{
    public Guid OrderId { get; set; }
    public Guid SubOrderId { get; set; }
    public DateTime? DeliveryDate { get; set; }
    public OrderType OrderType { get; set; }
    public string? Recipient { get; set; }
    public string? DeliveryLocation { get; set; }
    public string? OrderDetails { get; set; }
    public OrderStatus OrderStatus { get; set; }
    public DeliveryType? DeliveryType { get; set; }
    public SubOrderDeliveryStatus DeliveryStatus { get; set; }
    public DateTime? DeliveredDate { get; set; }
    public int OrderNumber { get; set; }
}
