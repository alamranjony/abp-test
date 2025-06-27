using System.Xml.Serialization;

namespace MAS.FloraFire.ClientPortal.WireServices.BloomNet.ResponseDto;

[XmlRoot("memberDirectoryInterface")]
public class MemberDirectoryInterfaceResponse
{
    [XmlElement("searchShopResponse")]
    public required SearchShopResponse SearchShopResponse { get; set; }
}
