using MAS.FloraFire.ClientPortal.Recipients;
using System.Collections.Generic;

namespace MAS.FloraFire.ClientPortal.Orders;

public class ShippingDetailsDto
{
    public RecipientDto? RecipientDto { get; set; }
    public RecipientDeliveryDetailDto? DeliveryDetailsDto { get; set; }
    public List<RecipientPersonalizationDto> RecipientPersonalizationDtos { get; set; }
}
