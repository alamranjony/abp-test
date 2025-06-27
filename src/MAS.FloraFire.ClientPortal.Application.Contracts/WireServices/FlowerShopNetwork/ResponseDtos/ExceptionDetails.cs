using Newtonsoft.Json;
using System.Collections.Generic;

namespace MAS.FloraFire.ClientPortal.WireServices.FlowerShopNetwork.ResponseDtos;

public class ExceptionDetails
{
    [JsonProperty("message")]
    public string? Message { get; set; }

    [JsonProperty("errors")]
    public List<string>? Errors { get; set; }
}
