using System.Xml.Serialization;

namespace MAS.FloraFire.ClientPortal.WireServices.BloomNet.RequestDto;

public class SearchShopRequest
{
    [XmlElement("security")]
    public Security Security { get; set; }

    [XmlElement("memberDirectorySearchOptions")]
    public MemberDirectorySearchOptions SearchOptions { get; set; }

    protected SearchShopRequest() { }

    public SearchShopRequest(Security security, MemberDirectorySearchOptions searchOptions)
    {
        Security = security;
        SearchOptions = searchOptions;
    }
}
