using System;
using System.Collections.Generic;
using Volo.Abp.Application.Dtos;

namespace MAS.FloraFire.ClientPortal.PrintNode;

public class PrinterLookupDto : EntityDto<Guid>
{
    public required long PrintNodeId { get; set; }
    public required string Name { get; set; }
    public string? Description { get; set; }
    public required string State { get; set; }
    public IList<string> Bins { get; set; } = [];
}
