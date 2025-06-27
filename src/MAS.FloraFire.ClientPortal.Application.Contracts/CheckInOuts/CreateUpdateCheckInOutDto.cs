using System;
using System.ComponentModel.DataAnnotations;

namespace MAS.FloraFire.ClientPortal.CheckInOuts;

public class CreateUpdateCheckInOutDto
{
    [Required]
    public required string EmployeeId { get; set; }
    [Required]
    [DataType(DataType.DateTime)]
    public DateTime CurrentTime { get; set; }
    [DataType(DataType.DateTime)]
    public DateTime? CheckoutTime { get; set; }
    public bool IsCheckIn { get; set; }
    public bool IsCheckOut { get; set; }
    [Required]
    public Guid ShopId { get; set; }
    [Required]
    public Guid DepartmentId { get; set; }
    public string? Comment { get; set; }
    public bool IsClosed { get; set; }
}
