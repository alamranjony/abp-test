namespace MAS.FloraFire.ClientPortal.Defaults;

public static class ErrorLogsDefaults
{
    public const int DaysToKeepErrorLogs = 7;
    public const int ErrorLogsMailSendPeriod = DaysToKeepErrorLogs;
    public const int ErrorLogBatchSize = 3000;
    public const int ErrorLogMinBatchSize = 500;
}
