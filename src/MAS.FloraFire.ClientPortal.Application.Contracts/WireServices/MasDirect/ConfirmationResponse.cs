using Newtonsoft.Json;

namespace MAS.FloraFire.ClientPortal.WireServices.MasDirect;

public class ConfirmationResponse
{
    [JsonProperty("confirmationresponse")]
    public ConfirmationResponseInner ConfirmationResponseInner { get; set; } = new();
}

public class ConfirmationResponseInner
{
    [JsonProperty("confirmationresponse")]
    public string ConfirmationResponse { get; set; } = string.Empty;
}
