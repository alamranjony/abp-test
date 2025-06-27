using System;
using Volo.Abp.Application.Dtos;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.OrderNotes;

public class OrderNoteDto : CreationAuditedEntityDto<Guid>, IMultiTenant
{
    public required string Note { get; set; }
    public OrderNoteType OrderNoteType { get; set; }
    public int OrderNumber { get; set; }
    public Guid? TenantId { get; set; }
    public string UserName { get; set; } = string.Empty;
}
