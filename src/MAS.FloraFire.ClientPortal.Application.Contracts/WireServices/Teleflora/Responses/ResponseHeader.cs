using System.Xml.Serialization;

namespace MAS.FloraFire.ClientPortal.WireServices.Teleflora.Responses;

public class ResponseHeader
{
    [XmlElement(Namespace = "http://schemas.microsoft.com/2004/09/ServiceModel/Diagnostics")]
    public ActivityId ActivityId { get; set; } = new();
}
