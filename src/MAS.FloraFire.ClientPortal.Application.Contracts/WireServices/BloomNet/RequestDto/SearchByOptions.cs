using System.Xml.Serialization;

namespace MAS.FloraFire.ClientPortal.WireServices.BloomNet.RequestDto;

public class SearchByOptions
{
    [XmlElement("availabilityDate")]
    public string AvailabilityDate { get; set; }

    [XmlElement("zipCode")]
    public string ZipCode { get; set; }

    [XmlElement("city")]
    public string City { get; set; }

    [XmlElement("state")]
    public string State { get; set; }

    protected SearchByOptions() { }

    public SearchByOptions(
        string availabilityDate,
        string zipCode,
        string city = "",
        string state = ""
    )
    {
        AvailabilityDate = availabilityDate;
        ZipCode = zipCode;
        City = city;
        State = state;
    }
}
