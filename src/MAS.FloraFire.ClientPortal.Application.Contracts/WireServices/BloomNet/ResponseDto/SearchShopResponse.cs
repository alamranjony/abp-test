using System.Collections.Generic;
using System.Xml.Serialization;

namespace MAS.FloraFire.ClientPortal.WireServices.BloomNet.ResponseDto;

public class SearchShopResponse
{
    [XmlArray("errors")]
    [XmlArrayItem("error")]
    public List<ErrorResponse> Errors { get; set; } = [];

    [XmlArray("shops")]
    [XmlArrayItem("shop")]
    public List<ShopResponse> Shops { get; set; } = [];
}
