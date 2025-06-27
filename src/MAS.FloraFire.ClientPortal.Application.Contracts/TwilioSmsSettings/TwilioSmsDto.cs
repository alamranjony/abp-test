namespace MAS.FloraFire.ClientPortal.TwilioSmsSettings
{
    public class TwilioSmsDto
    {
        public required string PhoneNumber { get; set; }
        public required string SmsTemplateSystemName { get; set; }
    }
}
