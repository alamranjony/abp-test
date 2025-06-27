using System;
using System.Collections.Generic;
using MAS.FloraFire.ClientPortal.Common;
using MAS.FloraFire.ClientPortal.WireServices.Common;

namespace MAS.FloraFire.ClientPortal.WireServices;

public class CreateUpdateWireServiceOrderAdditionalDataDto
{
    public WireService WireService { get; set; }
    public Guid OrderId { get; set; }
    public Guid? SubOrderId { get; set; }
    public List<Guid> SubOrderIds { get; set; } = [];
    public Guid? ReceiverShopId { get; set; }
    public DateTime? SendTime { get; set; }
    public DateTime? ResponseTime { get; set; }
    public DateTime? RejectTime { get; set; }
    public WireServiceOrderStatus WireServiceOrderStatus { get; set; }
    public string? RejectMessage { get; set; }
}
