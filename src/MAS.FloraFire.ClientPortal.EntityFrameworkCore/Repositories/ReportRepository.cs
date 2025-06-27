using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.EntityFrameworkCore;
using MAS.FloraFire.ClientPortal.IRepositories;
using MAS.FloraFire.ClientPortal.Orders;
using Microsoft.EntityFrameworkCore;

namespace MAS.FloraFire.ClientPortal.Repositories;

public class ReportRepository(ClientPortalDbContext dbContext) : IReportRepository
{
    public async Task<List<Dictionary<string, object>>> GetEmployeeWorkHoursAsync(
        DateTime? fromDate,
        DateTime? toDate,
        List<Guid> stores,
        List<string> employees,
        List<Guid> departments
    )
    {
        string storeFilter = string.Empty;
        string employeeFilter = string.Empty;
        string departmentFilter = string.Empty;

        var parameters = new Dictionary<string, object?>
        {
            { "FromDate", fromDate.HasValue ? fromDate.Value : DBNull.Value },
            {
                "ToDate",
                toDate.HasValue ? toDate.Value.Date.AddHours(23).AddMinutes(59) : DBNull.Value
            },
        };

        if (stores.Any())
        {
            var storeParams = stores.Select((_, i) => $"@StoreId{i}").ToArray();
            storeFilter = $"AND s.Id IN ({string.Join(", ", storeParams)})";

            for (int i = 0; i < stores.Count; i++)
            {
                parameters[$"StoreId{i}"] = stores[i];
            }
        }

        if (employees.Any())
        {
            var employeeParams = employees.Select((_, i) => $"@EmployeeId{i}").ToArray();
            employeeFilter = $"AND e.EmployeeId IN ({string.Join(", ", employeeParams)})";

            for (int i = 0; i < employees.Count; i++)
            {
                parameters[$"EmployeeId{i}"] = employees[i];
            }
        }

        if (departments.Any())
        {
            var departmentParams = departments.Select((_, i) => $"@DepartmentId{i}").ToArray();
            departmentFilter = $"AND v.Id IN ({string.Join(", ", departmentParams)})";

            for (int i = 0; i < departments.Count; i++)
            {
                parameters[$"DepartmentId{i}"] = departments[i];
            }
        }

        var sqlQuery =
            $@"
SELECT 
e.EmployeeId
,MAX(CONCAT(e.FirstName, ' ', e.LastName)) AS EmployeeName
,s.StoreCode AS Location
,MAX(v.Name) AS Department
,SUM(CAST(DATEDIFF(MINUTE, c.CurrentTime, c.CheckoutTime) AS FLOAT) / 60) AS HoursWorked
,SUM(SUM(CAST(DATEDIFF(MINUTE, c.CurrentTime, c.CheckoutTime) AS FLOAT) / 60)) 
OVER (PARTITION BY e.EmployeeId ORDER BY c.DepartmentId 
ROWS BETWEEN UNBOUNDED PRECEDING AND CURRENT ROW) AS AccumulatedHoursWorked
FROM AppEmployees e
INNER JOIN AppCheckInOut c ON c.EmployeeId = e.EmployeeId 
INNER JOIN AppStore s ON s.Id = c.ShopId
INNER JOIN AppValue v ON v.Id = c.DepartmentId
WHERE (@FromDate IS NULL OR CAST(c.CurrentTime AS DATE) >= CAST(@FromDate AS DATE))
AND (@ToDate IS NULL OR c.CheckoutTime <= @ToDate)
{storeFilter}
{employeeFilter}
{departmentFilter}
GROUP BY e.EmployeeId, s.StoreCode, c.DepartmentId
ORDER BY e.EmployeeId, c.DepartmentId
";

        return await ExecuteSqlQueryAsync(sqlQuery, parameters);
    }

