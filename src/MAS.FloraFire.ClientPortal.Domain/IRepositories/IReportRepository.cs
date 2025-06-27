using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MAS.FloraFire.ClientPortal.IRepositories;

public interface IReportRepository
{
    Task<List<Dictionary<string, object>>> GetEmployeeWorkHoursAsync(
        DateTime? fromDate,
        DateTime? toDate,
        List<Guid> stores,
        List<string> employees,
        List<Guid> departments
    );

    Task<List<Dictionary<string, object>>> GetEmployeeWorkHoursWithOrdersAsync(
        DateTime? fromDate,
        DateTime? toDate,
        List<Guid> stores,
        List<string> employees,
        List<int> orderTypes,
        decimal? totalSubOrderAmount
    );

    Task<List<Dictionary<string, object>>> GetEmployeePayPeriodSummaryAsync(
        DateTime? fromDate,
        DateTime? toDate,
        List<Guid> stores,
        List<Guid> departments,
        double dailyOverTime,
        double weeklyOverTime
    );

    Task<List<Dictionary<string, object>>> GetDriverTripSummaryAsync(
        DateTime fromDate,
        DateTime toDate
    );
}
