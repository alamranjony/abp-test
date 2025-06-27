using System;

namespace MAS.FloraFire.ClientPortal.IdentitySessions;

public class IdentitySessionDto
{
    public required string SessionId { get; set; }
    public Guid? TenantId { get; set; }
    public Guid UserId { get; set; }
    public DateTime SignedIn { get; set; }
    public DateTime? LastAccessed { get; set; }
}
