namespace MAS.FloraFire.ClientPortal.Orders;

public enum SubOrderDeliveryStatus
{
    ToBeDelivered = 1,
    Route,
    OutOnDelivery,
    Delivered,
    NotFilled,
    PackageReady,
    Failed,
    ToBePickedUp,
    PackageNotReady,
}
