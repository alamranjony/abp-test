using System;

namespace MAS.FloraFire.ClientPortal.DeliveryManagement;

public class DeliveryControlSlotDetailsDto
{
    public Guid? SlotId { get; set; }
    public string? SlotName { get; set; }
    public int HotOrders { get; set; }
    public string? NextCutOff { get; set; }
    public int NotFilled { get; set; }
    public int PackageReady { get; set; }
    public int ToBeDelivered { get; set; }
    public int Routed { get; set; }
    public int OutOnDelivery { get; set; }
    public int AlreadyDelivered { get; set; }
}
