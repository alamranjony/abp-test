using System;
using System.ComponentModel.DataAnnotations;
using Volo.Abp.Application.Dtos;

namespace MAS.FloraFire.ClientPortal.CreditCardSettings;

public class CreateUpdateCreditCardSettingDto : CreationAuditedEntityDto<Guid>
{
    public Guid? TenantId { get; set; }

    [Required]
    [MaxLength(255)]
    public string PublicKey { get; set; } = string.Empty;

    [Required]
    [MaxLength(255)]
    public string SecretKey { get; set; } = string.Empty;

    [Required]
    [StringLength(6)]
    public string DeveloperId { get; set; } = string.Empty;

    [MaxLength(4)]
    public string? VersionNumber { get; set; }

    [Required]
    [DataType(DataType.Url)]
    [MaxLength(255)]
    public string ServiceUrl { get; set; } = string.Empty;
}
