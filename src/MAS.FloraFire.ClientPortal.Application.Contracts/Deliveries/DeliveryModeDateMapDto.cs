using System;
using Volo.Abp.Application.Dtos;

namespace MAS.FloraFire.ClientPortal.Deliveries;

public class DeliveryModeDateMapDto : AuditedEntityDto<Guid>
{
    public Guid Id { get; set; }
    public Guid? DeliveryModeId { get; set; }
    public string Name { get; set; }
    public DateTime DeliveryDate { get; set; }
}
