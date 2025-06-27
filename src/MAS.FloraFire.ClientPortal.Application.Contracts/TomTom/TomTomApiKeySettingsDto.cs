using System;
using System.Collections.Generic;
using Volo.Abp.Application.Dtos;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.TomTom;

public class TomTomApiKeySettingsDto : AuditedEntityDto<Guid>, IMultiTenant
{
    public string? ApiKey { get; set; }
    public List<string> AlternativeKeys { get; set; } = [];
    public Guid? TenantId { get; set; }
}
