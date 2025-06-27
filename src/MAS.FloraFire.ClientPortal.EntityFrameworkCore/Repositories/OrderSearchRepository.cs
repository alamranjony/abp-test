using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.EntityFrameworkCore;
using MAS.FloraFire.ClientPortal.Orders;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.EntityFrameworkCore;

namespace MAS.FloraFire.ClientPortal.Repositories;

public class OrderSearchRepository : IOrderSearchRepository
{
    private readonly IDbContextProvider<ClientPortalDbContext> _dbContextProvider;

    public OrderSearchRepository(IDbContextProvider<ClientPortalDbContext> dbContextProvider)
    {
        _dbContextProvider = dbContextProvider;
    }

    public async Task<List<OrderSummary>> GetOrderSearchResultsAsync(
        string searchText,
        DateTime filterDateFrom,
        DateTime filterDateTo
    )
    {
        searchText = searchText.Trim();
        var tokens = TokenizeSearchText(searchText);
        var sqlConditions = BuildSqlConditions(tokens);
        var fullTextSearchKeyword = string.Join(
            " OR ",
            tokens.StringTokens.Select(token => $"\"{token}\"")
        );

        var dbContext = await _dbContextProvider.GetDbContextAsync();
        var results = await dbContext
            .Database.SqlQueryRaw<OrderSummary>(
                BuildSqlQuery(sqlConditions),
                new SqlParameter("@filterDateFrom", filterDateFrom),
                new SqlParameter("@filterDateTo", filterDateTo),
                new SqlParameter("@prefixSearch", fullTextSearchKeyword)
            )
            .AsNoTracking()
            .ToListAsync();

        return results;
    }

    private static SearchTokens TokenizeSearchText(string searchText)
    {
        var tokens = searchText.Split(
            '/',
            StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries
        );

        var stringTokens = new List<string>();
        var numberTokens = new List<int>();
        var decimalTokens = new List<decimal>();
        var cardTypeTokens = new List<string>();
        var orderTypeTokens = new List<int>();

        var preDefinedOrderTypeKeywords = GetPreDefinedOrderTypeKeywords();

        foreach (var token in tokens)
        {
            if (decimal.TryParse(token, out var decimalValue))
            {
                if (token.Contains('.'))
                {
                    decimalTokens.Add(decimalValue);
                }
                else
                {
                    if (int.TryParse(token, out var intValue))
                        numberTokens.Add(intValue);

                    stringTokens.Add(token);
                }
            }
            else
            {
                var normalizedToken = token.ToUpper();
                if (IsPredefinedCardType(normalizedToken))
                {
                    cardTypeTokens.Add(normalizedToken);
                }
                else if (
                    preDefinedOrderTypeKeywords.TryGetValue(normalizedToken, out var orderType)
                )
                {
                    orderTypeTokens.Add(orderType);
                }
                else
                {
                    stringTokens.Add(token);
                }
            }
        }

        return new SearchTokens(
            stringTokens,
            decimalTokens,
            numberTokens,
            cardTypeTokens,
            orderTypeTokens
        );
    }

    private static SqlConditions BuildSqlConditions(SearchTokens tokens)
    {
        var fullTextSearchColumnsCondition = new StringBuilder();

        if (tokens.StringTokens.Any())
        {
            fullTextSearchColumnsCondition.AppendLine(
                @"
                CONTAINS((
                    so.SpecialInstruction,
                    so.OrderDetails), @prefixSearch) 

                OR CONTAINS((
                    o.AdditionalComment), @prefixSearch) 

                OR CONTAINS((
                    p.Name, 
                    p.Description,
                    p.Comment), @prefixSearch)

                OR CONTAINS((
                    r.FirstName,
                    r.LastName,
                    r.Address1,
                    r.Address2), @prefixSearch) 

                OR CONTAINS((
                    dd.SpecialInstruction), @prefixSearch)

                OR CONTAINS((
                    rp.CardMessage), @prefixSearch)
                    
                OR CONTAINS((
                    c.Name,
                    c.Address1,
                    c.Address2,
                    c.Comment,
                    c.CustomerReference), @prefixSearch)
                    
                OR CONTAINS((
                    e.DisplayName), @prefixSearch)
        "
            );
            if (
                tokens.StringTokens.Any()
                || tokens.DecimalTokens.Any()
                || tokens.NumberTokens.Any()
                || tokens.CardTypeTokens.Any()
                || tokens.OrderTypeTokens.Any()
            )
                fullTextSearchColumnsCondition.AppendLine(" OR ");
        }

        var nonFullTextColumns = new List<string>
        {
            BuildColumnConditions("ph.TransactionId", tokens.StringTokens),
            BuildColumnConditions("ph.GiftCardNumber", tokens.StringTokens),
            BuildColumnConditions("ph.CheckNumber", tokens.StringTokens),
            BuildColumnConditions("ph.CardLastFourDigits", tokens.StringTokens),
            BuildColumnConditions("d.DiscountCode", tokens.StringTokens),
            BuildColumnConditions("ft.TransactionNumber", tokens.StringTokens),
            BuildColumnConditions("p.ProductCode", tokens.StringTokens),
            BuildColumnConditions("p.Sku", tokens.StringTokens),
            BuildColumnConditions("r.ZipCode", tokens.StringTokens),
            BuildColumnConditions("r.PhoneNumber", tokens.StringTokens),
            BuildColumnConditions("r.Email", tokens.StringTokens),
            BuildColumnConditions("cpd.PhoneNumber", tokens.StringTokens),
            BuildColumnConditions("ced.Email", tokens.StringTokens),
            BuildColumnConditions("e.EmployeeId", tokens.StringTokens),
            BuildColumnConditions("o.OrderTotal", tokens.DecimalTokens),
            BuildColumnConditions("so.SubOrderNumber", tokens.NumberTokens),
            BuildColumnConditions("o.OrderNumber", tokens.NumberTokens),
            BuildColumnConditions("c.CustomerId", tokens.NumberTokens),
            BuildColumnConditions("ph.CardType", tokens.CardTypeTokens),
            BuildColumnConditions("o.OrderType", tokens.OrderTypeTokens),
        };

        var nonFullTextColumnsCondition = string.Join(
            " OR ",
            nonFullTextColumns.Where(c => !string.IsNullOrWhiteSpace(c))
        );

        return new SqlConditions(
            fullTextSearchColumnsCondition.ToString(),
            nonFullTextColumnsCondition
        );
    }

