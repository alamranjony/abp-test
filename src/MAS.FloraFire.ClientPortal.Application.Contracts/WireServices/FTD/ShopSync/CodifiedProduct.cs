using System.Xml.Serialization;

namespace MAS.FloraFire.ClientPortal.WireServices.FTD.ShopSync;

public class CodifiedProduct
{
    [XmlAttribute("code")]
    public required string Code { get; set; }

    [XmlAttribute("code2")]
    public required string Code2 { get; set; }

    [XmlAttribute("code3")]
    public required string Code3 { get; set; }

    [XmlElement("Description")]
    public required string Description { get; set; }

    [XmlElement("Category")]
    public ProductCategory Category { get; set; }

    [XmlElement("minimumOrderAmount")]
    public required MinimumOrderAmount MinimumOrderAmount { get; set; }
}
