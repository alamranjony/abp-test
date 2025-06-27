using System.Xml.Serialization;

namespace MAS.FloraFire.ClientPortal.WireServices.BloomNet.ResponseDto;

public class ErrorResponse
{
    [XmlElement("errorCode")]
    public ErrorCode ErrorCode { get; set; }

    [XmlElement("detailedErrorCode")]
    public DetailedErrorCode DetailedErrorCode { get; set; }

    [XmlElement("errorMessage")]
    public string ErrorMessage { get; set; } = string.Empty;

    [XmlElement("errorSource", IsNullable = true)]
    public string? ErrorSource { get; set; }
}
