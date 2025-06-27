using System.ComponentModel.DataAnnotations;

namespace MAS.FloraFire.ClientPortal.StoreSpecificSettings.CreditCardSetups;

public class CreateUpdateCreditCardSetupDto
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
    [DataType(DataType.Url)]
    public required string ServiceUrl { get; set; }
}
