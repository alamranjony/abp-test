using System;

namespace MAS.FloraFire.ClientPortal.Logs;

public class AuditLogWorkerDto
{
    public required string AuditType { get; set; }
    public required string Comment { get; set; }
    public required string IpAddress { get; set; }
    public DateTime CreationTime { get; set; }
}
