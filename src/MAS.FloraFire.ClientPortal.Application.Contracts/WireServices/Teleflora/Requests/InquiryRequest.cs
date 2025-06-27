using System.Collections.Generic;
using System.Xml.Serialization;

namespace MAS.FloraFire.ClientPortal.WireServices.Teleflora.Requests;

[XmlRoot("Inquiry")]
public class InquiryRequest
{
    public InquiryRequest()
    {
        XmlNamespaces = new XmlSerializerNamespaces();
        XmlNamespaces.Add("Dove", "http://www.teleflora.com/Dove");
    }

    [XmlNamespaceDeclarations]
    public XmlSerializerNamespaces XmlNamespaces { get; }

    [XmlAttribute]
    public string Type { get; set; } = string.Empty;

    [XmlAttribute]
    public required string OrigTID { get; set; }

    [XmlAttribute]
    public required string Operator { get; set; }

    [XmlElement]
    public Recipient? Recipient { get; set; }

    [XmlArray("MessageLines")]
    [XmlArrayItem("MessageText")]
    public List<MessageText> MessageTexts { get; set; } = [];

    [XmlElement]
    public required string DeliveryDate { get; set; }

    [XmlElement]
    public required string OrderDate { get; set; }
}
