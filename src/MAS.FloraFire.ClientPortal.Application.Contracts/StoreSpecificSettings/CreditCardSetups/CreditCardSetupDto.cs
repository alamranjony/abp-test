using System;
using Volo.Abp.Application.Dtos;

namespace MAS.FloraFire.ClientPortal.StoreSpecificSettings.CreditCardSetups;

public class CreditCardSetupDto : EntityDto<Guid>
{
    public required string PublicKey { get; set; }
    public required string SecretKey { get; set; }
    public required string DeveloperId { get; set; }
    public string? VersionNumber { get; set; }
    public required string ServiceUrl { get; set; }
}
