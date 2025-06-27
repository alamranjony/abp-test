using System;
using Volo.Abp.Application.Dtos;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.SmsHistories
{
    public class SmsHistoryDto : FullAuditedEntityDto<Guid>, IMultiTenant
    {
        public string RecipientNumber { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public DateTime? SentTime { get; set; }
        public SmsStatus Status { get; set; }
        public int TryCount { get; set; }
        public Guid? TenantId { get; set; }
    }
}
