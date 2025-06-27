using System;

namespace MAS.FloraFire.ClientPortal.SmsHistories
{
    public class CreateUpdateSmsHistoryDto
    {
        public Guid? TenantId { get; set; }
        public string RecipientNumber { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public DateTime? SentTime { get; set; }
        public SmsStatus Status { get; set; }
        public int TryCount { get; set; }
    }
}