    public async Task<List<Dictionary<string, object>>> GetEmployeeWorkHoursWithOrdersAsync(
        DateTime? fromDate,
        DateTime? toDate,
        List<Guid> stores,
        List<string> employees,
        List<int> orderTypes,
        decimal? totalSubOrderAmount
    )
    {
        string storeFilter = string.Empty;
        string employeeFilter = string.Empty;
        string orderTypeFilter = string.Empty;
        string subOrderAmountFilter = string.Empty;
        string dateRangeCheckInFilter = string.Empty;
        string dateRangeOrderFilter = string.Empty;

        var parameters = new Dictionary<string, object?>
        {
            { "FromDate", fromDate.HasValue ? fromDate.Value : DBNull.Value },
            {
                "ToDate",
                toDate.HasValue ? toDate.Value.Date.AddHours(23).AddMinutes(59) : DBNull.Value
            },
        };

        if (fromDate.HasValue)
        {
            dateRangeCheckInFilter +=
                " AND CAST(c.CurrentTime AS DATE) >= CAST(@FromDate AS DATE) ";
            dateRangeOrderFilter +=
                " AND CAST( o.CreationTime AS DATE) >= CAST(@FromDate AS DATE) ";
        }

        if (toDate.HasValue)
        {
            dateRangeCheckInFilter += " AND c.CheckoutTime <= @ToDate ";
            dateRangeOrderFilter += " AND o.CreationTime <= @ToDate ";
        }

        if (stores != null && stores.Any())
        {
            var storeParams = stores.Select((_, i) => $"@StoreId{i}").ToArray();
            storeFilter = $"AND s.Id IN ({string.Join(", ", storeParams)})";

            for (int i = 0; i < stores.Count; i++)
            {
                parameters[$"StoreId{i}"] = stores[i];
            }
        }

        if (employees != null && employees.Any())
        {
            var employeeParams = employees.Select((_, i) => $"@EmployeeId{i}").ToArray();
            employeeFilter = $"AND e.EmployeeId IN ({string.Join(", ", employeeParams)})";

            for (int i = 0; i < employees.Count; i++)
            {
                parameters[$"EmployeeId{i}"] = employees[i];
            }
        }

        if (orderTypes != null && orderTypes.Any())
        {
            var orderTypeParams = orderTypes.Select((_, i) => $"@OrderType{i}").ToArray();
            orderTypeFilter = $"AND o.OrderType IN ({string.Join(", ", orderTypeParams)})";

            for (int i = 0; i < orderTypes.Count; i++)
            {
                parameters[$"OrderType{i}"] = orderTypes[i];
            }
        }

        if (totalSubOrderAmount > 0)
        {
            parameters["TotalAmount"] = totalSubOrderAmount.Value;
            subOrderAmountFilter =
                "AND (so.SubTotal = @TotalAmount OR o.OrderTotal = @TotalAmount)";
        }

        var sqlQuery =
            $@"
WITH EmployeeWorkHours AS (
SELECT 
e.EmployeeId,
MAX(e.EmployeeId + '-' + e.FirstName + ' ' + e.LastName) AS EmployeeName,
MAX(e.LocationId) AS LocationId,  
MAX(e.DepartmentValueId) AS DepartmentValueId,  
SUM(CASE 
    WHEN c.CheckoutTime IS NOT NULL 
    THEN DATEDIFF(MINUTE, c.CurrentTime, c.CheckoutTime) / 60.0 
    ELSE 0 
END) AS HoursWorked,
SUM(CASE 
    WHEN c.CheckoutTime IS NOT NULL 
    THEN DATEDIFF(MINUTE, c.CurrentTime, c.CheckoutTime) 
    ELSE 0 
END) AS MinutesWorked
FROM 
AppEmployees e
    INNER JOIN AppCheckInOut c ON e.EmployeeId = c.EmployeeId
    WHERE 1=1 
    {employeeFilter} {dateRangeCheckInFilter}
    GROUP BY e.EmployeeId
)
SELECT 
ewh.EmployeeId,
MAX(ewh.EmployeeName) AS EmployeeName,
ewh.HoursWorked,
ewh.MinutesWorked,
COUNT(DISTINCT so.Id) AS OrdersFilled, 
SUM(o.OrderTotal) AS ValueProduced,  
COUNT(DISTINCT CASE WHEN o.OrderType = {(int)OrderType.SO} THEN o.Id END) AS TotalPhoneOrder, 
COUNT(DISTINCT CASE WHEN o.OrderType = {(int)OrderType.SW} THEN o.Id END) AS TotalWalkingOrder 
FROM EmployeeWorkHours ewh
INNER JOIN AppOrders o ON ewh.EmployeeId = o.EmployeeId  
INNER JOIN AppSubOrders so ON so.OrderId = o.Id  
INNER JOIN AppStore s ON s.Id = ewh.LocationId  
INNER JOIN AppValue v ON ewh.DepartmentValueId = v.Id
WHERE o.OrderStatus = {(int)OrderStatus.Complete}
AND o.DeliveryStatus = {(int)OrderDeliveryStatus.Delivered}
{dateRangeOrderFilter}
{storeFilter}
{orderTypeFilter}
{subOrderAmountFilter}
GROUP BY ewh.EmployeeId, ewh.HoursWorked, ewh.MinutesWorked
ORDER BY ValueProduced DESC
;";

        return await ExecuteSqlQueryAsync(sqlQuery, parameters);
    }

