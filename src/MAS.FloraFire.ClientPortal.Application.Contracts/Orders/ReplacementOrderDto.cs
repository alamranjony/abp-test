using System;

namespace MAS.FloraFire.ClientPortal.Orders;

public class ReplacementOrderDto
{
    public Guid ReplacementReasonValueId { get; set; }
    public string? AdditionalComment { get; set; }
}
