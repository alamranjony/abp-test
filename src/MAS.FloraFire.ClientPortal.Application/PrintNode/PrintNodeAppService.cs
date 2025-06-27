using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Defaults;
using MAS.FloraFire.ClientPortal.Localization;
using MAS.FloraFire.ClientPortal.Permissions;
using MAS.FloraFire.ClientPortal.QueuedEmails;
using MAS.FloraFire.ClientPortal.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Volo.Abp;
using Volo.Abp.Data;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Emailing;
using Volo.Abp.Identity;
using Volo.Abp.MultiTenancy;
using Volo.Abp.Security.Encryption;
using Volo.Abp.SettingManagement;
using CorporateSetting = MAS.FloraFire.ClientPortal.Settings.CorporateSettings;

namespace MAS.FloraFire.ClientPortal.PrintNode;

[Authorize(ClientPortalPermissions.Printing.Default)]
public class PrintNodeAppService : ClientPortalAppService, IPrintNodeAppService
{
    private const string JsonContentType = "application/json";
    private readonly ICurrentTenant _currentTenant;
    private readonly IRepository<IdentityUser> _identityUserRepository;
    private readonly HttpClient _httpClient;
    private readonly IStringEncryptionService _stringEncryptionService;
    private readonly IRepository<Printer> _printerRepository;
    private readonly ISettingManager _settingManager;
    private readonly IRepository<PrinterSetup> _printerSetupRepository;
    private readonly IStoreContextService _storeContextService;
    private readonly IStringLocalizer<ClientPortalResource> _stringLocalizer;
    private readonly IEmailSender _emailSender;
    private readonly IQueuedEmailsAppService _queuedEmailsAppService;

    public PrintNodeAppService(
        ICurrentTenant currentTenant,
        IRepository<IdentityUser> identityUserRepository,
        HttpClient httpClient,
        IStringEncryptionService stringEncryptionService,
        IRepository<Printer> printerRepository,
        ISettingManager settingManager,
        IRepository<PrinterSetup> printerSetupRepository,
        IStoreContextService storeContextService,
        IStringLocalizer<ClientPortalResource> stringLocalizer,
        IEmailSender emailSender,
        IQueuedEmailsAppService queuedEmailsAppService
    )
    {
        _currentTenant = currentTenant;
        _identityUserRepository = identityUserRepository;
        _httpClient = httpClient;
        _stringEncryptionService = stringEncryptionService;
        _printerRepository = printerRepository;
        _settingManager = settingManager;
        _printerSetupRepository = printerSetupRepository;
        _storeContextService = storeContextService;
        _stringLocalizer = stringLocalizer;
        _emailSender = emailSender;
        _queuedEmailsAppService = queuedEmailsAppService;
    }

