using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Deliveries;
using MAS.FloraFire.ClientPortal.EntityFrameworkCore;
using MAS.FloraFire.ClientPortal.IRepositories;
using MAS.FloraFire.ClientPortal.Orders;
using MAS.FloraFire.ClientPortal.Recipients;
using Microsoft.EntityFrameworkCore;

namespace MAS.FloraFire.ClientPortal.Repositories;

public class CheckoutBoxRepository(ClientPortalDbContext dbContext) : ICheckoutBoxRepository
{
    public async Task<List<Dictionary<string, object>>> GetCheckOutBoxListAsync(List<Guid> stores)
    {
        string storeFilter = string.Empty;
        var parameters = new Dictionary<string, object?>();

        if (stores.Any())
        {
            var storeParams = stores.Select((_, i) => $"@StoreId{i}").ToArray();
            storeFilter = $"AND s.Id IN ({string.Join(", ", storeParams)})";

            for (int i = 0; i < stores.Count; i++)
            {
                parameters[$"StoreId{i}"] = stores[i];
            }
        }

        var queryParts = new List<string>
        {
            GetPendingWireOutsQuery(storeFilter),
            GetPendingPhoneOutQuery(storeFilter),
            GetRejectsAndProblemWireOutQuery(storeFilter),
            GetPendingFloristCorrespondenceQuery(),
            GetOrdersToBeCleanedQuery(storeFilter),
            GetInternetOrdersToBeCleanedQuery(storeFilter),
            GetHospitalOrdersForRoomVerificationQuery(storeFilter),
            GetFuneralTimeVerificationQuery(storeFilter),
            GetEmployeeOrdersReviewQuery(storeFilter),
            GetOnHoldOrdersQuery(storeFilter),
            GetUnapprovedCreditCardsQuery(storeFilter),
            GetFringeOrdersQuery(storeFilter),
            GetSpecialHandlingOrdersQuery(storeFilter),
            GetFraudCheckQuery(storeFilter),
            GetDeliveryProblemsQuery(storeFilter),
            GetGeneralMessagesQuery(),
            GetCustomerServiceProblemQuery(storeFilter),
            GetCustomerServicePendingCorrespondenceQuery(),
        };

        var combined = string.Join("\nUNION ALL\n", queryParts);

        var sqlQuery =
            @$"
SELECT 
    CategoryType,
    SUM(PastOrders) AS PastOrders,
    SUM(TodaysOrders) AS TodaysOrders,
    SUM(FutureOrders) AS FutureOrders,
    SUM(TotalOrders) AS TotalOrders
FROM (
    {combined}
) AS CombinedOrders
GROUP BY CategoryType
";

        return await ExecuteSqlQueryAsync(sqlQuery, parameters);
    }

    private static string GetPendingWireOutsQuery(string storeFilter) =>
        $@"
SELECT 
	'PendingWireOuts' AS CategoryType,
    SUM(CASE WHEN CAST(sub.DeliveredDate AS DATE) < CAST(GETUTCDATE() AS DATE) THEN 1 ELSE 0 END) AS PastOrders,
    SUM(CASE WHEN CAST(sub.DeliveredDate AS DATE) = CAST(GETUTCDATE() AS DATE) THEN 1 ELSE 0 END) AS TodaysOrders,
    SUM(CASE WHEN CAST(sub.DeliveredDate AS DATE) > CAST(GETUTCDATE() AS DATE) THEN 1 ELSE 0 END) AS FutureOrders,
    SUM(CASE WHEN CAST(sub.DeliveredDate AS DATE) IS NOT NULL THEN 1 ELSE 0 END) AS TotalOrders
FROM AppOrders o 
INNER JOIN AppSubOrders sub ON sub.OrderId = o.Id
INNER JOIN AppStore s ON s.Id = o.CurrentStoreId
INNER JOIN AppDeliveryDetails dd ON dd.Id = sub.DeliveryDetailId
WHERE 1 = 1 
AND dd.DeliveryType = {(int)DeliveryType.WireOut} 
AND o.OrderType = {(int)OrderType.WO}
{storeFilter}
";

