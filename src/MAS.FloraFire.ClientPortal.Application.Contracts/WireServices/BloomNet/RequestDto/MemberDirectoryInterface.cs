using System.Xml.Serialization;

namespace MAS.FloraFire.ClientPortal.WireServices.BloomNet.RequestDto;

[XmlRoot("memberDirectoryInterface")]
public class MemberDirectoryInterface
{
    [XmlElement("searchShopRequest")]
    public SearchShopRequest SearchShopRequest { get; set; }

    // Parameterless constructor required for XML serialization
    protected MemberDirectoryInterface() { }

    public MemberDirectoryInterface(SearchShopRequest searchShopRequest)
    {
        SearchShopRequest = searchShopRequest;
    }
}