    [Authorize(ClientPortalPermissions.Printing.CreateAccount)]
    public async Task<CreateAccountResponseDto> CreatePrintNodeChildAccountForTenantAsync(
        Guid tenantId
    )
    {
        try
        {
            var parentApiKey = await GetPrintNodeApiKeyForTenantAsync(null);
            SetupAuthorizationHeader(parentApiKey);

            using (_currentTenant.Change(tenantId))
            {
                var primaryTenantUser = await GetPrimaryUserForCurrentTenantAsync();
                var tenantEmail = primaryTenantUser.Email;

                var password = GenerateRandomPassword();
                var accountDto = new AccountDto { Email = tenantEmail, Password = password };
                var createAccountDto = new CreateAccountDto
                {
                    Account = accountDto,
                    ApiKeys = [PrintNodeDefaults.DefaultApiDescription],
                };

                var jsonContent = JsonConvert.SerializeObject(createAccountDto);
                var content = new StringContent(jsonContent, Encoding.UTF8, JsonContentType);
                var response = await _httpClient.PostAsync(PrintNodeDefaults.AccountUrl, content);

                if (response.StatusCode == HttpStatusCode.Conflict)
                {
                    throw new UserFriendlyException(
                        _stringLocalizer["PrintNode:AccountAlreadyExist", tenantEmail]
                    );
                }

                response.EnsureSuccessStatusCode();

                var responseContent = await response.Content.ReadAsStringAsync();
                var createAccountResponse = JsonConvert.DeserializeObject<CreateAccountResponseDto>(
                    responseContent
                );

                if (createAccountResponse is null)
                {
                    throw new Exception(
                        "Failed to deserialize the PrintNode response. Response content: "
                            + responseContent
                    );
                }

                await SaveApiKeyInSettingAsync(createAccountResponse);

                var (subject, body) = CreatePrintNodeAccountEmailContent(tenantEmail, password);

                var from = await _settingManager.GetOrNullForCurrentTenantAsync(
                    Settings.TenantEmailSettings.DefaultFromAddress
                );
                var queuedEmail = await _queuedEmailsAppService.CreateAsync(
                    new CreateUpdateQueuedEmailDto
                    {
                        From = from,
                        To = tenantEmail,
                        Subject = subject,
                        Body = body,
                    }
                );

                var additionalEmailSendingArgs = new AdditionalEmailSendingArgs
                {
                    ExtraProperties = new ExtraPropertyDictionary
                    {
                        [QueuedEmailsDefaults.QueuedEmailIdKeyName] = queuedEmail.Id,
                    },
                };

                await _emailSender.QueueAsync(
                    to: tenantEmail,
                    subject: subject,
                    body: body,
                    isBodyHtml: true,
                    additionalEmailSendingArgs: additionalEmailSendingArgs
                );

                return createAccountResponse;
            }
        }
        catch (Exception ex)
        {
            Logger.LogError(
                ex,
                "Failed to create PrintNode child account for tenant {TenantId}",
                tenantId
            );
            throw;
        }
    }

    public async Task<List<PrinterLookupDto>> GetPrintersForCurrentTenantAsync()
    {
        var printers = await _printerRepository.GetListAsync();

        return printers
            .Select(e => new PrinterLookupDto
            {
                Id = e.Id,
                PrintNodeId = e.PrintNodeId,
                Name = e.Name,
                Description = e.Description,
                State = e.State,
                Bins = e.Capabilities?.Bins ?? [],
            })
            .ToList();
    }

    public async Task CreateOrUpdatePrintNodeApiKeyForTenantAsync(Guid tenantId)
    {
        var parentApiKey = await GetPrintNodeApiKeyForTenantAsync(null);
        SetupAuthorizationHeader(parentApiKey);

        using (_currentTenant.Change(tenantId))
        {
            var primaryTenantUser = await GetPrimaryUserForCurrentTenantAsync();
            _httpClient.DefaultRequestHeaders.Add(
                PrintNodeDefaults.ChildAccountByEmailHeaderKey,
                primaryTenantUser.Email
            );

            var whoAmIResponse = await _httpClient.GetAsync(PrintNodeDefaults.WhoAmIUrl);
            if (!whoAmIResponse.IsSuccessStatusCode)
            {
                throw new Exception(
                    $"No PrintNode child account found for email: {primaryTenantUser.Email}"
                );
            }

            _ = await _httpClient.DeleteAsync(PrintNodeDefaults.DefaultApiKeyUrl);
            var createKeyResponse = await _httpClient.PostAsync(
                PrintNodeDefaults.DefaultApiKeyUrl,
                null
            );
            createKeyResponse.EnsureSuccessStatusCode();

            var newKey = JsonConvert.DeserializeObject<string>(
                await createKeyResponse.Content.ReadAsStringAsync()
            );
            var encryptedApiKey = _stringEncryptionService.Encrypt(newKey);

            await _settingManager.SetForCurrentTenantAsync(
                CorporateSetting.PrintNodeApiKey,
                encryptedApiKey
            );
        }
    }

