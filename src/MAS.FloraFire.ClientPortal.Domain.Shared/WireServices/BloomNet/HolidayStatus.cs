using System.Xml.Serialization;

namespace MAS.FloraFire.ClientPortal.WireServices.BloomNet;

public enum HolidayStatus
{
    [XmlEnum("Y")]
    Yes = 1,

    [XmlEnum("N")]
    No,
}
