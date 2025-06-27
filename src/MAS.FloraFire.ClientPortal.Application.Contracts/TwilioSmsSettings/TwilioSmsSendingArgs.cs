using System;

namespace MAS.FloraFire.ClientPortal.TwilioSmsSettings
{
    [Serializable]
    public class TwilioSmsSendingArgs
    {
        public Guid? TenantId { get; set; }
        public Guid SmsHistoryId { get; set; }
        public string PhoneNumber { get; set; } = string.Empty;
        public string Text { get; set; } = string.Empty;
    }
}
