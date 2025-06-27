using System;
using System.Collections.Generic;

namespace MAS.FloraFire.ClientPortal.TomTom;

public class CreateUpdateTomTomApiKeySettingsDto
{
    public string? ApiKey { get; set; }
    public List<string> AlternativeKeys { get; set; } = [];
    public Guid? TenantId { get; set; }
}
