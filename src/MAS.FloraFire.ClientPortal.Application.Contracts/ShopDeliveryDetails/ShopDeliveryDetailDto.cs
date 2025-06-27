using System;

namespace MAS.FloraFire.ClientPortal.ShopDeliveryDetails;

public class ShopDeliveryDetailDto
{
    public Guid Id { get; set; }
    public DayOfWeek WorkingDaySchedule { get; set; }
    public DayOfWeek HolidaySchedule { get; set; }
    public string? WorkingDayName { get; set; }
    public string? HolidayName { get; set; }
    public string? WorkingDayStartTime { get; set; }
    public string? HolidayStartTime { get; set; }
    public string? WorkingDayEndTime { get; set; }
    public string? HolidayEndTime { get; set; }
    public bool IsCloseOnWorkingDay { get; set; }
    public bool IsCloseOnHoliday { get; set; }
}
