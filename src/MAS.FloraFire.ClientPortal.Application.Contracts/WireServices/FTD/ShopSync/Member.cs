using System.Collections.Generic;
using System.Xml.Serialization;

namespace MAS.FloraFire.ClientPortal.WireServices.FTD.ShopSync;

public class Member
{
    [XmlAttribute("code")]
    public required string Code { get; set; }

    [XmlElement("ownerName")]
    public required string OwnerName { get; set; }

    [XmlElement("technologyTerminal")]
    public bool TechnologyTerminal { get; set; }

    [XmlElement("languageCodeISO")]
    public required string LanguageCodeISO { get; set; }

    [XmlElement("languageName")]
    public required string LanguageName { get; set; }

    [XmlElement("timeZone")]
    public required TimeZoneData TimeZone { get; set; }

    [XmlElement("timeOffsetUTC")]
    public required string TimeOffsetUTC { get; set; }

    [XmlElement("tzData")]
    public required string TzData { get; set; }

    [XmlElement("businessName")]
    public required string BusinessName { get; set; }

    [XmlArray("phoneNumbers")]
    [XmlArrayItem("Phone")]
    public List<PhoneNumber> PhoneNumbers { get; set; } = [];

    [XmlElement("streetAddress")]
    public required string StreetAddress { get; set; }

    [XmlElement("cityName")]
    public required string CityName { get; set; }

    [XmlElement("State")]
    public required string State { get; set; }

    [XmlElement("stateName")]
    public required string StateName { get; set; }

    [XmlElement("Zip")]
    public required string Zip { get; set; }

    [XmlElement("countryCodeISO")]
    public required string CountryCodeISO { get; set; }

    [XmlElement("countryName")]
    public required string CountryName { get; set; }

    [XmlElement("hoursOfOperation")]
    public required HoursOfOperation HoursOfOperation { get; set; }

    [XmlElement("minimumOrderAmount")]
    public required MinimumOrderAmount MinimumOrderAmount { get; set; }

    [XmlArray("cityListings")]
    [XmlArrayItem("Listing")]
    public List<CityListing> CityListings { get; set; } = [];

    [XmlArray("zipListings")]
    [XmlArrayItem("Zip")]
    public List<ZipListing> ZipListings { get; set; } = [];

    [XmlArray("facilityListings")]
    [XmlArrayItem("Facility")]
    public List<string> FacilityListings { get; set; } = [];

    [XmlArray("Codifications")]
    [XmlArrayItem("codifiedProduct")]
    public List<CodifiedProduct> Codifications { get; set; } = [];
}
