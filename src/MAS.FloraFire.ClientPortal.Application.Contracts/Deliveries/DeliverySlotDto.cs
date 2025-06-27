using System;
using System.Collections.Generic;
using Volo.Abp.Application.Dtos;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.Deliveries;

public class DeliverySlotDto : AuditedEntityDto<Guid>, IMultiTenant
{
    public required string Name { get; set; }
    public Guid DeliveryModeId { get; set; }
    public List<string> ZoneNames { get; set; } = [];
    public List<DeliverySlotCutOffDto> DeliverySlotCutOffDtos { get; set; } = [];
    public Guid? TenantId { get; set; }
}
