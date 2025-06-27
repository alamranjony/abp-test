using System;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Defaults;
using MAS.FloraFire.ClientPortal.Localization;
using MAS.FloraFire.ClientPortal.Logs;
using MAS.FloraFire.ClientPortal.Permissions;
using MAS.FloraFire.ClientPortal.QueuedEmails;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Localization;
using Volo.Abp;
using Volo.Abp.Data;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Emailing;
using Volo.Abp.Security.Encryption;
using Volo.Abp.SettingManagement;

namespace MAS.FloraFire.ClientPortal.TenantEmailSettings;

public class TenantEmailSettingAppService : ClientPortalAppService, ITenantEmailSettingsAppService
{
    #region Fields

    private readonly ISettingManager _settingManager;
    private readonly IStringEncryptionService _stringEncryptionService;
    private readonly IEmailSender _emailSender;
    private readonly IRepository<QueuedEmail, Guid> _queuedEmailRepository;
    private readonly IStringLocalizer<ClientPortalResource> _stringLocalizer;
    private readonly IAuditLogAppService _auditLogAppService;

    #endregion

    #region Ctor

    public TenantEmailSettingAppService(
        ISettingManager settingManager,
        IStringEncryptionService stringEncryptionService,
        IEmailSender emailSender,
        IRepository<QueuedEmail, Guid> QueuedEmailRepository,
        IStringLocalizer<ClientPortalResource> stringLocalizer,
        IAuditLogAppService auditLogAppService
    )
    {
        _settingManager = settingManager;
        _stringEncryptionService = stringEncryptionService;
        _emailSender = emailSender;
        _queuedEmailRepository = QueuedEmailRepository;
        _stringLocalizer = stringLocalizer;
        _auditLogAppService = auditLogAppService;
    }

    #endregion

    #region Methods

    [Authorize(ClientPortalPermissions.TenantEmailSettings.Default)]
    public async Task<TenantEmailSettingsDto> GetTenantEmailSettingsAsync()
    {
        var settings = await _settingManager.GetAllForCurrentTenantAsync();
        var emailSettingsDto = new TenantEmailSettingsDto();
        var emailSettingsDtoType = typeof(TenantEmailSettingsDto);
        var emailSettingsType = typeof(Settings.TenantEmailSettings);

        foreach (var property in emailSettingsDtoType.GetProperties())
        {
            var propertyName = property.Name;
            var settingName = emailSettingsType.GetField(propertyName)?.GetValue(null) as string;
            var setting = settings.Find(e => e.Name == settingName);

            if (setting == null)
                continue;

            if (propertyName == nameof(TenantEmailSettingsDto.SecretKey))
                setting.Value = _stringEncryptionService.Decrypt(setting.Value);

            var convertedValue = Convert.ChangeType(setting.Value, property.PropertyType);
            property.SetValue(emailSettingsDto, convertedValue);
        }
        return emailSettingsDto;
    }

    [Authorize(ClientPortalPermissions.TenantEmailSettings.Edit)]
    public async Task SaveTenantEmailSettingsAsync(CreateUpdateTenantEmailSettingsDto input)
    {
        var emailSettingsDtoType = typeof(CreateUpdateTenantEmailSettingsDto);
        var emailSettingsType = typeof(Settings.TenantEmailSettings);

        foreach (var property in emailSettingsDtoType.GetProperties())
        {
            var propertyName = property.Name;

            if (emailSettingsType.GetField(propertyName)?.GetValue(null) is not string settingName)
                continue;

            var propertyValue = property.GetValue(input)?.ToString();

            if (propertyName == nameof(TenantEmailSettingsDto.SecretKey))
                propertyValue = _stringEncryptionService.Encrypt(propertyValue);

            await _settingManager.SetForCurrentTenantAsync(settingName, propertyValue);
        }

        await _auditLogAppService.InsertAuditLogAsync(
            LogTypes.AuditLogType.Settings,
            "Tennant Email Settings Updated"
        );
    }

    public async Task SendTestMailAsync(SendTestMailDto sendTestMailDto)
    {
        var toEmail = sendTestMailDto.TargetEmailAddress;
        var subject = "Test Mail";
        var body = "Email works fine.";

        var queuedEmail = new QueuedEmail
        {
            From =
                await _settingManager.GetOrNullForCurrentTenantAsync(
                    Settings.TenantEmailSettings.DefaultFromAddress
                )
                ?? throw new UserFriendlyException(_stringLocalizer["QueuedEmails:EmailNotValid"]),
            FromName = await _settingManager.GetOrNullForCurrentTenantAsync(
                Settings.TenantEmailSettings.DefaultFromDisplayName
            ),
            To = sendTestMailDto.TargetEmailAddress,
            Subject = subject,
            Body = body,
        };

        await _queuedEmailRepository.InsertAsync(queuedEmail, true);

        var additionalEmailSendingArgs = new AdditionalEmailSendingArgs();
        additionalEmailSendingArgs.ExtraProperties = new ExtraPropertyDictionary
        {
            { QueuedEmailsDefaults.QueuedEmailIdKeyName, queuedEmail.Id },
        };

        await _emailSender.QueueAsync(
            toEmail,
            subject,
            body,
            additionalEmailSendingArgs: additionalEmailSendingArgs
        );
    }

    #endregion
}
