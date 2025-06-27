using System.Xml.Serialization;

namespace MAS.FloraFire.ClientPortal.WireServices.Teleflora.Responses;

public class ActivityId
{
    [XmlAttribute]
    public string? CorrelationId { get; set; }

    [XmlText]
    public string? Value { get; set; }
}
