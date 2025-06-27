using System.Xml.Serialization;

namespace MAS.FloraFire.ClientPortal.WireServices.FTD.ShopSync;

public class PhoneNumber
{
    [XmlAttribute("type")]
    public required string Type { get; set; }

    [XmlText]
    public required string Number { get; set; }
}
