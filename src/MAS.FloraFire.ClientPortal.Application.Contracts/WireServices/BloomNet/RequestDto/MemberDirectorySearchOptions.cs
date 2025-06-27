using System.Xml.Serialization;

namespace MAS.FloraFire.ClientPortal.WireServices.BloomNet.RequestDto;

public class MemberDirectorySearchOptions
{
    [XmlElement("searchAll")]
    public string? SearchAll { get; set; }

    [XmlElement("searchByAvailabilityDate")]
    public SearchByOptions? SearchByAvailabilityDate { get; set; }

    protected MemberDirectorySearchOptions() { }

    public MemberDirectorySearchOptions(
        string? searchAll,
        SearchByOptions? searchByAvailabilityDate
    )
    {
        SearchAll = searchAll;
        SearchByAvailabilityDate = searchByAvailabilityDate;
    }
}
