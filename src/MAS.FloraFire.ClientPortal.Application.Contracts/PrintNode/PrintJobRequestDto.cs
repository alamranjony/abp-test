using Newtonsoft.Json;

namespace MAS.FloraFire.ClientPortal.PrintNode;

public class PrintJobRequestDto
{
    [JsonProperty("printerId")]
    public long PrinterId { get; set; }

    [JsonProperty("title")]
    public string? Title { get; set; }

    [JsonProperty("contentType")]
    public string ContentType => PrintNodeDefaults.PdfBase64ContentType;

    [JsonProperty("content")]
    public string Content { get; set; } = string.Empty;

    [JsonProperty("source")]
    public string? Source { get; set; }

    [JsonProperty("expireAfter")]
    public int ExpireAfter => PrintNodeDefaults.PrintJobExpirationInSecond;

    [JsonProperty("options")]
    public PrintOptions? PrintOptions { get; set; }
}
