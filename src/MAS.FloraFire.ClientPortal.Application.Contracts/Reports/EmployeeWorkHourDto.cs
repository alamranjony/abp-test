using System;
using System.Collections.Generic;

namespace MAS.FloraFire.ClientPortal.Reports;

public class EmployeeWorkHourDto
{
    public string? EmployeeId { get; set; }
    public required string EmployeeName { get; set; }
    public string? Location { get; set; }
    public string? Department { get; set; }
    public decimal HoursWorked { get; set; }
    public decimal MinutesWorked { get; set; }
    public decimal AccumulatedHoursWorked { get; set; }
    public decimal NetHoursDesign { get; set; }
    public int OrdersFilled { get; set; }
    public decimal ValueProduced { get; set; }
    public decimal ProductionPerHour { get; set; }
    public decimal OrdersPerHour { get; set; }
    public int ExtrasMade { get; set; }
    public decimal ExtrasValue { get; set; }
    public int PulledItems { get; set; }
    public decimal PulledValue { get; set; }
    public decimal PerHourSalesNumber { get; set; }
    public decimal AveragePerMin { get; set; }
    public int TotalPhoneOrder { get; set; }
    public int TotalWalkingOrder { get; set; }
    public DateTime? DeliveredDate { get; set; }
    public Guid SubOrderId { get; set; }
    public int DaysWorked { get; set; }
    public decimal Week1WorkedHour { get; set; }
    public decimal Week1OverTime { get; set; }
    public decimal Week2WorkedHour { get; set; }
    public decimal Week2OverTime { get; set; }
    public decimal Month1WorkedHour { get; set; }
    public decimal Month1OverTime { get; set; }
    public decimal Month2WorkedHour { get; set; }
    public decimal Month2OverTime { get; set; }
    public List<EmployeeOrderDetails> EmployeeOrderDetails { get; set; } = [];
}
