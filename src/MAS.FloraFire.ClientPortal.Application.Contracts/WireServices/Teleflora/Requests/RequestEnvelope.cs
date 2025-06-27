using System.Xml.Serialization;

namespace MAS.FloraFire.ClientPortal.WireServices.Teleflora.Requests;

[XmlRoot("Envelope", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
public class RequestEnvelope
{
    public RequestEnvelope()
    {
        XmlSerializerNamespaces = new XmlSerializerNamespaces();
        XmlSerializerNamespaces.Add("xsi", "http://www.w3.org/2001/XMLSchema-instance");
        XmlSerializerNamespaces.Add("xsd", "http://www.w3.org/2001/XMLSchema");
        XmlSerializerNamespaces.Add("wsa", "http://schemas.xmlsoap.org/ws/2004/03/addressing");
        XmlSerializerNamespaces.Add(
            "wsse",
            "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd"
        );
        XmlSerializerNamespaces.Add(
            "wsu",
            "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd"
        );
        XmlSerializerNamespaces.Add("soap", "http://schemas.xmlsoap.org/soap/envelope/");
    }

    [XmlNamespaceDeclarations]
    public XmlSerializerNamespaces XmlSerializerNamespaces;

    [XmlElement(ElementName = "Header", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public required RequestHeader RequestHeader { get; set; }

    [XmlElement(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public required RequestBody RequestBody { get; set; }
}
