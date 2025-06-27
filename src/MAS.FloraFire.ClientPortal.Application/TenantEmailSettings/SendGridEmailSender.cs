using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.BackgroundJob;
using MAS.FloraFire.ClientPortal.Localization;
using Microsoft.Extensions.Localization;
using SendGrid;
using SendGrid.Helpers.Mail;
using Volo.Abp;
using Volo.Abp.BackgroundJobs;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Emailing;
using Volo.Abp.MultiTenancy;
using Volo.Abp.Security.Encryption;
using Volo.Abp.SettingManagement;
using Volo.Abp.Validation;

namespace MAS.FloraFire.ClientPortal.TenantEmailSettings;

public class SendGridEmailSender : EmailSenderBase, IEmailSender, ITransientDependency
{
    private readonly ISettingManager _settingManager;
    private readonly IStringEncryptionService _stringEncryptionService;
    private readonly ICurrentTenant _currentTenant;
    private readonly IBackgroundJobManager _backgroundJobManager;
    private readonly IStringLocalizer<ClientPortalResource> _stringLocalizer;

    public SendGridEmailSender(
        ISettingManager settingManager,
        IStringEncryptionService stringEncryptionService,
        ICurrentTenant currentTenant,
        IEmailSenderConfiguration emailSenderConfiguration,
        IBackgroundJobManager backgroundJobManager,
        IStringLocalizer<ClientPortalResource> stringLocalizer
    )
        : base(currentTenant, emailSenderConfiguration, backgroundJobManager)
    {
        _settingManager = settingManager;
        _stringEncryptionService = stringEncryptionService;
        _currentTenant = currentTenant;
        _backgroundJobManager = backgroundJobManager;
        _stringLocalizer = stringLocalizer;
    }

    protected override async Task SendEmailAsync(MailMessage mail)
    {
        var message = ConvertToSendGridMessage(mail);
        var client = await BuildSendGridClient();

        var response = await client.SendEmailAsync(message);

        if (response.StatusCode == HttpStatusCode.Forbidden)
            throw new AbpException(_stringLocalizer["AuthorizationFailMessage"]);

        if (
            response.StatusCode != HttpStatusCode.OK
            && response.StatusCode != HttpStatusCode.Accepted
        )
            throw new AbpException(_stringLocalizer["EmailFailureMessage"]);
    }

    private async Task<SendGridClient> BuildSendGridClient()
    {
        var encryptedSendGridSecretKey =
            await _settingManager.GetOrNullForCurrentTenantAsync(
                Settings.TenantEmailSettings.SecretKey
            )
            ?? throw new UserFriendlyException(_stringLocalizer["QueuedEmails:SecretKeyNotValid"]);

        var secretKey = _stringEncryptionService.Decrypt(encryptedSendGridSecretKey);
        return new SendGridClient(secretKey);
    }

    private static SendGridMessage ConvertToSendGridMessage(MailMessage mailMessage)
    {
        var fromEmailAddress = new EmailAddress(
            mailMessage.From!.Address,
            mailMessage.From?.DisplayName
        );

        var toEmailAddresses = new List<EmailAddress>();
        foreach (var toMailAddress in mailMessage.To)
            toEmailAddresses.Add(new EmailAddress(toMailAddress.Address));

        var message = MailHelper.CreateSingleEmailToMultipleRecipients(
            fromEmailAddress,
            toEmailAddresses,
            mailMessage.Subject,
            null,
            mailMessage.Body
        );

        if (mailMessage.Attachments.Count > 0)
            message.Attachments = ConvertMailMessageAttachmentsToSendGrid(mailMessage);

        return message;
    }

    private static List<SendGrid.Helpers.Mail.Attachment> ConvertMailMessageAttachmentsToSendGrid(
        MailMessage mailMessage
    )
    {
        var sendGridAttachments = new List<SendGrid.Helpers.Mail.Attachment>();

        foreach (var mailAttachment in mailMessage.Attachments)
        {
            using (var memoryStream = new MemoryStream())
            {
                mailAttachment.ContentStream.CopyTo(memoryStream);
                var fileBytes = memoryStream.ToArray();

                var base64Content = Convert.ToBase64String(fileBytes);

                var sendGridAttachment = new SendGrid.Helpers.Mail.Attachment
                {
                    Content = base64Content,
                    Type = mailAttachment.ContentType.MediaType,
                    Filename = mailAttachment.Name,
                    Disposition = "attachment",
                    ContentId = mailAttachment.ContentId,
                };

                sendGridAttachments.Add(sendGridAttachment);
            }
        }

        return sendGridAttachments;
    }

    protected override async Task NormalizeMailAsync(MailMessage mail)
    {
        if (mail.From == null || mail.From.Address.IsNullOrEmpty())
        {
            var defaultFromAddress =
                await _settingManager.GetOrNullForCurrentTenantAsync(
                    Settings.TenantEmailSettings.DefaultFromAddress
                )
                ?? throw new UserFriendlyException(_stringLocalizer["QueuedEmails:EmailNotValid"]);

            mail.From = new MailAddress(
                defaultFromAddress,
                await _settingManager.GetOrNullForCurrentTenantAsync(
                    Settings.TenantEmailSettings.DefaultFromDisplayName
                ),
                Encoding.UTF8
            );
        }

        mail.HeadersEncoding ??= Encoding.UTF8;
        mail.SubjectEncoding ??= Encoding.UTF8;
        mail.BodyEncoding ??= Encoding.UTF8;
    }

    private void ValidateEmailAddress(string emailAddress)
    {
        if (ValidationHelper.IsValidEmailAddress(emailAddress))
        {
            return;
        }

        throw new UserFriendlyException(_stringLocalizer["QueuedEmails:EmailNotValid"]);
    }

    public override async Task QueueAsync(
        string to,
        string subject,
        string body,
        bool isBodyHtml = true,
        AdditionalEmailSendingArgs? additionalEmailSendingArgs = null
    )
    {
        ValidateEmailAddress(to);

        if (!_backgroundJobManager.IsAvailable())
        {
            await SendAsync(to, subject, body, isBodyHtml, additionalEmailSendingArgs);
            return;
        }

        await _backgroundJobManager.EnqueueAsync(
            new MailSendingJobArgs
            {
                TenantId = _currentTenant.Id,
                To = to,
                Subject = subject,
                Body = body,
                IsBodyHtml = isBodyHtml,
                AdditionalEmailSendingArgs = additionalEmailSendingArgs,
            }
        );
    }

    public override async Task QueueAsync(
        string from,
        string to,
        string subject,
        string body,
        bool isBodyHtml = true,
        AdditionalEmailSendingArgs? additionalEmailSendingArgs = null
    )
    {
        ValidateEmailAddress(to);

        if (!_backgroundJobManager.IsAvailable())
        {
            await SendAsync(from, to, subject, body, isBodyHtml, additionalEmailSendingArgs);
            return;
        }

        await _backgroundJobManager.EnqueueAsync(
            new MailSendingJobArgs
            {
                TenantId = _currentTenant.Id,
                From = from,
                To = to,
                Subject = subject,
                Body = body,
                IsBodyHtml = isBodyHtml,
                AdditionalEmailSendingArgs = additionalEmailSendingArgs,
            }
        );
    }
}
