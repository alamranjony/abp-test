using System;

namespace MAS.FloraFire.ClientPortal.DeliveryManagement;

public class AdditionalSubOrderMapDataDto
{
    public string? StoreName { get; set; }
    public Guid? StoreId { get; set; }
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? Latitude { get; set; }
    public string? Longitude { get; set; }
    public string? ZoneName { get; set; }
    public string? Type { get; set; }
    public string? DateRange { get; set; }
}
