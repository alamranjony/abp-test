using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Volo.Abp;
using Volo.Abp.Domain.Entities;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.PrintNode;

public class Computer : AggregateRoot<Guid>, IMultiTenant, ISoftDelete
{
    public long PrintNodeId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Inet { get; set; }
    public string? Inet6 { get; set; }
    public string? HostName { get; set; }
    public string? Jre { get; set; }
    public DateTime CreateTimestamp { get; set; }
    public string State { get; set; } = string.Empty;
    public string Version { get; set; } = string.Empty;
    public Guid? TenantId { get; set; }
    public bool IsDeleted { get; set; }

    [JsonIgnore]
    public List<Printer> Printers { get; set; } = [];
}
