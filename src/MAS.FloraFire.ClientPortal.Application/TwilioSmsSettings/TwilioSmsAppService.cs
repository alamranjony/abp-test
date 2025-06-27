using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Localization;
using MAS.FloraFire.ClientPortal.Permissions;
using MAS.FloraFire.ClientPortal.SmsHistories;
using MAS.FloraFire.ClientPortal.SmsTemplates;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Localization;
using Volo.Abp.BackgroundJobs;
using Volo.Abp.Domain.Entities;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.TwilioSmsSettings
{
    public class TwilioSmsAppService : ClientPortalAppService, ITwilioSmsAppService
    {
        private readonly ISmsTemplateService _smsTemplateService;
        private readonly IStringLocalizer<ClientPortalResource> _localizer;
        private readonly IBackgroundJobManager _backgroundJobManager;
        private readonly ICurrentTenant _currentTenant;
        private readonly ISmsHistoryAppService _smsHistoryAppService;

        public TwilioSmsAppService(
            ISmsTemplateService smsTemplateService,
            IStringLocalizer<ClientPortalResource> localizer,
            IBackgroundJobManager backgroundJobManager,
            ICurrentTenant currentTenant,
            ISmsHistoryAppService smsHistoryAppService
        )
        {
            _smsTemplateService = smsTemplateService;
            _localizer = localizer;
            _backgroundJobManager = backgroundJobManager;
            _currentTenant = currentTenant;
            _smsHistoryAppService = smsHistoryAppService;
        }

        [Authorize(ClientPortalPermissions.TwilioSmsSettings.Default)]
        public async Task SendSmsAsync(TwilioSmsDto input)
        {
            var text = await _smsTemplateService.GetSmsTemplateBySystemName(
                input.SmsTemplateSystemName
            );

            if (text == null)
            {
                throw new EntityNotFoundException(_localizer["SmsTemplate:NotFoundWithSystemName"]);
            }

            var smsHistoryDto = await _smsHistoryAppService.CreateAsync(
                new CreateUpdateSmsHistoryDto
                {
                    Message = text.TemplateContent,
                    TenantId = _currentTenant.Id,
                    RecipientNumber = input.PhoneNumber,
                    Status = SmsStatus.Pending,
                }
            );

            await _backgroundJobManager.EnqueueAsync(
                new TwilioSmsSendingArgs
                {
                    PhoneNumber = input.PhoneNumber,
                    Text = text.TemplateContent,
                    TenantId = _currentTenant.Id,
                    SmsHistoryId = smsHistoryDto.Id,
                }
            );
        }
    }
}
