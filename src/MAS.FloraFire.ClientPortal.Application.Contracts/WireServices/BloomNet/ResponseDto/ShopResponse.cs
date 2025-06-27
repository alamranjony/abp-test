using System.Collections.Generic;
using System.Xml.Serialization;

namespace MAS.FloraFire.ClientPortal.WireServices.BloomNet.ResponseDto;

public class ShopResponse
{
    [XmlElement("shopCode")]
    public required string ShopCode { get; set; }

    [XmlElement("name")]
    public required string Name { get; set; }

    [XmlElement("address")]
    public required AddressResponse Address { get; set; }

    [XmlElement("sundayIndicator")]
    public required HolidayStatus SundayIndicator { get; set; }

    [XmlElement("phoneNumber")]
    public required string PhoneNumber { get; set; }

    [XmlElement("phoneExt")]
    public string? PhoneExt { get; set; }

    [XmlElement("faxNumber")]
    public string? FaxNumber { get; set; }

    [XmlElement("email")]
    public required string Email { get; set; }

    [XmlArray("servicedZips")]
    [XmlArrayItem("zip")]
    public List<string> ServicedZips { get; set; } = [];

    [XmlArray("nonDeliveryDates")]
    [XmlArrayItem("date")]
    public List<NonDeliveryDateResponse> NonDeliveryDates { get; set; } = [];

    [XmlElement("shopStatus")]
    public required ShopStatus ShopStatus { get; set; }

    [XmlElement("communicationCode")]
    public int CommunicationCode { get; set; }

    [XmlElement("operationalHours")]
    public required OperationalHourResponse OperationalHours { get; set; }

    [XmlArray("floristOfferingTypes")]
    [XmlArrayItem("offeringType")]
    public List<int> FloristOfferingTypes { get; set; } = [];
}
