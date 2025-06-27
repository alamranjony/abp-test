using System.Collections.Generic;
using System.Xml.Serialization;

namespace MAS.FloraFire.ClientPortal.WireServices.Teleflora.Requests;

[XmlRoot("Message")]
public class GeneralMessageRequest
{
    public GeneralMessageRequest()
    {
        XmlNamespaces = new XmlSerializerNamespaces();
        XmlNamespaces.Add("Dove", "http://www.teleflora.com/Dove");
    }

    [XmlNamespaceDeclarations]
    public XmlSerializerNamespaces XmlNamespaces { get; }

    [XmlElement("SendingFlorist")]
    public required Florist Florist { get; set; }

    [XmlArray("MessageLines")]
    [XmlArrayItem("MessageText")]
    public List<MessageText> MessageTexts { get; set; } = [];
}
