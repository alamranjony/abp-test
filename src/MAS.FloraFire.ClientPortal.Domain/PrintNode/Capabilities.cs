using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace MAS.FloraFire.ClientPortal.PrintNode;

public class Capabilities
{
    [JsonPropertyName("bins")]
    public IList<string> Bins { get; set; } = [];

    [JsonPropertyName("collate")]
    public bool Collate { get; set; }

    [JsonPropertyName("copies")]
    public int Copies { get; set; }

    [JsonPropertyName("color")]
    public bool Color { get; set; }

    [JsonPropertyName("dpis")]
    public IList<string> Dpis { get; set; } = [];

    [JsonPropertyName("extent")]
    public IList<IList<int>> Extent { get; set; } = [];

    [JsonPropertyName("medias")]
    public IList<string> Medias { get; set; } = [];

    [JsonPropertyName("nup")]
    public IList<int> Nup { get; set; } = [];

    [JsonPropertyName("papers")]
    public Dictionary<string, int?[]> Papers { get; set; } = [];

    [JsonPropertyName("printRate")]
    public Dictionary<string, string> PrintRate { get; set; } = [];

    [JsonPropertyName("supports_custom_paper_size")]
    public bool SupportsCustomPaperSize { get; set; }
}
