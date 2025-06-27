using System;
using Volo.Abp.Application.Dtos;

namespace MAS.FloraFire.ClientPortal.Logs;

public class AuditTypeDto : EntityDto<Guid>
{
    public string SystemKeyWord { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}
