using System.Xml.Serialization;

namespace MAS.FloraFire.ClientPortal.WireServices.BloomNet.ResponseDto;

public class AddressResponse
{
    [XmlElement("attention")]
    public string? Attention { get; set; }

    [XmlElement("addressLine1")]
    public string? AddressLine1 { get; set; }

    [XmlElement("addressLine2")]
    public string? AddressLine2 { get; set; }

    [XmlElement("city")]
    public string? City { get; set; }

    [XmlElement("state")]
    public string? State { get; set; }

    [XmlElement("zip")]
    public required string Zip { get; set; }

    [XmlElement("zipPlus4")]
    public string? ZipPlus4 { get; set; }

    [XmlElement("countryCode")]
    public string? CountryCode { get; set; }

    [XmlElement("timeZone")]
    public string? TimeZone { get; set; }
}
