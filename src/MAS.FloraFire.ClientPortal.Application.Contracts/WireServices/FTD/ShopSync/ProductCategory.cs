using System.Xml.Serialization;

namespace MAS.FloraFire.ClientPortal.WireServices.FTD.ShopSync;

public enum ProductCategory
{
    [XmlEnum("HOLIDAY")]
    HOLIDAY = 1,

    [XmlEnum("EVERYDAY")]
    EVERYDAY,

    [XmlEnum("GENERIC")]
    GENERIC,
}