    public async Task<string> GetPrintNodeApiKeyForTenantAsync(Guid? tenantId)
    {
        using (_currentTenant.Change(tenantId))
        {
            var encryptedApiKey = await _settingManager.GetOrNullForCurrentTenantAsync(
                CorporateSetting.PrintNodeApiKey
            );

            if (string.IsNullOrEmpty(encryptedApiKey))
            {
                throw new UserFriendlyException(_stringLocalizer["PrintNode:APIKeyNotFound"]);
            }

            return _stringEncryptionService.Decrypt(encryptedApiKey)!;
        }
    }

    public async Task<CreatePrintJobResultDto> CreatePrintJobAsync(CreatePrintJobDto input)
    {
        var currentStore = await _storeContextService.GetCurrentStoreOrThrowAsync();
        var printerSetup = await GetPrinterSetupForJobAsync(currentStore.Id, input.PrintJobType);

        var printer = await _printerRepository.FindAsync(e => e.Id == printerSetup.OrderPrinterId);
        if (printer is null)
        {
            throw new UserFriendlyException(
                _stringLocalizer["PrintNode:PrinterNotFound", printerSetup.OrderPrinterId!],
                _stringLocalizer["PrintNode:PrinterNotFound:Code"]
            );
        }

        if (!string.IsNullOrWhiteSpace(printerSetup.OrderTray))
        {
            input.PrintOptions ??= new PrintOptions();
            input.PrintOptions.Bin = printerSetup.OrderTray;
        }

        var jobId = await SendPrintJobToPrintNodeAsync(
            printerId: printer.PrintNodeId,
            base64Content: input.Base64Content,
            title: input.Title,
            source: input.Source,
            printOptions: input.PrintOptions
        );

        return new CreatePrintJobResultDto { JobId = jobId };
    }

    private async Task<string> SendPrintJobToPrintNodeAsync(
        long printerId,
        string base64Content,
        string? title,
        string? source,
        PrintOptions? printOptions = null
    )
    {
        if (string.IsNullOrEmpty(base64Content))
        {
            throw new ArgumentException(
                "PDF content cannot be null or empty.",
                nameof(base64Content)
            );
        }

        var apiKey = await GetPrintNodeApiKeyForTenantAsync(_currentTenant.Id);
        SetupAuthorizationHeader(apiKey);

        var request = new PrintJobRequestDto
        {
            PrinterId = printerId,
            Title = title,
            Content = base64Content,
            Source = source,
            PrintOptions = printOptions,
        };

        return await SendPrintRequestWithRetryAsync(request);
    }

    private async Task<string> SendPrintRequestWithRetryAsync(PrintJobRequestDto request)
    {
        var json = JsonConvert.SerializeObject(request);
        using var body = new StringContent(json, Encoding.UTF8, JsonContentType);

        var attempt = 0;
        Exception? lastException = null;

        while (attempt < PrintNodeDefaults.MaxRetryAttempts)
        {
            attempt++;

            try
            {
                var response = await _httpClient.PostAsync(PrintNodeDefaults.PrintJobUrl, body);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (response.StatusCode == HttpStatusCode.Created)
                {
                    return responseContent;
                }

                throw new HttpRequestException(
                    $"PrintNode API request failed with status code: {(int)response.StatusCode} - {response.StatusCode}. "
                        + $"Response: {responseContent}"
                );
            }
            catch (Exception ex)
            {
                lastException = ex;
                await Task.Delay(PrintNodeDefaults.RetryDelayMilliseconds);
            }
        }

        throw new UserFriendlyException(
            _stringLocalizer[
                "PrintNode:PrintJobFailed",
                PrintNodeDefaults.MaxRetryAttempts,
                lastException?.Message!
            ],
            _stringLocalizer["PrintNode:PrintJobFailed:Code"]
        );
    }

