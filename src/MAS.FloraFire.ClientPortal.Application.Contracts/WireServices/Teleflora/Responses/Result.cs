using System.Xml.Serialization;

namespace MAS.FloraFire.ClientPortal.WireServices.Teleflora.Responses;

public class Result
{
    [XmlElement]
    public string? Code { get; set; }

    [XmlElement]
    public bool Status { get; set; }

    [XmlElement]
    public string? Message { get; set; }
}
