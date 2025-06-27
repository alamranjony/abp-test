namespace MAS.FloraFire.ClientPortal.Defaults;

public static class SchedulerDefaults
{
    public static string JobGroupDefaultValue => "CLIENT_PORTAL";
    public static int CheckInMisfireThreshold => 20;
    public static int CheckInInterval => 10;
}
