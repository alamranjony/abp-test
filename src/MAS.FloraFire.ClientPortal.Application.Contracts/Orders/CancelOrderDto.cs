using System;

namespace MAS.FloraFire.ClientPortal.Orders;

public class CancelOrderDto
{
    public OrderStatus OrderStatus { get; set; }
    public Guid? CancelSaleReasonValueId { get; set; }
    public string? AdditionalComment { get; set; }
}
