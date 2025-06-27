using System.Xml.Serialization;

namespace MAS.FloraFire.ClientPortal.WireServices.Teleflora.Requests;

[XmlRoot("StartSendingOrders")]
public class StartSendingOrderRequest
{
    public StartSendingOrderRequest()
    {
        XmlNamespaces = new XmlSerializerNamespaces();
        XmlNamespaces.Add("Dove", "http://www.teleflora.com/Dove");
    }

    [XmlNamespaceDeclarations]
    public XmlSerializerNamespaces XmlNamespaces { get; }

    [XmlAttribute]
    public required string ApplyDate { get; set; }

    [XmlAttribute]
    public required string Operator { get; set; }

    [XmlAttribute]
    public required string AppliesTo { get; set; }
}
