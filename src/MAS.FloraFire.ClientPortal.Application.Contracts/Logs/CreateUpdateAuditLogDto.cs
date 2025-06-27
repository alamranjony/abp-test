using System;
using Volo.Abp.Application.Dtos;

namespace MAS.FloraFire.ClientPortal.Logs;

public class CreateUpdateAuditLogDto : CreationAuditedEntityDto<Guid>
{
    public required Guid AuditTypeId { get; set; }
    public required string Comment { get; set; }
    public required string IpAddress { get; set; }
    public string? EntityName { get; set; }
    public Guid? EntityId { get; set; }
    public Guid? StoreId { get; set; }
}
