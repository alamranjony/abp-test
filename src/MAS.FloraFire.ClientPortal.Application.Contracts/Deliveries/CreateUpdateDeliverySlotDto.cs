using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MAS.FloraFire.ClientPortal.Deliveries;

public class CreateUpdateDeliverySlotDto
{
    [StringLength(200)]
    public required string Name { get; set; }
    public List<DeliverySlotCutOffDto> CutOffTimes { get; set; } = [];
    public List<Guid> ZoneIds { get; set; } = [];
    public Guid DeliveryModeId { get; set; }
}
