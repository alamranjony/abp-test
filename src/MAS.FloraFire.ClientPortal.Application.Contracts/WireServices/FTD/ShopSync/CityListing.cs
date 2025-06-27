using System.Xml.Serialization;

namespace MAS.FloraFire.ClientPortal.WireServices.FTD.ShopSync;

public class CityListing
{
    [XmlAttribute("code")]
    public required string Code { get; set; }

    [XmlElement("Type")]
    public required string Type { get; set; }

    [XmlElement("cityCode")]
    public required string CityCode { get; set; }

    [XmlElement("cityName")]
    public required string CityName { get; set; }

    [XmlElement("State")]
    public required string State { get; set; }

    [XmlElement("distanceFrom_R_Listing")]
    public required Distance Distance { get; set; }

    [XmlElement("deliveryCharge")]
    public decimal DeliveryCharge { get; set; }

    [XmlElement("specialListings")]
    public SpecialListings? SpecialListings { get; set; }
}
