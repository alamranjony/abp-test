using System;
using Newtonsoft.Json;
using Volo.Abp.Application.Dtos;

namespace MAS.FloraFire.ClientPortal.PrintNode;

public class PrinterDto : EntityDto<Guid>
{
    [JsonProperty("id")]
    public long PrintNodeId { get; set; }

    [JsonProperty("computer")]
    public ComputerDto Computer { get; set; } = new();

    [JsonProperty("name")]
    public string Name { get; set; } = string.Empty;

    [JsonProperty("description")]
    public string Description { get; set; } = string.Empty;

    [JsonProperty("capabilities")]
    public CapabilitiesDto? Capabilities { get; set; }

    [JsonProperty("default")]
    public bool? Default { get; set; }

    [JsonProperty("createTimeStamp")]
    public DateTime CreateTimeStamp { get; set; }

    [JsonProperty("state")]
    public string State { get; set; } = string.Empty;
}