    public async Task<List<Dictionary<string, object>>> GetEmployeePayPeriodSummaryAsync(
        DateTime? fromDate,
        DateTime? toDate,
        List<Guid> stores,
        List<Guid> departments,
        double dailyOverTime,
        double weeklyOverTime
    )
    {
        string storeFilter = string.Empty;
        string departmentFilter = string.Empty;

        var parameters = new Dictionary<string, object?>
        {
            { "FromDate", fromDate.HasValue ? fromDate.Value : DBNull.Value },
            {
                "ToDate",
                toDate.HasValue ? toDate.Value.Date.AddHours(23).AddMinutes(59) : DBNull.Value
            },
        };

        if (stores.Any())
        {
            var storeParams = stores.Select((_, i) => $"@StoreId{i}").ToArray();
            storeFilter = $"AND s.Id IN ({string.Join(", ", storeParams)})";

            for (int i = 0; i < stores.Count; i++)
            {
                parameters[$"StoreId{i}"] = stores[i];
            }
        }

        if (departments.Any())
        {
            var departmentParams = departments.Select((_, i) => $"@DepartmentId{i}").ToArray();
            departmentFilter = $"AND v.Id IN ({string.Join(", ", departmentParams)})";

            for (int i = 0; i < departments.Count; i++)
            {
                parameters[$"DepartmentId{i}"] = departments[i];
            }
        }

        var sqlQuery =
            $@"
WITH WorkHours AS (
SELECT 
e.EmployeeId,
CONCAT(e.FirstName, ' ', e.LastName) AS EmployeeName,
s.StoreCode AS Location,
v.Name AS Department,
CAST(c.CurrentTime AS DATE) AS WorkDate, 
CAST(DATEDIFF(MINUTE, c.CurrentTime, c.CheckoutTime) AS FLOAT) / 60 AS WorkedHours,

-- Identify Holiday (Saturday/Sunday)
CASE 
    WHEN DATENAME(WEEKDAY, c.CurrentTime) IN ('Saturday', 'Sunday') THEN 1
    ELSE 0
END AS IsHoliday,

-- Week Number Calculation
CASE 
    WHEN c.CurrentTime >= @FromDate AND c.CurrentTime < DATEADD(DAY, 7, @FromDate) 
        THEN 1  
    WHEN c.CurrentTime >= DATEADD(DAY, 7, @FromDate) AND c.CurrentTime <= @ToDate 
        THEN 2 
END AS WeekNum,

-- Month Number Calculation
CASE 
    WHEN c.CurrentTime >= @FromDate AND c.CurrentTime < DATEADD(DAY, 30, @FromDate) 
        THEN 1  
    WHEN c.CurrentTime >= DATEADD(DAY, 30, @FromDate) AND c.CurrentTime <= @ToDate 
        THEN 2  
END AS MonthNum

FROM AppEmployees e
INNER JOIN AppCheckInOut c ON c.EmployeeId = e.EmployeeId 
INNER JOIN AppStore s ON s.Id = c.ShopId
INNER JOIN AppValue v ON v.Id = c.DepartmentId
WHERE (@FromDate IS NULL OR c.CurrentTime >= @FromDate)
AND (@ToDate IS NULL OR c.CheckoutTime <= @ToDate)
{storeFilter}
{departmentFilter}
)

SELECT 
EmployeeId,
MAX(EmployeeName) AS EmployeeName, 
Location,
Department,
COUNT(DISTINCT WorkDate) AS DaysWorked, 

-- Weekly Calculations
SUM(CASE 
WHEN WeekNum = 1 AND IsHoliday = 0 THEN 
    (CASE WHEN WorkedHours > {dailyOverTime} THEN {dailyOverTime} ELSE WorkedHours END) 
WHEN WeekNum = 1 AND IsHoliday = 1 THEN 
    (CASE WHEN WorkedHours > {weeklyOverTime} THEN {weeklyOverTime} ELSE WorkedHours END)
ELSE 0 
END) AS Week1WorkedHour,

SUM(CASE 
WHEN WeekNum = 1 AND IsHoliday = 0 THEN 
    (CASE WHEN WorkedHours > {dailyOverTime} THEN WorkedHours - {dailyOverTime} ELSE 0 END) 
WHEN WeekNum = 1 AND IsHoliday = 1 THEN 
    (CASE WHEN WorkedHours > {weeklyOverTime} THEN WorkedHours - {weeklyOverTime} ELSE 0 END)
ELSE 0 
END) AS Week1OverTime,

SUM(CASE 
WHEN WeekNum = 2 AND IsHoliday = 0 THEN 
    (CASE WHEN WorkedHours > {dailyOverTime} THEN {dailyOverTime} ELSE WorkedHours END) 
WHEN WeekNum = 2 AND IsHoliday = 1 THEN 
    (CASE WHEN WorkedHours > {weeklyOverTime} THEN {weeklyOverTime} ELSE WorkedHours END)
ELSE 0 
END) AS Week2WorkedHour,

SUM(CASE 
WHEN WeekNum = 2 AND IsHoliday = 0 THEN 
    (CASE WHEN WorkedHours > {dailyOverTime} THEN WorkedHours - {dailyOverTime} ELSE 0 END) 
WHEN WeekNum = 2 AND IsHoliday = 1 THEN 
    (CASE WHEN WorkedHours > {weeklyOverTime} THEN WorkedHours - {weeklyOverTime} ELSE 0 END) 
ELSE 0 
END) AS Week2OverTime,

-- Monthly Calculations
SUM(CASE 
WHEN MonthNum = 1 AND IsHoliday = 0 THEN 
    (CASE WHEN WorkedHours > {dailyOverTime} THEN {dailyOverTime} ELSE WorkedHours END) 
WHEN MonthNum = 1 AND IsHoliday = 1 THEN 
    (CASE WHEN WorkedHours > {weeklyOverTime} THEN {weeklyOverTime} ELSE WorkedHours END)
ELSE 0 
END) AS Month1WorkedHour,

SUM(CASE 
WHEN MonthNum = 1 AND IsHoliday = 0 THEN 
    (CASE WHEN WorkedHours > {dailyOverTime} THEN WorkedHours - {dailyOverTime} ELSE 0 END) 
WHEN MonthNum = 1 AND IsHoliday = 1 THEN 
    (CASE WHEN WorkedHours > {weeklyOverTime} THEN WorkedHours - {weeklyOverTime} ELSE 0 END) 
ELSE 0 
END) AS Month1OverTime,

SUM(CASE 
WHEN MonthNum = 2 AND IsHoliday = 0 THEN 
    (CASE WHEN WorkedHours > {dailyOverTime} THEN {dailyOverTime} ELSE WorkedHours END) 
WHEN MonthNum = 2 AND IsHoliday = 1 THEN 
    (CASE WHEN WorkedHours > {weeklyOverTime} THEN {weeklyOverTime} ELSE WorkedHours END)
ELSE 0 
END) AS Month2WorkedHour,

SUM(CASE 
    WHEN MonthNum = 2 AND IsHoliday = 0 THEN 
        (CASE WHEN WorkedHours > {dailyOverTime} THEN WorkedHours - {dailyOverTime} ELSE 0 END) 
    WHEN MonthNum = 2 AND IsHoliday = 1 THEN 
        (CASE WHEN WorkedHours > {weeklyOverTime} THEN WorkedHours - {weeklyOverTime} ELSE 0 END) 
    ELSE 0 
END) AS Month2OverTime

FROM WorkHours
GROUP BY EmployeeId, Location, Department
ORDER BY EmployeeId;
";

        return await ExecuteSqlQueryAsync(sqlQuery, parameters);
    }

