using System.ComponentModel.DataAnnotations;

namespace MAS.FloraFire.ClientPortal.Deliveries;

public class CreateOrUpdateDeliveryCodeDto
{
    [Required]
    [MaxLength(20)]
    public string Code { get; set; } = string.Empty;
    public string? ShortDescription { get; set; }
    public string? LongDescription { get; set; }

    [Required]
    [EnumDataType(typeof(StatusCategory))]
    public StatusCategory StatusCategory { get; set; }

    public bool SendProblemBox { get; set; }
    public bool ForceSignByEntry { get; set; }
    public bool LeftAtAddressEntry { get; set; }

    [MaxLength(200)]
    public string? PhoneSystemCode { get; set; }

    [MaxLength(200)]
    public string? PhoneSystemMsgCode { get; set; }
    public string? DepartmentResponse { get; set; }

    [MaxLength(200)]
    public string? WsmCode1 { get; set; }

    [MaxLength(200)]
    public string? WsmCode2 { get; set; }

    [MaxLength(200)]
    public string? EmailFileName { get; set; }

    [MaxLength(200)]
    public string? EmailSubject { get; set; }
}
