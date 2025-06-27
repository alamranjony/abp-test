using System.Collections.Generic;
using Newtonsoft.Json;

namespace MAS.FloraFire.ClientPortal.WireServices.FlowerShopNetwork.ResponseDtos;

public class SearchFloristsResponseDto
{
    [JsonProperty("searchResult")]
    public List<FSFloristSearchResult> SearchResult { get; set; } = [];

    [JsonProperty("exception")]
    public InvalidTokenResponse? Exception { get; set; }
}
