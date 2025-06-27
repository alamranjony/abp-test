namespace MAS.FloraFire.ClientPortal.Orders;

public class UpdateOrderStatusDto
{
    public OrderStatus OrderStatus { get; set; }
    public PaymentStatus PaymentStatus { get; set; }
    public OrderDeliveryStatus DeliveryStatus { get; set; }
    public decimal ChangeDueAmount { get; set; }
}
