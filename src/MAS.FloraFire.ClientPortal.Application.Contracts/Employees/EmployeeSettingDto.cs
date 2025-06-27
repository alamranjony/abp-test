using System;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.Employees;

public class EmployeeSettingDto : IMultiTenant
{
    public double AutoCheckOut { get; set; }
    public double AutoLogOff { get; set; }
    public ClockType ClockType { get; set; }
    public double DailyOvertimeThreshold { get; set; }
    public double WeeklyOvertimeThreshold { get; set; }
    public DateTime FirstPayrollOfYear { get; set; }
    public PayrollFrequency PayrollFrequency { get; set; }
    public Guid? TenantId { get; }
}