    private static string GetPendingPhoneOutQuery(string storeFilter) =>
        $@"
SELECT 
    'PendingPhoneOut' AS CategoryType,
    SUM(CASE WHEN CAST(sub.DeliveredDate AS DATE) < CAST(GETUTCDATE() AS DATE) THEN 1 ELSE 0 END) AS PastOrders,
    SUM(CASE WHEN CAST(sub.DeliveredDate AS DATE) = CAST(GETUTCDATE() AS DATE) THEN 1 ELSE 0 END) AS TodaysOrders,
    SUM(CASE WHEN CAST(sub.DeliveredDate AS DATE) > CAST(GETUTCDATE() AS DATE) THEN 1 ELSE 0 END) AS FutureOrders,
    COUNT(*) AS TotalOrders
FROM AppOrders o
INNER JOIN AppSubOrders sub ON sub.OrderId = o.Id
INNER JOIN AppStore s ON s.Id = o.CurrentStoreId
INNER JOIN AppDeliveryDetails dd ON dd.Id = sub.DeliveryDetailId
WHERE dd.DeliveryType = {(int)DeliveryType.PhoneOut}
AND o.OrderType = {(int)OrderType.PO}
{storeFilter}
";

    private static string GetRejectsAndProblemWireOutQuery(string storeFilter) =>
        $@"
SELECT
    'RejectsAndProblemWireOut' AS OrderType,
    SUM(CASE WHEN CAST(sub.DeliveredDate AS DATE) < CAST(GETUTCDATE() AS DATE) THEN 1 ELSE 0 END) AS PastOrders,
    SUM(CASE WHEN CAST(sub.DeliveredDate AS DATE) = CAST(GETUTCDATE() AS DATE) THEN 1 ELSE 0 END) AS TodaysOrders,
    SUM(CASE WHEN CAST(sub.DeliveredDate AS DATE) > CAST(GETUTCDATE() AS DATE) THEN 1 ELSE 0 END) AS FutureOrders,
    SUM(CASE WHEN CAST(sub.DeliveredDate AS DATE) IS NOT NULL THEN 1 ELSE 0 END) AS TotalOrders
FROM AppOrders o
INNER JOIN AppSubOrders sub ON sub.OrderId = o.Id
INNER JOIN AppStore s ON s.Id = o.CurrentStoreId
INNER JOIN AppDeliveryDetails dd ON dd.Id = sub.DeliveryDetailId
WHERE 1 = 1
AND o.OrderStatus = {(int)OrderStatus.Reject}
AND dd.DeliveryType = {(int)DeliveryType.WireOut}
{storeFilter}
";

    private static string GetPendingFloristCorrespondenceQuery() =>
        $@"
SELECT
	'PendingFloristCorrespondence' AS OrderType,
	0 AS PastOrders,
	0 AS TodaysOrders,
	0 AS FutureOrders,
	0 AS TotalOrders
FROM AppOrders
";

    private static string GetOrdersToBeCleanedQuery(string storeFilter) =>
        $@"
SELECT
	'OrdersToBeCleaned' AS OrderType,
	SUM(CASE WHEN CAST(sub.DeliveredDate AS DATE) < CAST(GETUTCDATE() AS DATE) THEN 1 ELSE 0 END) AS PastOrders,
	SUM(CASE WHEN CAST(sub.DeliveredDate AS DATE) = CAST(GETUTCDATE() AS DATE) THEN 1 ELSE 0 END) AS TodaysOrders,
	SUM(CASE WHEN CAST(sub.DeliveredDate AS DATE) > CAST(GETUTCDATE() AS DATE) THEN 1 ELSE 0 END) AS FutureOrders,
	SUM(CASE WHEN CAST(sub.DeliveredDate AS DATE) IS NOT NULL THEN 1 ELSE 0 END) AS TotalOrders
FROM AppOrders o
INNER JOIN AppSubOrders sub ON sub.OrderId = o.Id
INNER JOIN AppStore s ON s.Id = o.CurrentStoreId
WHERE 1 = 1
AND o.OrderStatus = {(int)OrderStatus.InProgress}
{storeFilter}
";

