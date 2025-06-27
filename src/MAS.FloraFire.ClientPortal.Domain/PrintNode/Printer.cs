using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Volo.Abp;
using Volo.Abp.Domain.Entities;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.PrintNode;

public class Printer : AggregateRoot<Guid>, IMultiTenant, ISoftDelete
{
    public long PrintNodeId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool? Default { get; set; }
    public DateTime CreateTimeStamp { get; set; }
    public string State { get; set; } = string.Empty;
    public Capabilities? Capabilities { get; set; }
    public Guid ComputerId { get; set; }
    public Guid? TenantId { get; set; }
    public bool IsDeleted { get; set; }

    [JsonIgnore]
    public Computer? Computer { get; set; }
    public string? CapabilitiesJson
    {
        get => Capabilities == null ? null : JsonSerializer.Serialize(Capabilities);
        set =>
            Capabilities = value == null ? null : JsonSerializer.Deserialize<Capabilities>(value);
    }

    public IList<PrinterSetup> PrinterSetups { get; set; } = [];
}
