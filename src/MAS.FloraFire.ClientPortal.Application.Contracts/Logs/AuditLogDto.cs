using System;
using Volo.Abp.Application.Dtos;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.Logs;

public class AuditLogDto : CreationAuditedEntityDto<Guid>, IMultiTenant
{
    public string AuditType { get; set; } = string.Empty;
    public string Comment { get; set; } = string.Empty;
    public string IpAddress { get; set; } = string.Empty;
    public string? EntityName { get; set; }
    public Guid? EntityId { get; set; }
    public string? UserName { get; set; }
    public string? StoreName { get; set; }
    public Guid? TenantId { get; set; }
}
