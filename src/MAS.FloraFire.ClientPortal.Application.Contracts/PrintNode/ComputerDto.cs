using System;
using Newtonsoft.Json;
using Volo.Abp.Application.Dtos;

namespace MAS.FloraFire.ClientPortal.PrintNode;

public class ComputerDto : EntityDto<Guid>
{
    [JsonProperty("id")]
    public long PrintNodeId { get; set; }

    [JsonProperty("name")]
    public string Name { get; set; } = string.Empty;

    [JsonProperty("inet")]
    public string? Inet { get; set; }

    [JsonProperty("inet6")]
    public string? Inet6 { get; set; }

    [JsonProperty("hostname")]
    public string? HostName { get; set; }

    [JsonProperty("jre")]
    public string? Jre { get; set; }

    [JsonProperty("createTimestamp")]
    public DateTime CreateTimestamp { get; set; }

    [JsonProperty("state")]
    public string State { get; set; } = string.Empty;

    [JsonProperty("version")]
    public string Version { get; set; } = string.Empty;
}