    private static string BuildColumnConditions<T>(string columnName, IEnumerable<T> values)
    {
        if (!values.Any())
            return string.Empty;

        return string.Join(" OR ", values.Select(value => $"{columnName} = '{value}'"));
    }

    private static string BuildSqlQuery(SqlConditions conditions)
    {
        return $@"
            SELECT
                so.SubOrderNumber,
                o.Id AS OrderId,
                o.OrderNumber,
                o.OrderType,
                o.OrderTotal,
                MIN(ft.TransactionNumber) AS TransactionNumber,
                MIN(p.Name) AS ProductName,
                MIN(p.ProductCode) AS ProductCode,
                MIN(p.Sku) AS Sku,
                CONCAT(MIN(r.FirstName), ' ', MIN(r.LastName)) AS RecipientName,
                CONCAT(MIN(r.Address1), ' ', MIN(r.Address2)) AS RecipientAddress,
                MIN(r.City) AS RecipientCity,
                MIN(r.ZipCode) AS RecipientZipCode,
                MIN(r.PhoneNumber) AS RecipientPhoneNumber,
                MIN(r.Email) AS RecipientEmail,
                MIN(c.Name) AS CustomerName,
                CONCAT(MIN(c.Address1), ' ', MIN(c.Address2)) AS CustomerAddress,
                MIN(c.City) AS CustomerCity,
                MIN(c.Zip) AS CustomerZip,
                MIN(d.DiscountCode) AS DiscountCode,
                MIN(e.DisplayName) AS EmployeeName
            FROM dbo.AppSubOrders so
            INNER JOIN dbo.AppOrders o ON so.OrderId = o.Id
            INNER JOIN dbo.AppProduct p ON so.ProductId = p.Id
            LEFT JOIN dbo.AppDiscounts d ON so.DiscountId = d.Id
            LEFT JOIN dbo.AppRecipients r ON so.RecipientId = r.Id
            LEFT JOIN dbo.AppDeliveryDetails dd ON so.DeliveryDetailId = dd.Id
            LEFT JOIN dbo.AppDeliveryZones dz ON dd.DeliveryZoneId = dz.Id
            LEFT JOIN dbo.AppRecipientPersonalizations rp ON so.Id = rp.SubOrderId
            LEFT JOIN dbo.AppCustomer c ON o.CustomerId = c.Id
            LEFT JOIN dbo.AppPhoneDirectory cpd ON c.Id = cpd.EntityId
            LEFT JOIN dbo.AppEmailDirectory ced ON c.Id = ced.EntityId
            LEFT JOIN dbo.AppPaymentHistories ph ON o.Id = ph.OrderId
            LEFT JOIN dbo.AppFinancialTransactions ft ON o.Id = ft.OrderId
            LEFT JOIN dbo.AppEmployees e ON e.EmployeeId = o.EmployeeId
            WHERE so.CreationTime BETWEEN @filterDateFrom AND @filterDateTo
            AND {conditions.FullTextSearch}
                ({conditions.NonFullTextSearchConditions})
            GROUP BY 
                so.SubOrderNumber,
                o.Id,
                o.OrderNumber,
                o.OrderType,
                o.OrderTotal";
    }

    private static HashSet<string> GetPredefinedCardTypes()
    {
        return new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "MC",
            "Visa",
            "Disc",
            "Amex",
        };
    }

    private static bool IsPredefinedCardType(string cardType)
    {
        var predefined = GetPredefinedCardTypes();
        return predefined.Contains(cardType);
    }

    private static Dictionary<string, int> GetPreDefinedOrderTypeKeywords()
    {
        return new Dictionary<string, int>
        {
            { "SW", 1 },
            { "SO", 2 },
            { "PO", 3 },
            { "DO", 4 },
            { "PU", 5 },
            { "IVCR", 6 },
            { "WEB", 7 },
            { "WO", 8 },
            { "RP", 9 },
            { "RD", 10 },
            { "PHO", 11 },
        };
    }
}

public record SearchTokens(
    List<string> StringTokens,
    List<decimal> DecimalTokens,
    List<int> NumberTokens,
    List<string> CardTypeTokens,
    List<int> OrderTypeTokens
);

public record SqlConditions(string FullTextSearch, string NonFullTextSearchConditions);
