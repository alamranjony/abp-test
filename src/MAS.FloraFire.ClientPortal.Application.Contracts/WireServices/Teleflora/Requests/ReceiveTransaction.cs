using System.Xml.Serialization;

namespace MAS.FloraFire.ClientPortal.WireServices.Teleflora.Requests;

public class ReceiveTransaction
{
    [XmlElement]
    public required IncomingEnvelope IncomingEnvelope { get; set; }
}
