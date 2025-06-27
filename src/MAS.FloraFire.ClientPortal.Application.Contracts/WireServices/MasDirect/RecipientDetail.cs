using Newtonsoft.Json;

namespace MAS.FloraFire.ClientPortal.WireServices.MasDirect;

public class RecipientDetail
{
    [JsonProperty("RecipientFirstName")]
    public required string RecipientFirstName { get; set; }

    [JsonProperty("RecipientLastName")]
    public required string RecipientLastName { get; set; }

    [JsonProperty("ResidenceType")]
    public ResidenceType ResidenceType { get; set; }

    [JsonProperty("RecipientAttention")]
    public required string RecipientAttention { get; set; }

    [JsonProperty("RecipientEmail")]
    public string? RecipientEmail { get; set; }

    [JsonProperty("RecipientAddress")]
    public required string RecipientAddress { get; set; }

    [JsonProperty("RecipientAddress2")]
    public string? RecipientAddress2 { get; set; }

    [JsonProperty("RecipientCity")]
    public required string RecipientCity { get; set; }

    [JsonProperty("RecipientState")]
    public required string RecipientState { get; set; }

    [JsonProperty("RecipientCountry")]
    public required string RecipientCountry { get; set; }

    [JsonProperty("RecipientZip")]
    public required string RecipientZip { get; set; }

    [JsonProperty("RecipientPhone")]
    public string? RecipientPhone { get; set; }

    [JsonProperty("RecipientLatLong")]
    public string? RecipientLatLong { get; set; }

    [JsonProperty("DeliveryDate")]
    public required string DeliveryDate { get; set; }

    [JsonProperty("DeliveryEndDate")]
    public required string DeliveryEndDate { get; set; }

    [JsonProperty("SpecialInstructions")]
    public string? SpecialInstructions { get; set; }

    [JsonProperty("OccasionType")]
    public OccasionCode OccasionCode { get; set; }

    [JsonProperty("CardMessage")]
    public string? CardMessage { get; set; }
}
