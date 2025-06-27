using System;
using System.Collections.Generic;

namespace MAS.FloraFire.ClientPortal.DeliveryManagement;

public class FilterPagedAndSortedDeliveryControlResultRequestDto
{
    public DateTimeOffset DeliveryDate { get; set; }
    public List<Guid> StoreIds { get; set; } = [];
}
