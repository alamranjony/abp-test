using System;
using Volo.Abp.Application.Dtos;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.TwilioSmsSettings
{
    public class TwilioSmsSettingDto : FullAuditedEntityDto<Guid>, IMultiTenant
    {
        public Guid? TenantId { get; set; }
        public string? AccountSID { get; set; }
        public string? AuthToken { get; set; }
        public string? FromPhoneNumber { get; set; }
    }
}
