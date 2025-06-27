using System.Xml.Serialization;

namespace MAS.FloraFire.ClientPortal.WireServices.BloomNet.RequestDto;

[XmlRoot("foreignSystemInterfaceOutboundRequest")]
public class ForeignSystemInterfaceOutboundRequest
{
    [XmlElement("security", IsNullable = false)]
    public Security Security { get; set; }

    [XmlElement("systemType", IsNullable = false)]
    public string SystemType { get; set; } = BloomNetDefaults.SystemType;

    [XmlElement("fulfillerShopCode", IsNullable = false)]
    public string FulfillerShopCode { get; set; }

    // The parameterless constructor is for XML serialization
    protected ForeignSystemInterfaceOutboundRequest() { }

    public ForeignSystemInterfaceOutboundRequest(Security security, string fulfillerShopCode)
    {
        Security = security;
        FulfillerShopCode = fulfillerShopCode;
    }
}
