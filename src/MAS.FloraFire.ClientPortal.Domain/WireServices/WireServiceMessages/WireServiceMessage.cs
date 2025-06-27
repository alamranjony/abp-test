using System;
using System.Collections.Generic;
using MAS.FloraFire.ClientPortal.Common;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.WireServices.WireServiceMessages;

public class WireServiceMessage : CreationAuditedAggregateRoot<Guid>, IMultiTenant
{
    public WireService WireService { get; set; }
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
    public DateType DateType { get; set; }
    public decimal MinAmount { get; set; }
    public decimal MaxAmount { get; set; }
    public string Message { get; set; } = string.Empty;
    public Guid StoreId { get; set; }
    public int MessageType { get; set; }
    public List<string> ShopCodes { get; set; } = [];
    public Guid? TenantId { get; set; }
}
