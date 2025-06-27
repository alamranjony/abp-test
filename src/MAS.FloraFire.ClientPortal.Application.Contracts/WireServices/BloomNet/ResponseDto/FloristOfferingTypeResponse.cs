using System.Xml.Serialization;

namespace MAS.FloraFire.ClientPortal.WireServices.BloomNet.ResponseDto;

public class FloristOfferingTypeResponse
{
    [XmlElement("offeringType")]
    public int OfferingType { get; set; }
}