    private static string GetInternetOrdersToBeCleanedQuery(string storeFilter) =>
        $@"
SELECT
	'InternetOrdersToBeCleaned' AS OrderType,
	SUM(CASE WHEN CAST(sub.DeliveredDate AS DATE) < CAST(GETUTCDATE() AS DATE) THEN 1 ELSE 0 END) AS PastOrders,
	SUM(CASE WHEN CAST(sub.DeliveredDate AS DATE) = CAST(GETUTCDATE() AS DATE) THEN 1 ELSE 0 END) AS TodaysOrders,
	SUM(CASE WHEN CAST(sub.DeliveredDate AS DATE) > CAST(GETUTCDATE() AS DATE) THEN 1 ELSE 0 END) AS FutureOrders,
	SUM(CASE WHEN CAST(sub.DeliveredDate AS DATE) IS NOT NULL THEN 1 ELSE 0 END) AS TotalOrders
FROM AppOrders o
INNER JOIN AppSubOrders sub ON sub.OrderId = o.Id
INNER JOIN AppStore s ON s.Id = o.CurrentStoreId
WHERE 1 = 1
AND o.OrderType = {(int)OrderType.WI}
AND o.OrderStatus != {(int)OrderStatus.Complete}
{storeFilter}
";

    private static string GetHospitalOrdersForRoomVerificationQuery(string storeFilter) =>
        $@"
SELECT
	'HospitalOrdersForRoomVerification' AS OrderType,
	SUM(CASE WHEN CAST(sub.DeliveredDate AS DATE) < CAST(GETUTCDATE() AS DATE) THEN 1 ELSE 0 END) AS PastOrders,
	SUM(CASE WHEN CAST(sub.DeliveredDate AS DATE) = CAST(GETUTCDATE() AS DATE) THEN 1 ELSE 0 END) AS TodaysOrders,
	SUM(CASE WHEN CAST(sub.DeliveredDate AS DATE) > CAST(GETUTCDATE() AS DATE) THEN 1 ELSE 0 END) AS FutureOrders,
	SUM(CASE WHEN CAST(sub.DeliveredDate AS DATE) IS NOT NULL THEN 1 ELSE 0 END) AS TotalOrders
FROM AppOrders o
INNER JOIN AppSubOrders sub ON sub.OrderId = o.Id
INNER JOIN AppStore s ON s.Id = o.CurrentStoreId
WHERE 1 = 1
AND sub.OccasionCode = {(int)OccasionCode.Hospital}
AND o.OrderStatus = {(int)OrderStatus.Review}
AND o.ReviewStatus = {(int)ReviewStatus.Pending}
{storeFilter}
";

    private static string GetFuneralTimeVerificationQuery(string storeFilter) =>
        $@"
SELECT
	'FuneralTimeVerification' AS OrderType,
	SUM(CASE WHEN CAST(sub.DeliveredDate AS DATE) < CAST(GETUTCDATE() AS DATE) THEN 1 ELSE 0 END) AS PastOrders,
	SUM(CASE WHEN CAST(sub.DeliveredDate AS DATE) = CAST(GETUTCDATE() AS DATE) THEN 1 ELSE 0 END) AS TodaysOrders,
	SUM(CASE WHEN CAST(sub.DeliveredDate AS DATE) > CAST(GETUTCDATE() AS DATE) THEN 1 ELSE 0 END) AS FutureOrders,
	SUM(CASE WHEN CAST(sub.DeliveredDate AS DATE) IS NOT NULL THEN 1 ELSE 0 END) AS TotalOrders
FROM AppOrders o
INNER JOIN AppSubOrders sub ON sub.OrderId = o.Id
INNER JOIN AppStore s ON s.Id = o.CurrentStoreId
WHERE 1 = 1
AND sub.OccasionCode = {(int)OccasionCode.Funeral}
AND o.OrderStatus = {(int)OrderStatus.Review}
AND o.ReviewStatus = {(int)ReviewStatus.Pending}
{storeFilter}
";

