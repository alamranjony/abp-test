using System;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Defaults;
using MAS.FloraFire.ClientPortal.SmsHistories;
using Volo.Abp.BackgroundJobs;
using Volo.Abp.DependencyInjection;
using Volo.Abp.MultiTenancy;
using Volo.Abp.Sms;
using Volo.Abp.Timing;

namespace MAS.FloraFire.ClientPortal.TwilioSmsSettings
{
    public class TwilioSmsSendingJob
        : AsyncBackgroundJob<TwilioSmsSendingArgs>,
            ITransientDependency
    {
        private readonly ISmsSender _smsSender;
        private readonly ISmsHistoryAppService _smsHistoryAppService;
        private readonly ICurrentTenant _currentTenant;
        private readonly IClock _clock;

        public TwilioSmsSendingJob(
            ISmsSender smsSender,
            ISmsHistoryAppService smsHistoryAppService,
            ICurrentTenant currentTenant,
            IClock clock
        )
        {
            _smsSender = smsSender;
            _smsHistoryAppService = smsHistoryAppService;
            _currentTenant = currentTenant;
            _clock = clock;
        }

        public override async Task ExecuteAsync(TwilioSmsSendingArgs args)
        {
            var smsHistoryDto = await GetSmsHistoryAsync(args);

            if (smsHistoryDto.TryCount > SmsHistoryDefaults.MaxTryCount)
                return;

            var smsHistoryToBeUpdated = new CreateUpdateSmsHistoryDto
            {
                TenantId = smsHistoryDto.TenantId,
                RecipientNumber = smsHistoryDto.RecipientNumber,
                Message = smsHistoryDto.Message,
                TryCount = smsHistoryDto.TryCount + 1,
            };

            var message = new SmsMessage(args.PhoneNumber, args.Text);

            try
            {
                await _smsSender.SendAsync(message);

                smsHistoryToBeUpdated.SentTime = _clock.Now;
                smsHistoryToBeUpdated.Status = SmsStatus.Sent;
                await UpdateSmsHistoryAsync(smsHistoryDto.Id, smsHistoryToBeUpdated);
            }
            catch (Exception exc)
            {
                smsHistoryToBeUpdated.SentTime = _clock.Now;
                smsHistoryToBeUpdated.Status =
                    smsHistoryToBeUpdated.TryCount >= SmsHistoryDefaults.MaxTryCount
                        ? SmsStatus.Abandoned
                        : SmsStatus.Failed;
                await UpdateSmsHistoryAsync(smsHistoryDto.Id, smsHistoryToBeUpdated);
                throw new Exception(exc.Message);
            }
        }

        private async Task<SmsHistoryDto> GetSmsHistoryAsync(TwilioSmsSendingArgs args)
        {
            using (_currentTenant.Change(args.TenantId))
            {
                return await _smsHistoryAppService.GetAsync(args.SmsHistoryId);
            }
        }

        private async Task UpdateSmsHistoryAsync(Guid id, CreateUpdateSmsHistoryDto input)
        {
            using (_currentTenant.Change(input.TenantId))
            {
                await _smsHistoryAppService.UpdateAsync(id, input);
            }
        }
    }
}
