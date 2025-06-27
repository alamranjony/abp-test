using System;
using Volo.Abp.Application.Dtos;

namespace MAS.FloraFire.ClientPortal.DeliveryManagement;

public class DeliverySlotSubOrderMapDto : AuditedEntityDto<Guid>
{
    public Guid SubOrderId { get; set; }
    public int SubOrderNumber { get; set; }
    public Guid SlotId { get; set; }
    public required string SlotName { get; set; }
    public Guid? TripId { get; set; }
    public DateTime? DeliveryDate { get; set; }
    public string? StoreName { get; set; }
    public Guid? StoreId { get; set; }
    public string? Address { get; set; }
    public string? City { get; set; }
    public string? Latitude { get; set; }
    public string? Longitude { get; set; }
    public string? ZoneName { get; set; }
    public string? Type { get; set; }
    public string? DateRange { get; set; }
    public int DisplayOrder { get; set; }
    public string? DisplayCharacter { get; set; }
}