    private static string GetEmployeeOrdersReviewQuery(string storeFilter) =>
        $@"
SELECT
	'EmployeeOrdersReview' AS OrderType,
	SUM(CASE WHEN CAST(sub.DeliveredDate AS DATE) < CAST(GETUTCDATE() AS DATE) THEN 1 ELSE 0 END) AS PastOrders,
	SUM(CASE WHEN CAST(sub.DeliveredDate AS DATE) = CAST(GETUTCDATE() AS DATE) THEN 1 ELSE 0 END) AS TodaysOrders,
	SUM(CASE WHEN CAST(sub.DeliveredDate AS DATE) > CAST(GETUTCDATE() AS DATE) THEN 1 ELSE 0 END) AS FutureOrders,
	SUM(CASE WHEN CAST(sub.DeliveredDate AS DATE) IS NOT NULL THEN 1 ELSE 0 END) AS TotalOrders
FROM AppOrders o
INNER JOIN AppSubOrders sub ON sub.OrderId = o.Id
INNER JOIN AppStore s ON s.Id = o.CurrentStoreId
INNER JOIN AppEmployees e ON e.EmployeeId = o.EmployeeId
WHERE 1 = 1
AND o.OrderStatus = {(int)OrderStatus.Review}
AND o.ReviewStatus = {(int)ReviewStatus.Pending}
AND o.EmployeeId is not null
AND LTRIM(RTRIM(o.EmployeeId)) <> ''
AND e.IsEmployeeOrderReview = 1
{storeFilter}
";

    private static string GetOnHoldOrdersQuery(string storeFilter) =>
        $@"
SELECT
	'OnHoldOrders' AS OrderType,
	SUM(CASE WHEN CAST(sub.DeliveredDate AS DATE) < CAST(GETUTCDATE() AS DATE) THEN 1 ELSE 0 END) AS PastOrders,
	SUM(CASE WHEN CAST(sub.DeliveredDate AS DATE) = CAST(GETUTCDATE() AS DATE) THEN 1 ELSE 0 END) AS TodaysOrders,
	SUM(CASE WHEN CAST(sub.DeliveredDate AS DATE) > CAST(GETUTCDATE() AS DATE) THEN 1 ELSE 0 END) AS FutureOrders,
	SUM(CASE WHEN CAST(sub.DeliveredDate AS DATE) IS NOT NULL THEN 1 ELSE 0 END) AS TotalOrders
FROM AppOrders o
INNER JOIN AppSubOrders sub ON sub.OrderId = o.Id
INNER JOIN AppStore s ON s.Id = o.CurrentStoreId
WHERE 1 = 1
AND o.OrderStatus = {(int)OrderStatus.Hold}
{storeFilter}
";

    private static string GetUnapprovedCreditCardsQuery(string storeFilter) =>
        $@"
SELECT
	'UnapprovedCreditCards' AS OrderType,
	SUM(CASE WHEN CAST(sub.DeliveredDate AS DATE) < CAST(GETUTCDATE() AS DATE) THEN 1 ELSE 0 END) AS PastOrders,
	SUM(CASE WHEN CAST(sub.DeliveredDate AS DATE) = CAST(GETUTCDATE() AS DATE) THEN 1 ELSE 0 END) AS TodaysOrders,
	SUM(CASE WHEN CAST(sub.DeliveredDate AS DATE) > CAST(GETUTCDATE() AS DATE) THEN 1 ELSE 0 END) AS FutureOrders,
	SUM(CASE WHEN CAST(sub.DeliveredDate AS DATE) IS NOT NULL THEN 1 ELSE 0 END) AS TotalOrders
FROM AppOrders o
INNER JOIN AppSubOrders sub ON sub.OrderId = o.Id
INNER JOIN AppStore s ON s.Id = o.CurrentStoreId
INNER JOIN AppUnapprovedCreditCardOrders u on u.OrderId = o.Id
WHERE 1 = 1
AND o.OrderStatus != {(int)OrderStatus.Complete}
{storeFilter}
";

