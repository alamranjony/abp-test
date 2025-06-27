using System.Collections.Generic;
using System.Xml.Serialization;

namespace MAS.FloraFire.ClientPortal.WireServices.FTD.ShopSync;

public class ZipListing
{
    [XmlAttribute("code")]
    public required string ZipCode { get; set; }

    [XmlElement("cityName")]
    public required string CityName { get; set; }

    [XmlElement("State")]
    public required string State { get; set; }

    [XmlElement("cutOffTime")]
    public required string CutOffTime { get; set; }

    [XmlArray("activeFor")]
    [XmlArrayItem("system")]
    public List<ActiveSystem> ActiveFor { get; set; } = [];
}
