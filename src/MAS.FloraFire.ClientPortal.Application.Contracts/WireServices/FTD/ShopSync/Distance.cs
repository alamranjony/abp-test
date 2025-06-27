using System.Xml.Serialization;

namespace MAS.FloraFire.ClientPortal.WireServices.FTD.ShopSync;

public class Distance
{
    [XmlAttribute("type")]
    public required string Type { get; set; }

    [XmlText]
    public decimal Value { get; set; }
}
