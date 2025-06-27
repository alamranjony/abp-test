using Serilog.Sinks.MSSqlServer;

namespace MAS.FloraFire.ClientPortal.Middlewares;

public static class ErrorLogColumnOptions
{
    public static ColumnOptions GetColumnOption()
    {
        var columnOptions = new ColumnOptions();
        columnOptions.Store.Remove(StandardColumn.Properties);
        columnOptions.Store.Remove(StandardColumn.MessageTemplate);
        columnOptions.Message = new ColumnOptions.MessageColumnOptions
        {
            ColumnName = "ShortMessage",
        };
        columnOptions.Exception = new ColumnOptions.ExceptionColumnOptions
        {
            ColumnName = "FullMessage",
        };

        columnOptions.AdditionalColumns =
        [
            new SqlColumn("IpAddress", System.Data.SqlDbType.NVarChar, dataLength: 100),
            new SqlColumn("PageUrl", System.Data.SqlDbType.NVarChar),
            new SqlColumn("ReferredUrl", System.Data.SqlDbType.NVarChar),
            new SqlColumn("Username", System.Data.SqlDbType.NVarChar),
            new SqlColumn("StoreName", System.Data.SqlDbType.NVarChar),
            new SqlColumn("TenantName", System.Data.SqlDbType.NVarChar, dataLength: 100),
        ];

        return columnOptions;
    }
}
