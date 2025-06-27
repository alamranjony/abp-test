using System.Xml.Serialization;

namespace MAS.FloraFire.ClientPortal.WireServices.FTD.ShopSync;

public class DayOfOperation
{
    [XmlAttribute("code")]
    public required string Code { get; set; }

    [XmlAttribute("openTime")]
    public required string OpenTime { get; set; }

    [XmlAttribute("closeTime")]
    public required string CloseTime { get; set; }
}
