using System;
using Volo.Abp.Application.Dtos;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.Recipients;

public class RecipientPersonalizationDto : CreationAuditedEntityDto<Guid>
{
    public required string RecipientName { get; set; }
    public Guid? ShortCodeId { get; set; }
    public string? CardMessage { get; set; }
    public Guid? DeliveryDetailsId { get; set; }
    public Guid SubOrderId { get; set; }
}
