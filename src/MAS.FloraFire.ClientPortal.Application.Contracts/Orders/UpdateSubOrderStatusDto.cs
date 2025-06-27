using System;
using System.Collections.Generic;

namespace MAS.FloraFire.ClientPortal.Orders;

public class UpdateSubOrderStatusDto
{
    public List<Guid> SubOrderIds { get; set; } = [];
    public required DateTime DeliveredDate { get; set; }
    public string? PickUpPerson { get; set; }
}
