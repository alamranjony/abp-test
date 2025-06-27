using System.Xml.Serialization;

namespace MAS.FloraFire.ClientPortal.WireServices.BloomNet.ResponseDto;

public class ZipResponse
{
    [XmlElement("zip")]
    public required string Zip { get; set; }
}