    private static string GetFringeOrdersQuery(string storeFilter) =>
        $@"
SELECT
	'FringeOrders' AS OrderType,
	ISNULL(SUM(CASE WHEN CAST(sub.DeliveredDate AS DATE) < CAST(GETUTCDATE() AS DATE) THEN 1 ELSE 0 END), 0) AS PastOrders,
	ISNULL(SUM(CASE WHEN CAST(sub.DeliveredDate AS DATE) = CAST(GETUTCDATE() AS DATE) THEN 1 ELSE 0 END), 0) AS TodaysOrders,
	ISNULL(SUM(CASE WHEN CAST(sub.DeliveredDate AS DATE) > CAST(GETUTCDATE() AS DATE) THEN 1 ELSE 0 END), 0) AS FutureOrders,
	ISNULL(SUM(CASE WHEN CAST(sub.DeliveredDate AS DATE) IS NOT NULL THEN 1 ELSE 0 END), 0) AS TotalOrders
FROM AppOrders o
INNER JOIN AppSubOrders sub ON sub.OrderId = o.Id
INNER JOIN AppDeliveryDetails dd ON dd.Id = sub.DeliveryDetailId
INNER JOIN AppStore s ON s.Id = o.CurrentStoreId
WHERE 1=1
AND dd.DeliveryType = {(int)DeliveryType.Fringe}
AND o.OrderStatus = {(int)OrderStatus.Review}
AND o.ReviewStatus = {(int)ReviewStatus.Pending}
{storeFilter}
";

    private static string GetSpecialHandlingOrdersQuery(string storeFilter) =>
        $@"
SELECT
	'SpecialHandlingOrders' AS OrderType,
	SUM(CASE WHEN CAST(sub.DeliveredDate AS DATE) < CAST(GETUTCDATE() AS DATE) THEN 1 ELSE 0 END) AS PastOrders,
	SUM(CASE WHEN CAST(sub.DeliveredDate AS DATE) = CAST(GETUTCDATE() AS DATE) THEN 1 ELSE 0 END) AS TodaysOrders,
	SUM(CASE WHEN CAST(sub.DeliveredDate AS DATE) > CAST(GETUTCDATE() AS DATE) THEN 1 ELSE 0 END) AS FutureOrders,
	SUM(CASE WHEN CAST(sub.DeliveredDate AS DATE) IS NOT NULL THEN 1 ELSE 0 END) AS TotalOrders
FROM AppOrders o
INNER JOIN AppSubOrders sub ON sub.OrderId = o.Id
INNER JOIN AppStore s ON s.Id = o.CurrentStoreId
WHERE 1 = 1
AND o.ReviewType = {(int)ReviewType.SpecialHandling}
AND o.OrderStatus = {(int)OrderStatus.Review}
AND o.ReviewStatus = {(int)ReviewStatus.Pending}
{storeFilter}
";

