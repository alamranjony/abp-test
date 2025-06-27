using System;
using Volo.Abp.Application.Dtos;

namespace MAS.FloraFire.ClientPortal.Logs;

public class ErrorLogDto : EntityDto<int>
{
    public required string Level { get; set; }
    public required string ShortMessage { get; set; }
    public string? FullMessage { get; set; }
    public string? IpAddress { get; set; }
    public string? PageUrl { get; set; }
    public string? ReferredUrl { get; set; }
    public string? Username { get; set; }
    public string? StoreName { get; set; }
    public string? TenantName { get; set; }
    public DateTime TimeStamp { get; set; }
}
