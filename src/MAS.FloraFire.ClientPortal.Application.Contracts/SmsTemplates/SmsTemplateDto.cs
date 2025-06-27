using System;
using Volo.Abp.Application.Dtos;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.SmsTemplates;

public class SmsTemplateDto : AuditedEntityDto<Guid>, IMultiTenant
{
    public Guid? TenantId { get; set; }
    public string SystemName { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string TemplateContent { get; set; } = string.Empty;
}
