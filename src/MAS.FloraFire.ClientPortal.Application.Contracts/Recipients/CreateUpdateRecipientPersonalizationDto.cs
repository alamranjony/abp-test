using System;

namespace MAS.FloraFire.ClientPortal.Recipients;

public class CreateUpdateRecipientPersonalizationDto
{
    public Guid? Id { get; set; }
    public required string RecipientName { get; set; }
    public Guid? ShortCodeId { get; set; }
    public string? CardMessage { get; set; }
    public Guid? DeliveryDetailsId { get; set; }
    public Guid SubOrderId { get; set; }
}

