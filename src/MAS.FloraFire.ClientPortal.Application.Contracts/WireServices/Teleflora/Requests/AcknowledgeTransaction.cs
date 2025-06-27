using System.Xml.Serialization;

namespace MAS.FloraFire.ClientPortal.WireServices.Teleflora.Requests;

public class AcknowledgeTransaction
{
    [XmlElement]
    public required IncomingEnvelope IncomingEnvelope { get; set; }
}
