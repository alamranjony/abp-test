using Newtonsoft.Json;

namespace MAS.FloraFire.ClientPortal.WireServices.MasDirect;

public class ResponseMessage
{
    [JsonProperty]
    public int MessageNumber { get; set; }

    [JsonProperty]
    public int ControlNumber { get; set; }

    [JsonProperty]
    public string? Message { get; set; }
}
