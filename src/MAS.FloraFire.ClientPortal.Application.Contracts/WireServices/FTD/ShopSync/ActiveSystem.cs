using System.Xml.Serialization;

namespace MAS.FloraFire.ClientPortal.WireServices.FTD.ShopSync;

public class ActiveSystem
{
    [XmlAttribute("system")]
    public required string System { get; set; }

    [XmlText]
    public bool IsActive { get; set; }
}
