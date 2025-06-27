using System;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.OrderNotes;

public class OrderNote : FullAuditedAggregateRoot<Guid>, IMultiTenant
{
    public required string Note { get; set; }
    public OrderNoteType OrderNoteType { get; set; }
    public int OrderNumber { get; set; }
    public Guid? TenantId { get; set; }
}
