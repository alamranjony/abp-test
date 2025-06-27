using System.Threading.Tasks;
using Twilio;
using Twilio.Rest.Api.V2010.Account;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Sms;

namespace MAS.FloraFire.ClientPortal.TwilioSmsSettings
{
    public class TwilioSmsSender : ISmsSender, ITransientDependency
    {
        private readonly ITwilioSmsSettingAppService _twilioSmsSettingAppService;

        public TwilioSmsSender(ITwilioSmsSettingAppService twilioSmsSettingAppService)
        {
            _twilioSmsSettingAppService = twilioSmsSettingAppService;
        }

        public async Task SendAsync(SmsMessage smsMessage)
        {
            var smsSettings = await _twilioSmsSettingAppService.GetGlobalTwilioSmsSettingsAsync();

            if (
                smsSettings.AccountSID is null
                || smsSettings.AuthToken is null
                || smsSettings.FromPhoneNumber is null
            )
            {
                return;
            }

            TwilioClient.Init(smsSettings.AccountSID, smsSettings.AuthToken);

            await MessageResource.CreateAsync(
                body: smsMessage.Text,
                from: new Twilio.Types.PhoneNumber(smsSettings.FromPhoneNumber),
                to: new Twilio.Types.PhoneNumber(smsMessage.PhoneNumber)
            );
        }
    }
}
