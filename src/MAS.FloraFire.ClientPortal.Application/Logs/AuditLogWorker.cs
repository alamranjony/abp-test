using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Defaults;
using MAS.FloraFire.ClientPortal.Localization;
using MAS.FloraFire.ClientPortal.QueuedEmails;
using Microsoft.Extensions.Localization;
using Quartz;
using Volo.Abp;
using Volo.Abp.BackgroundWorkers.Quartz;
using Volo.Abp.Data;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Emailing;
using Volo.Abp.SettingManagement;

namespace MAS.FloraFire.ClientPortal.Logs;

public class AuditLogWorker : QuartzBackgroundWorkerBase
{
    private readonly IEmailSender _emailSender;
    private readonly IAuditLogAppService _auditLogAppService;
    private readonly ISettingManager _settingManager;
    private readonly IStringLocalizer<ClientPortalResource> _stringLocalizer;
    private readonly IRepository<QueuedEmail, Guid> _queuedEmailRepository;

    public AuditLogWorker(
        IEmailSender emailSender,
        IAuditLogAppService auditLogAppService,
        ISettingManager settingManager,
        IStringLocalizer<ClientPortalResource> stringLocalizer,
        IRepository<QueuedEmail, Guid> queuedEmailRepository
    )
    {
        _emailSender = emailSender;
        _auditLogAppService = auditLogAppService;
        _settingManager = settingManager;
        _stringLocalizer = stringLocalizer;
        _queuedEmailRepository = queuedEmailRepository;

        JobDetail = JobBuilder
            .Create<AuditLogWorker>()
            .WithIdentity(nameof(AuditLogWorker))
            .Build();

        Trigger = TriggerBuilder
            .Create()
            .WithIdentity(nameof(AuditLogWorker))
            .WithCronSchedule("0 0 20 ? * SUN *")
            .Build();
    }

    public override async Task Execute(IJobExecutionContext context)
    {
        var auditLogs = await _auditLogAppService.GetLastSevenDaysAuditLogs();

        var emailList = await GetRecipientEmailsAsync();

        foreach (var item in emailList)
        {
            var csvBuilder = new StringBuilder();
            csvBuilder.AppendLine(
                $"{_stringLocalizer["Logs:AuditType"]}, {_stringLocalizer["Logs:Comment"]}, {_stringLocalizer["Logs:IpAddress"]}, {_stringLocalizer["Logs:CreationTime"]}"
            );

            foreach (var log in auditLogs)
            {
                csvBuilder.AppendLine(
                    $"{log.AuditType}, {log.Comment}, {log.IpAddress}, {log.CreationTime.ToString("MM/dd/yyyy HH:mm:ss")}"
                );
            }

            var csvContent = csvBuilder.ToString();
            var csvBytes = Encoding.UTF8.GetBytes(csvContent);
            var toEmail = item;
            var subject = _stringLocalizer["AuditLogs:EmailSubject"];
            var body = _stringLocalizer["AuditLogs:EmailBody"];

            var queuedEmail = new QueuedEmail
            {
                From =
                    await _settingManager.GetOrNullForCurrentTenantAsync(
                        Settings.TenantEmailSettings.DefaultFromAddress
                    )
                    ?? throw new UserFriendlyException(
                        _stringLocalizer["QueuedEmails:EmailNotValid"]
                    ),
                FromName = await _settingManager.GetOrNullForCurrentTenantAsync(
                    Settings.TenantEmailSettings.DefaultFromDisplayName
                ),
                To = item,
                Subject = subject,
                Body = body,
            };

            await _queuedEmailRepository.InsertAsync(queuedEmail, true);

            var additionalEmailSendingArgs = new AdditionalEmailSendingArgs
            {
                Attachments = [new() { File = csvBytes, Name = "AuditLogs.csv" }],
                ExtraProperties = new ExtraPropertyDictionary
                {
                    { QueuedEmailsDefaults.QueuedEmailIdKeyName, queuedEmail.Id },
                },
            };

            await _emailSender.QueueAsync(
                toEmail,
                subject,
                body,
                additionalEmailSendingArgs: additionalEmailSendingArgs
            );
        }
    }

    private async Task<List<string>> GetRecipientEmailsAsync()
    {
        var tenantSettings = await _settingManager.GetAllForCurrentTenantAsync();
        var auditLogEmailsKey = Settings.CorporateSettings.AuditLogEmails;
        var auditLogEmailsValue = tenantSettings
            .FirstOrDefault(setting => setting.Name == auditLogEmailsKey)
            ?.Value;

        return !string.IsNullOrEmpty(auditLogEmailsValue)
            ? auditLogEmailsValue.Split(',').Select(email => email.Trim()).ToList()
            : [];
    }
}
