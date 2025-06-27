using System;
using Volo.Abp.Application.Dtos;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.CreditCardSettings;

public class CreditCardSettingDto : FullAuditedEntityDto<Guid>, IMultiTenant
{
    public Guid? TenantId { get; set; }
    public string? PublicKey { get; set; }
    public string? SecretKey { get; set; }
    public string? DeveloperId { get; set; }
    public string? VersionNumber { get; set; }
    public string? ServiceUrl { get; set; }
}
