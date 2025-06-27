using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.TomTom;

public class TomTomApiKeySettings : AuditedAggregateRoot<Guid>, IMultiTenant
{
    public string? ApiKey { get; set; }
    public string? AlternativeKeysJson { get; set; }

    [NotMapped]
    public List<string> AlternativeKeys
    {
        get =>
            string.IsNullOrEmpty(AlternativeKeysJson)
                ? new List<string>()
                : JsonSerializer.Deserialize<List<string>>(AlternativeKeysJson)
                    ?? new List<string>();
        set => AlternativeKeysJson = JsonSerializer.Serialize(value);
    }
    public Guid? TenantId { get; set; }
}
