using System;
using System.ComponentModel.DataAnnotations;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.Settings.StoreSpecificSettings;

public class CreditCardSetup : FullAuditedAggregateRoot<Guid>, IMultiTenant
{
    [MaxLength(255)]
    public required string PublicKey { get; set; }

    [MaxLength(255)]
    public required string SecretKey { get; set; }

    [MaxLength(6)]
    public required string DeveloperId { get; set; }

    [MaxLength(4)]
    public string? VersionNumber { get; set; }

    [MaxLength(255)]
    public required string ServiceUrl { get; set; }
    public required Guid StoreId { get; set; }
    public Guid? TenantId { get; set; }
}
