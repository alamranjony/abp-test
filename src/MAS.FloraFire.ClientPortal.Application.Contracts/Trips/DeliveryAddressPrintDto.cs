using System.Collections.Generic;
using MAS.FloraFire.ClientPortal.Recipients;

namespace MAS.FloraFire.ClientPortal.Trips;

public class DeliveryAddressPrintDto
{
    public required string TripPin { get; set; }
    public required string SubOrderNumber { get; set; }
    public OccasionCode OccasionCode { get; set; }
    public required string TimeRequirement { get; set; }
    public string? DeliveryInstruction { get; set; }
    public required string ZoneCode { get; set; }
    public required string RecipientName { get; set; }
    public required string Address1 { get; set; }
    public required string City { get; set; }
    public required string State { get; set; }
    public required string ZipCode { get; set; }
    public required string Phone { get; set; }
    public decimal TotalAmount { get; set; }
    public required string SlotName { get; set; }
    public bool IsCODOrder { get; set; }
    public required LocationType LocationType { get; set; }
    public List<TripProductDetailsDto> TripProductDetails { get; set; } = [];
}
