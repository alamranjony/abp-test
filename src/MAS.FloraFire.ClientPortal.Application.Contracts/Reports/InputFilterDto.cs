using System;
using System.Collections.Generic;

namespace MAS.FloraFire.ClientPortal.Reports;

public class InputFilterDto
{
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public List<Guid> Stores { get; set; } = [];
    public List<string> Employees { get; set; } = [];
    public List<Guid> Departments { get; set; } = [];
    public List<int> OrderTypes { get; set; } = [];
    public decimal? TotalSubOrderAmount { get; set; }
    public double? DailyOverTime { get; set; }
    public double? WeeklyOverTime { get; set; }
}
