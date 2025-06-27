namespace MAS.FloraFire.ClientPortal.Reports;

public class DriverTripSummaryDto
{
    public required string EmployeeName { get; set; }
    public required string EmployeeId { get; set; }
    public decimal HoursWorked { get; set; }
    public decimal DriveTime { get; set; }
    public decimal EtaTime { get; set; }
    public decimal NonDriveTime { get; set; }
    public decimal MilesDriven { get; set; }
    public int NoOfTrips { get; set; }
    public int NoOfStops { get; set; }
    public int NonDeliveredItems { get; set; }
    public decimal OnTimeRating { get; set; }
    public decimal TimeOnRoad { get; set; }
    public decimal NonDriveTimePercentage { get; set; }
    public decimal CompletedDeliveries { get; set; }
    public decimal ActualDeliveriesHour { get; set; }
    public decimal ExpectedDeliveriesHour { get; set; }
    public decimal ActualAverageMiles { get; set; }
    public decimal ExpectedAverageMiles { get; set; }
}
