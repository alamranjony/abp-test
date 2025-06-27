using System.Xml.Serialization;

namespace MAS.FloraFire.ClientPortal.WireServices.Teleflora.Responses;

[XmlRoot("Envelope", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
public class SoapResponseEnvelope
{
    public SoapResponseEnvelope()
    {
        XmlSerializerNamespaces = new XmlSerializerNamespaces();
        XmlSerializerNamespaces.Add("soap", "http://schemas.xmlsoap.org/soap/envelope/");
        XmlSerializerNamespaces.Add("wsa", "http://schemas.xmlsoap.org/ws/2004/03/addressing");
    }

    [XmlNamespaceDeclarations]
    public XmlSerializerNamespaces XmlSerializerNamespaces;

    [XmlElement(Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public ResponseHeader Header { get; set; } = new();

    [XmlElement(Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public ResponseBody Body { get; set; } = new();
}
