using System.Xml.Serialization;

namespace MAS.FloraFire.ClientPortal.WireServices.BloomNet;

public enum ShopStatus
{
    [XmlEnum("A")]
    Active = 1,

    [XmlEnum("I")]
    InActive,
}
