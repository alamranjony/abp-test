using System.Collections.Generic;
using Newtonsoft.Json;

namespace MAS.FloraFire.ClientPortal.PrintNode;

public class CreateAccountDto
{
    [JsonProperty]
    public required AccountDto Account { get; set; }

    [JsonProperty]
    public required List<string> ApiKeys { get; set; }
}
