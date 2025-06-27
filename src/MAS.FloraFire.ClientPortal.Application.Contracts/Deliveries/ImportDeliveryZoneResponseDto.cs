using System.Collections.Generic;

namespace MAS.FloraFire.ClientPortal.Deliveries;

public class ImportDeliveryZoneResponseDto
{
    public string ErrorMessage { get; set; } = string.Empty;
    public int ProcessedCount { get; set; }
    public int FailedCount => FailedDeliveryZones.Count;
    public List<ImportDeliveryZoneDto> FailedDeliveryZones { get; set; } = [];
}