    public async Task<List<Dictionary<string, object>>> GetDriverTripSummaryAsync(
        DateTime fromDate,
        DateTime toDate
    )
    {
        var parameters = new Dictionary<string, object?>
        {
            { "FromDate", fromDate },
            { "ToDate", toDate.Date.AddHours(23).AddMinutes(59) },
        };

        var sqlQuery =
            $@"
WITH EmployeeWorkHours AS (
SELECT 
e.EmployeeId,
MAX(e.EmployeeId + '-' + e.FirstName + ' ' + e.LastName) AS EmployeeName,
SUM(CASE 
    WHEN c.CheckoutTime IS NOT NULL 
    THEN DATEDIFF(MINUTE, c.CurrentTime, c.CheckoutTime) / 60.0 
    ELSE 0 
END) AS HoursWorked
FROM 
AppEmployees e
INNER JOIN 
AppCheckInOut c ON e.EmployeeId = c.EmployeeId
WHERE 
CAST(c.CurrentTime AS DATE) >= CAST(@FromDate AS DATE)
AND c.CheckoutTime <= @ToDate
GROUP BY 
e.EmployeeId
),
EmployeeDriveTime AS (
SELECT
e.EmployeeId,
SUM(CASE 
    WHEN t.CheckedInAt IS NOT NULL AND t.CheckedOutAt IS NOT NULL 
    THEN DATEDIFF(MINUTE, t.CheckedOutAt,t.CheckedInAt) / 60.0 
    ELSE 0 
END) AS DriveTime,
SUM(DATEDIFF(MINUTE, 0, CAST(t.ETA AS TIME))) AS ETATotal,
COUNT(*) As TotalTrips
FROM 
AppTrips t
INNER JOIN 
AppEmployees e ON e.Id = t.DriverId
GROUP BY 
e.EmployeeId
)
SELECT 
ew.EmployeeId,
ew.EmployeeName,
ew.HoursWorked,
ISNULL(dt.DriveTime, 0) AS DriveTime,
dt.ETATotal AS Etatime,
dt.TotalTrips AS NoOfTrips
FROM 
EmployeeWorkHours ew
LEFT JOIN 
EmployeeDriveTime dt ON ew.EmployeeId = dt.EmployeeId
";

        return await ExecuteSqlQueryAsync(sqlQuery, parameters);
    }

    private async Task<List<Dictionary<string, object>>> ExecuteSqlQueryAsync(
        string sql,
        Dictionary<string, object?> parameters
    )
    {
        var resultList = new List<Dictionary<string, object>>();

        await using var connection = dbContext.Database.GetDbConnection();
        await connection.OpenAsync();

        await using var command = connection.CreateCommand();
        command.CommandText = sql;
        command.CommandType = CommandType.Text;

        if (parameters is not null)
        {
            foreach (var (key, value) in parameters)
            {
                var param = command.CreateParameter();
                param.ParameterName = key;
                param.Value = value ?? DBNull.Value;
                command.Parameters.Add(param);
            }
        }

        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            var row = Enumerable
                .Range(0, reader.FieldCount)
                .ToDictionary(
                    i => reader.GetName(i),
                    i =>
                        reader.IsDBNull(i)
                            ? GetDefaultType(reader.GetFieldType(i))
                            : reader.GetValue(i)
                );

            resultList.Add(row);
        }

        return resultList;
    }

    private static object GetDefaultType(Type type)
    {
        return type.IsValueType ? Activator.CreateInstance(type)! : "";
    }
}
