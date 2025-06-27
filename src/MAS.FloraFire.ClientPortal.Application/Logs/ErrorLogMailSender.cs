using System;
using System.Collections.Generic;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Localization;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using Volo.Abp;
using Volo.Abp.Application.Services;
using Volo.Abp.Emailing;
using Volo.Abp.SettingManagement;

namespace MAS.FloraFire.ClientPortal.Logs;

[RemoteService(false)]
public class ErrorLogMailSender : ApplicationService, IErrorLogMailSender
{
    private const string CsvContentType = "text/csv";
    private readonly IEmailSender _emailSender;
    private readonly ISettingManager _settingManager;
    private readonly IStringLocalizer<ClientPortalResource> _stringLocalizer;

    public ErrorLogMailSender(
        IEmailSender emailSender,
        ISettingManager settingManager,
        IStringLocalizer<ClientPortalResource> stringLocalizer
    )
    {
        _emailSender = emailSender;
        _settingManager = settingManager;
        _stringLocalizer = stringLocalizer;
    }

    public async Task SendCriticalLogMailAsync(string subject, string body)
    {
        var (recipientEmail, fromEmailAddress) = await GetConfiguredEmailsAsync();

        var mailMessage = new MailMessage(
            to: recipientEmail,
            from: fromEmailAddress,
            subject: subject,
            body: body.Replace("\n", Environment.NewLine)
        )
        {
            IsBodyHtml = true,
        };

        try
        {
            await _emailSender.SendAsync(mailMessage);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Failed to send critical log email.");
        }
    }

    public async Task SendErrorLogsAsync(IList<ErrorLogDto> errorLogDtos)
    {
        if (errorLogDtos.Count == 0)
        {
            Logger.LogError("No error logs to send");
            return;
        }

        try
        {
            var (recipientEmail, fromEmail) = await GetConfiguredEmailsAsync();
            var subject = _stringLocalizer["Logs:ErrorLogMail:Subject"];
            var body = _stringLocalizer["Logs:ErrorLogMail:Body"];
            var filename = _stringLocalizer[
                "Logs:ErrorLogMail:AttachmentName",
                DateTime.Now.ToString("yyyyMMdd")
            ];
            var csvContent = GenerateCsv(errorLogDtos);
            var csvBytes = Encoding.UTF8.GetBytes(csvContent);

            await SendMailWithAttachmentAsync(
                recipientEmail,
                fromEmail,
                subject,
                body,
                filename,
                csvBytes
            );
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Failed to send error log email");
            throw;
        }
    }

    private async Task<(string RecipientEmail, string FromEmail)> GetConfiguredEmailsAsync()
    {
        var recipientEmail = await _settingManager.GetOrNullForCurrentTenantAsync(
            Settings.CorporateSettings.EmailForErrorLog
        );
        var fromEmail = await _settingManager.GetOrNullForCurrentTenantAsync(
            Settings.TenantEmailSettings.DefaultFromAddress
        );

        if (string.IsNullOrWhiteSpace(recipientEmail))
        {
            throw new InvalidOperationException("Email for error logs is not configured.");
        }

        if (string.IsNullOrWhiteSpace(fromEmail))
        {
            throw new InvalidOperationException("Default sender email is not configured.");
        }

        return (recipientEmail, fromEmail);
    }

    private async Task SendMailWithAttachmentAsync(
        string to,
        string from,
        string subject,
        string body,
        string filename,
        byte[] csvContent
    )
    {
        var attachment = new EmailAttachment { Name = filename, File = csvContent };
        await _emailSender.QueueAsync(
            to: to,
            subject: subject,
            body: body,
            from: from,
            isBodyHtml: false,
            additionalEmailSendingArgs: new AdditionalEmailSendingArgs
            {
                Attachments = [attachment],
            }
        );
    }

    private static string GenerateCsv(IList<ErrorLogDto> errorLogs)
    {
        var csvBuilder = new StringBuilder();
        csvBuilder.AppendLine(
            $"{nameof(ErrorLog.Id)},{nameof(ErrorLog.Level)},{nameof(ErrorLog.ShortMessage)},{nameof(ErrorLog.FullMessage)},{nameof(ErrorLog.IpAddress)},{nameof(ErrorLog.PageUrl)},{nameof(ErrorLog.ReferredUrl)},{nameof(ErrorLog.Username)},{nameof(ErrorLog.StoreName)},{nameof(ErrorLog.TimeStamp)}"
        );
        foreach (var log in errorLogs)
        {
            csvBuilder.AppendLine(
                $"{log.Id},"
                    + $"{EscapeCsv(log.Level)},"
                    + $"{EscapeCsv(log.ShortMessage)},"
                    + $"{EscapeCsv(log.FullMessage)},"
                    + $"{EscapeCsv(log.IpAddress)},"
                    + $"{EscapeCsv(log.PageUrl)},"
                    + $"{EscapeCsv(log.ReferredUrl)},"
                    + $"{EscapeCsv(log.Username)},"
                    + $"{log.StoreName},"
                    + $"{log.TimeStamp:O}"
            );
        }

        return csvBuilder.ToString();
    }

    private static string EscapeCsv(string? value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return string.Empty;
        }

        return value.Contains(',') || value.Contains('"') || value.Contains('\n')
            ? $"\"{value.Replace("\"", "\"\"")}\""
            : value;
    }
}
