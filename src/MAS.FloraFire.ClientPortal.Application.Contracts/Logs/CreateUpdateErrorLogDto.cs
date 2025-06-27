using System;
using System.ComponentModel.DataAnnotations;

namespace MAS.FloraFire.ClientPortal.Logs;

public class CreateUpdateErrorLogDto
{
    public LogLevel Level { get; set; }

    [Required]
    public required string ShortMessage { get; set; }

    public string? FullMessage { get; set; }
    public string? IpAddress { get; set; }
    public string? PageUrl { get; set; }
    public string? ReferredUrl { get; set; }
    public string? Username { get; set; }
    public Guid? StoreId { get; set; }
    public DateTime TimeStamp { get; set; } = DateTime.UtcNow;
}
