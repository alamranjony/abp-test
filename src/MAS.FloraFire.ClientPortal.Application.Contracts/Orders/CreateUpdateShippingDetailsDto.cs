using MAS.FloraFire.ClientPortal.Recipients;
using System;
using System.Collections.Generic;

namespace MAS.FloraFire.ClientPortal.Orders;

public class CreateUpdateShippingDetailsDto
{
    public DeliveryCategory DeliveryCategory { get; set; }
    public Guid? RecipientId { get; set; }
    public Guid? DeliveryDetailsId { get; set; }
    public CreateUpdateRecipientDto? CreateUpdateRecipientDto { get; set; }
    public CreateUpdateRecipientDeliveryDetailDto? CreateUpdateRecipientDeliveryDetailDto { get; set; }
    public List<CreateUpdateRecipientPersonalizationDto> CreateUpdateRecipientPersonalizationDtos { get; set; } = [];
}
