using System;
using Volo.Abp.Emailing;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.BackgroundJob;

[Serializable]
public class MailSendingJobArgs : IMultiTenant
{
    public Guid? TenantId { get; set; }
    public string? From { get; set; }
    public required string To { get; set; }
    public string? Subject { get; set; }
    public string? Body { get; set; }
    public bool IsBodyHtml { get; set; } = true;
    public AdditionalEmailSendingArgs? AdditionalEmailSendingArgs { get; set; }
}
