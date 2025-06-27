using System.Xml.Serialization;

namespace MAS.FloraFire.ClientPortal.WireServices.FTD.ShopSync;

public class TimeZoneData
{
    [XmlAttribute("observesDST")]
    public bool ObservesDST { get; set; }

    [XmlText]
    public string Value { get; set; } = string.Empty;
}
