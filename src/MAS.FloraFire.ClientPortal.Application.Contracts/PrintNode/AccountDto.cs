using Newtonsoft.Json;

namespace MAS.FloraFire.ClientPortal.PrintNode;

public class AccountDto
{
    [JsonProperty("firstname")]
    public string FirstName { get; } = "-";

    [JsonProperty("lastname")]
    public string LastName { get; } = "-";

    [JsonProperty("email")]
    public required string Email { get; set; }

    [JsonProperty("password")]
    public required string Password { get; set; }

    [JsonProperty("creatorRef")]
    public string? CreatorRef { get; set; }
}