    private static string GetFraudCheckQuery(string storeFilter) =>
        $@"
SELECT
	'FraudCheck' AS OrderType,
	SUM(CASE WHEN CAST(sub.DeliveredDate AS DATE) < CAST(GETUTCDATE() AS DATE) THEN 1 ELSE 0 END) AS PastOrders,
	SUM(CASE WHEN CAST(sub.DeliveredDate AS DATE) = CAST(GETUTCDATE() AS DATE) THEN 1 ELSE 0 END) AS TodaysOrders,
	SUM(CASE WHEN CAST(sub.DeliveredDate AS DATE) > CAST(GETUTCDATE() AS DATE) THEN 1 ELSE 0 END) AS FutureOrders,
	SUM(CASE WHEN CAST(sub.DeliveredDate AS DATE) IS NOT NULL THEN 1 ELSE 0 END) AS TotalOrders
FROM AppOrders o
INNER JOIN AppSubOrders sub ON sub.OrderId = o.Id
INNER JOIN AppStore s ON s.Id = o.CurrentStoreId
WHERE 1 = 1
AND o.ReviewType = {(int)ReviewType.FraudCheck}
AND o.OrderStatus = {(int)OrderStatus.Review}
AND o.ReviewStatus = {(int)ReviewStatus.Pending}
{storeFilter}
";

    private static string GetDeliveryProblemsQuery(string storeFilter) =>
        $@"
SELECT
	'DeliveryProblems' AS OrderType,
	SUM(CASE WHEN CAST(sub.DeliveredDate AS DATE) < CAST(GETUTCDATE() AS DATE) THEN 1 ELSE 0 END) AS PastOrders,
	SUM(CASE WHEN CAST(sub.DeliveredDate AS DATE) = CAST(GETUTCDATE() AS DATE) THEN 1 ELSE 0 END) AS TodaysOrders,
	SUM(CASE WHEN CAST(sub.DeliveredDate AS DATE) > CAST(GETUTCDATE() AS DATE) THEN 1 ELSE 0 END) AS FutureOrders,
	SUM(CASE WHEN CAST(sub.DeliveredDate AS DATE) IS NOT NULL THEN 1 ELSE 0 END) AS TotalOrders
FROM AppOrders o
INNER JOIN AppSubOrders sub ON sub.OrderId = o.Id
INNER JOIN AppStore s ON s.Id = o.CurrentStoreId
WHERE 1 = 1
AND o.OrderStatus = {(int)OrderStatus.Cancelled}
AND sub.DeliveryStatus = {(int)SubOrderDeliveryStatus.Failed}
{storeFilter}
";

    private static string GetGeneralMessagesQuery() =>
        $@"
SELECT
	'GeneralMessages' AS OrderType,
	0 AS PastOrders,
	0 AS TodaysOrders,
	0 AS FutureOrders,
	0 AS TotalOrders
FROM AppOrders
";

    private static string GetCustomerServiceProblemQuery(string storeFilter) =>
        $@"
SELECT
	'CustomerServiceProblem' AS OrderType,
	SUM(CASE WHEN CAST(sub.DeliveredDate AS DATE) < CAST(GETUTCDATE() AS DATE) THEN 1 ELSE 0 END) AS PastOrders,
	SUM(CASE WHEN CAST(sub.DeliveredDate AS DATE) = CAST(GETUTCDATE() AS DATE) THEN 1 ELSE 0 END) AS TodaysOrders,
	SUM(CASE WHEN CAST(sub.DeliveredDate AS DATE) > CAST(GETUTCDATE() AS DATE) THEN 1 ELSE 0 END) AS FutureOrders,
	SUM(CASE WHEN CAST(sub.DeliveredDate AS DATE) IS NOT NULL THEN 1 ELSE 0 END) AS TotalOrders
FROM AppOrders o
INNER JOIN AppSubOrders sub ON sub.OrderId = o.Id
INNER JOIN AppStore s ON s.Id = o.CurrentStoreId
WHERE 1 = 1
AND o.OrderStatus = {(int)OrderStatus.Cancelled}
AND o.ReplacementReasonValueId is not null
AND LTRIM(RTRIM(o.ReplacementReasonValueId)) <> ''
{storeFilter}
";

    private static string GetCustomerServicePendingCorrespondenceQuery() =>
        $@"
SELECT
	'CustomerServicePendingCorrespondence' AS OrderType,
	0 AS PastOrders,
	0 AS TodaysOrders,
	0 AS FutureOrders,
	0 AS TotalOrders
FROM AppOrders
";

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
