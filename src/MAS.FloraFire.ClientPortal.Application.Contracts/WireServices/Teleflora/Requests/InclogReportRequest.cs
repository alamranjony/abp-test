using System.Collections.Generic;
using System.Xml.Serialization;

namespace MAS.FloraFire.ClientPortal.WireServices.Teleflora.Requests;

[XmlRoot("Inclog")]
public class InclogReportRequest
{
    public InclogReportRequest()
    {
        XmlNamespaces = new XmlSerializerNamespaces();
        XmlNamespaces.Add("Dove", "http://www.teleflora.com/Dove");
    }

    [XmlNamespaceDeclarations]
    public XmlSerializerNamespaces XmlNamespaces { get; }

    [XmlAttribute("LogID")]
    public required string LogId { get; set; }

    [XmlArray("PhoneOrders")]
    [XmlArrayItem("PhoneOrder")]
    public List<PhoneOrder> PhoneOrders { get; set; } = [];
}
