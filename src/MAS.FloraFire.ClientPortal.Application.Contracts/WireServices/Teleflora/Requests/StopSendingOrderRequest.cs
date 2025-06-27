using System.Xml.Serialization;

namespace MAS.FloraFire.ClientPortal.WireServices.Teleflora.Requests;

[XmlRoot("StopSendingOrders")]
public class StopSendingOrderRequest
{
    public StopSendingOrderRequest()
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
