using System;
using Volo.Abp.Application.Dtos;

namespace MAS.FloraFire.ClientPortal.Values;

public class ValueTypeDto : EntityDto<Guid>
{
    public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public string? MappedValueTypeSettingName { get; set; }
}
