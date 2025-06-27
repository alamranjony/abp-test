using System;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.ShopDeliveryDetails;

public class ShopDeliveryDetail : FullAuditedAggregateRoot<Guid>, IMultiTenant
{
    public Guid? TenantId { get; set; }
    public DayOfWeek WorkingDaySchedule { get; set; }
    public DayOfWeek HolidaySchedule { get; set; }
    public string? WorkingDayStartTime { get; set; }
    public string? HolidayStartTime { get; set; }
    public string? WorkingDayEndTime { get; set; }
    public string? HolidayEndTime { get; set; }
    public bool IsCloseOnWorkingDay { get; set; }
    public bool IsCloseOnHoliday { get; set; }
    public Guid ShopId { get; set; }
}
