using System;

namespace MAS.FloraFire.ClientPortal.DeliveryManagement;

public class CreateUpdateDeliverySlotSubOrderMapDto
{
    public Guid SubOrderId { get; set; }
    public Guid? SlotId { get; set; }
    public Guid? TripId { get; set; }
    public DateTime? DeliveryDate { get; set; }
    public Guid? TenantId { get; set; }
}