    private async Task<PrinterSetupDto> GetPrinterSetupForJobAsync(
        Guid storeId,
        PrintJobType printJobType
    )
    {
        var printerSetups = await _printerSetupRepository.GetListAsync(e => e.StoreId == storeId);
        var printerSetup = printerSetups.FirstOrDefault(e => e.PrintJobType == printJobType);

        if (printerSetup?.OrderPrinterId is null || printerSetup.OrderPrinterId == Guid.Empty)
        {
            printerSetup = printerSetups.FirstOrDefault(e =>
                e.PrintJobType == PrintJobType.LocalOrder
            );
        }

        if (printerSetup?.OrderPrinterId == null)
        {
            throw new UserFriendlyException(
                _stringLocalizer["PrintNode:PrinterConfigurationMissing", printJobType],
                _stringLocalizer["PrintNode:PrinterConfigurationMissing:Code"]
            );
        }

        return ObjectMapper.Map<PrinterSetup, PrinterSetupDto>(printerSetup);
    }

    private void SetupAuthorizationHeader(string apiKey)
    {
        var authValue = Convert.ToBase64String(Encoding.UTF8.GetBytes(apiKey));
        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
            PrintNodeDefaults.AuthHeaderScheme,
            authValue
        );
    }

    private async Task SaveApiKeyInSettingAsync(CreateAccountResponseDto input)
    {
        _ = input.ApiKeys.TryGetValue(PrintNodeDefaults.DefaultApiDescription, out var apiKey);

        if (string.IsNullOrEmpty(apiKey))
        {
            throw new UserFriendlyException(_stringLocalizer["PrintNode:APIKeyNotFoundInResponse"]);
        }

        var encryptedApiKey = _stringEncryptionService.Encrypt(apiKey);
        await _settingManager.SetForCurrentTenantAsync(
            CorporateSetting.PrintNodeApiKey,
            encryptedApiKey
        );
    }

    private async Task<IdentityUser> GetPrimaryUserForCurrentTenantAsync()
    {
        var primaryTenantUser = await (await _identityUserRepository.GetQueryableAsync())
            .AsNoTracking()
            .Where(e => e.UserName == PrintNodeDefaults.PrimaryUserUsername)
            .FirstOrDefaultAsync();

        if (primaryTenantUser is null)
        {
            throw new Exception($"Primary user not found for tenant {_currentTenant.Id}.");
        }

        return primaryTenantUser;
    }

    private static (string Subject, string Body) CreatePrintNodeAccountEmailContent(
        string email,
        string password
    )
    {
        const string subject = "Your PrintNode Account Has Been Created";
        var body = $"""
                <html>
                  <body>
                    <p>Dear User,</p>
                    <p>Your PrintNode account has been successfully created. You can use the following credentials to log in:</p>
                    <ul>
                      <li><strong>Email:</strong> {email}</li>
                      <li><strong>Password:</strong> {password}</li>
                    </ul>
                    <p>
                      You can access your account here: 
                      <a href="https://app.printnode.com/">https://app.printnode.com/</a>
                    </p>
                    <p>
                      If you haven't already, please download the PrintNode client here: 
                      <a href="https://www.printnode.com/en/download">https://www.printnode.com/en/download</a>
                    </p>
                    <p>We recommend logging in and changing your password upon first use.</p>
                    <br/>
                    <p>Best regards,<br/>Your FloraFire Team</p>
                  </body>
                </html>
            """;

        return (subject, body);
    }

    private static string GenerateRandomPassword()
    {
        const int passwordLength = 8;
        const string allowedCharacters =
            "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890";
        var password = new char[passwordLength];

        var buffer = new byte[sizeof(uint)];
        using var generator = RandomNumberGenerator.Create();
        for (var i = 0; i < passwordLength; i++)
        {
            generator.GetBytes(buffer);
            var num = BitConverter.ToUInt32(buffer, 0);
            password[i] = allowedCharacters[(int)(num % (uint)allowedCharacters.Length)];
        }

        return new string(password);
    }
}
