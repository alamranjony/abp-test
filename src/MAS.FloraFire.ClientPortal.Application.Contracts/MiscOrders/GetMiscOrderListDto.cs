using System;
using System.Collections.Generic;
using MAS.FloraFire.ClientPortal.Shared;

namespace MAS.FloraFire.ClientPortal.MiscOrders;

public class GetMiscOrderListDto : FilterPagedAndSortedResultRequestDto
{
    public MiscOrderType? MiscOrderType { get; set; }
    public Guid? ReasonId { get; set; }
    public List<Guid> Stores { get; set; } = [];
    public List<string> Employees { get; set; } = [];
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
}
