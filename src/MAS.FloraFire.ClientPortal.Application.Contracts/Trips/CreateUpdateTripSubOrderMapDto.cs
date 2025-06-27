using System;

namespace MAS.FloraFire.ClientPortal.Trips;

public class CreateUpdateTripSubOrderMapDto
{
    public Guid SubOrderId { get; set; }
    public DateTime DeliveryDate { get; set; }
    public Guid? StoreId { get; set; }
    public string? SlotName { get; set; }
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? ZoneName { get; set; }
    public string? Type { get; set; }
    public string? DateRange { get; set; }
    public string? Latitude { get; set; }
    public string? Longitude { get; set; }
    public int DisplayOrder { get; set; }
    public string? DisplayCharacter { get; set; }
}
