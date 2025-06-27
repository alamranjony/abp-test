using System;

namespace MAS.FloraFire.ClientPortal.Orders;
public class ReportOrderDto
{
    public OrderDto? Order { get; set; }
    public DateTime? CancelDate { get; set; }
    public string? ReasonAdditionalComment { get; set; }
    public string? CancelResponsibleEmployeeId { get; set; }
    public string? CancelResponsibleEmployeeName { get; set; }
}
