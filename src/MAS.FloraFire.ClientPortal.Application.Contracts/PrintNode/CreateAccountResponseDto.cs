using System.Collections.Generic;
using Newtonsoft.Json;

namespace MAS.FloraFire.ClientPortal.PrintNode;

public class CreateAccountResponseDto
{
    [JsonProperty]
    public AccountDto Account { get; set; } = null!;

    [JsonProperty]
    public Dictionary<string, string> ApiKeys { get; set; } = [];

    [JsonProperty]
    public Dictionary<string, string> Tags { get; set; } = [];

    [JsonProperty]
    public string? Credits { get; set; }
}
