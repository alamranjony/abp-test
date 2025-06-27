namespace MAS.FloraFire.ClientPortal.Orders;

public static class DesignerOrderDefaults
{
    public const string OrderNoValidatePattern = @"^(#|\*)?\d+$";
    public const string OrderNoExtractPattern = @"^(#|\*)?(?<number>\d+)$";
    public const char PooledOrderPrefix = '*';
}
