using System;
using System.Collections.Generic;
using MAS.FloraFire.ClientPortal.Stores;
using Volo.Abp.Application.Dtos;

namespace MAS.FloraFire.ClientPortal.DeliveryManagement;

public class DeliveryControlDto
{
    public Guid DeliverModeId { get; set; }
    public required string ModeName { get; set; }
    public int AvailableDriver { get; set; }
    public int OutDriver { get; set; }
    public int InDriver { get; set; }
    public List<DeliveryControlSlotDetailsDto> DeliveryControlSlotDetailsDto { get; set; } = [];
    public ListResultDto<StoreLookupDto> TentantStores { get; set; } =
        new ListResultDto<StoreLookupDto>();
    public DateTime DeliveryDate { get; set; }
}
