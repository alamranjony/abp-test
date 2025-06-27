using System.Xml.Serialization;

namespace MAS.FloraFire.ClientPortal.WireServices.FTD.ShopSync;

public class SpecialListings
{
    [XmlElement("deliveryService")]
    public string? DeliveryService { get; set; }

    [XmlElement("Fax")]
    public string? Fax { get; set; }

    [XmlElement("Hours")]
    public string? Hours { get; set; }

    [XmlElement("professionalQualification")]
    public string? ProfessionalQualification { get; set; }

    [XmlElement("Products")]
    public string? Products { get; set; }

    [XmlElement("tollFree")]
    public string? TollFree { get; set; }
}
