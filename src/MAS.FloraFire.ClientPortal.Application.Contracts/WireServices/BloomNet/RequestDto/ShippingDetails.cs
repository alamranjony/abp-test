using System.Xml.Serialization;

namespace MAS.FloraFire.ClientPortal.WireServices.BloomNet.RequestDto;

public class ShippingDetails
{
    [XmlElement("trackingNumber")]
    public string? TrackingNumber { get; set; }

    [XmlElement("shipperCode")]
    public string? ShipperCode { get; set; }

    [XmlElement("shippingMethod")]
    public string? ShippingMethod { get; set; }

    [XmlElement("shippingDate")]
    public string? ShippingDate { get; set; }
}
