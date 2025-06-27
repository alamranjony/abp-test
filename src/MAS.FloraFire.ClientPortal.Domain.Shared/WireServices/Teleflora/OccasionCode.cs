using System.Xml.Serialization;

namespace MAS.FloraFire.ClientPortal.WireServices.Teleflora;

public enum OccasionCode
{
    [XmlEnum("1")]
    Funeral = 1,

    [XmlEnum("2")]
    Hospital,

    [XmlEnum("3")]
    Birthday,

    [XmlEnum("4")]
    Holiday,

    [XmlEnum("5")]
    Business,

    [XmlEnum("6")]
    NewBaby,

    [XmlEnum("7")]
    Anniversary,

    [XmlEnum("8")]
    Other,
}
