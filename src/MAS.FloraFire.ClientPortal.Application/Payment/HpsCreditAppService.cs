using System;
using System.Linq;
using System.Threading.Tasks;
using GlobalPayments.Api;
using GlobalPayments.Api.Entities;
using GlobalPayments.Api.PaymentMethods;
using GlobalPayments.Api.Services;
using MAS.FloraFire.ClientPortal.Countries;
using MAS.FloraFire.ClientPortal.CreditCardSettings;
using MAS.FloraFire.ClientPortal.Customers;
using MAS.FloraFire.ClientPortal.Localization;
using MAS.FloraFire.ClientPortal.Logs;
using MAS.FloraFire.ClientPortal.Orders;
using MAS.FloraFire.ClientPortal.PaymentHistories;
using MAS.FloraFire.ClientPortal.StateProvinces;
using Microsoft.Extensions.Localization;
using Volo.Abp;
using Volo.Abp.Application.Services;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Security.Encryption;
using Volo.Abp.SettingManagement;
using Address = GlobalPayments.Api.Entities.Address;
using Customer = MAS.FloraFire.ClientPortal.Customers.Customer;

namespace MAS.FloraFire.ClientPortal.Payment;

[RemoteService(false)]
public class HpsCreditAppService : ApplicationService, ITransientDependency
{
    private readonly ISettingManager _settingManager;
    private readonly IStringEncryptionService _stringEncryptionService;
    private readonly IAuditLogAppService _auditLogAppService;
    private readonly IStateProvinceAppService _stateProvinceAppService;
    private readonly ICountryAppService _countryAppService;
    private const string _currencyCode = "USD";
    private readonly IPaymentHistoryAppService _paymentHistoryAppService;
    private readonly IStringLocalizer<ClientPortalResource> _stringLocalizer;

    public HpsCreditAppService(
        ISettingManager settingManager,
        IStringEncryptionService stringEncryptionService,
        IAuditLogAppService auditLogAppService,
        IStateProvinceAppService stateProvinceAppService,
        ICountryAppService countryAppService,
        IPaymentHistoryAppService paymentHistoryAppService,
        ICustomerAppService customerAppService,
        IStringLocalizer<ClientPortalResource> stringLocalizer
    )
    {
        _settingManager = settingManager;
        _stringEncryptionService = stringEncryptionService;
        _auditLogAppService = auditLogAppService;
        _stateProvinceAppService = stateProvinceAppService;
        _countryAppService = countryAppService;
        _paymentHistoryAppService = paymentHistoryAppService;
        InitializeSettingsAsync().ConfigureAwait(false);
        _stringLocalizer = stringLocalizer;
    }

    private async Task<CreditCardSettingDto> GetCreditCardSettingsAsync()
    {
        var settings = await _settingManager.GetAllForCurrentTenantAsync();
        var creditCardSettings = new CreditCardSettingDto();
        var settingsDictionary = settings.ToDictionary(e => e.Name, e => e.Value);

        foreach (var property in typeof(CreditCardSettingDto).GetProperties())
        {
            var settingName =
                typeof(Settings.CreditCardSettings).GetField(property.Name)?.GetValue(null)
                as string;

            if (string.IsNullOrEmpty(settingName) || !settingsDictionary.ContainsKey(settingName))
                continue;

            var settingValue = settingsDictionary[settingName];

            settingValue = property.Name switch
            {
                nameof(CreditCardSettingDto.SecretKey) or nameof(CreditCardSettingDto.PublicKey) =>
                    _stringEncryptionService.Decrypt(settingValue),
                _ => settingValue,
            };

            property.SetValue(
                creditCardSettings,
                Convert.ChangeType(settingValue, property.PropertyType)
            );
        }

        return creditCardSettings;
    }

    private async Task<Address> CreateAddressAsync(Customer customer)
    {
        var country = await _countryAppService.GetAsync(customer.CountryId);
        var province = await _stateProvinceAppService.GetAsync(customer.StateProvinceId);

        return new Address
        {
            StreetAddress1 = customer.Address1,
            StreetAddress2 = customer.Address2,
            City = customer.City,
            Province = province.Name,
            PostalCode = customer.Zip,
            Country = country.Name,
            CountryCode = country.ThreeLetterIsoCode,
            Name = customer.Name,
        };
    }

    private async Task LogVerificationFailureAsync(Transaction? response)
    {
        await _auditLogAppService.InsertAuditLogAsync(
            LogTypes.AuditLogType.Payment,
            $"Card verification failed, ResponseCode {response?.ResponseCode}, Message: {response?.ResponseMessage}"
        );
    }

    private async Task LogChargeSuccessAsync(Transaction? response)
    {
        await _auditLogAppService.InsertAuditLogAsync(
            LogTypes.AuditLogType.Payment,
            $"Charge success, ResponseCode {response?.ResponseCode}, Message: {response?.ResponseMessage}"
        );
    }

    public async Task<(Transaction? Transaction, string? Token)> VerifyCardAsync(
        CreditCardData cardData,
        Customer customer
    )
    {
        try
        {
            var address = await CreateAddressAsync(customer);
            var response = cardData
                .Verify()
                .WithAddress(address)
                .WithRequestMultiUseToken(true)
                .Execute();

            if (response?.ResponseCode != PaymentResponse.Success)
            {
                await LogVerificationFailureAsync(response);
            }

            return (response, response?.Token);
        }
        catch (Exception ex)
        {
            throw new UserFriendlyException(ex.Message);
        }
    }

    public async Task<Transaction?> ChargeCardAsync(
        CreditCardData cardData,
        Customer customer,
        decimal amount,
        Guid orderId
    )
    {
        try
        {
            var address = await CreateAddressAsync(customer);
            var response = cardData
                .Charge(amount)
                .WithCurrency(_currencyCode)
                .WithAddress(address)
                .Execute();

            if (response?.ResponseCode == PaymentResponse.Success)
            {
                await LogChargeSuccessAsync(response);
            }

            if (response != null)
            {
                ReportingService.TransactionDetail(response.TransactionId).Execute();
                //ToDo: keep seperate table to store the card data
            }

            return response;
        }
        catch (Exception ex)
        {
            throw new UserFriendlyException(ex.Message);
        }
    }

    public async Task<Transaction?> ChargeCardAsync(
        CreditCardData cardData,
        Customer customer,
        decimal amount
    )
    {
        try
        {
            var address = await CreateAddressAsync(customer);
            var response = cardData
                .Charge(amount)
                .WithCurrency(_currencyCode)
                .WithAddress(address)
                .Execute();

            if (response?.ResponseCode == PaymentResponse.Success)
            {
                await LogChargeSuccessAsync(response);
            }

            if (response != null)
            {
                ReportingService.TransactionDetail(response.TransactionId).Execute();
            }

            return response;
        }
        catch (Exception ex)
        {
            throw new UserFriendlyException(ex.Message);
        }
    }

    public async Task<Transaction> RefundAsync(RefundPaymentDto refundPaymentDto)
    {
        var paymentHistory = await _paymentHistoryAppService.GetAsync(
            refundPaymentDto.PaymentHistoryId
        );

        if (paymentHistory == null)
            throw new UserFriendlyException(
                _stringLocalizer["PaymentHistory:PaymentHistoryNotFound"]
            );

        var chargedAmount = Math.Round(
            paymentHistory.AmountCharged + paymentHistory.PaymentMethodAdditionalFee,
            2
        );

        try
        {
            var response = Transaction
                .FromId(paymentHistory.TransactionId)
                .Refund(chargedAmount)
                .WithCurrency(_currencyCode)
                .Execute();

            if (response is null)
                throw new UserFriendlyException(_stringLocalizer["Pos:RefundFailed"]);

            if (response.ResponseCode == PaymentResponse.Success)
                await LogChargeSuccessAsync(response);

            return response;
        }
        catch (Exception ex)
        {
            throw new UserFriendlyException(ex.Message);
        }
    }

    private async Task InitializeSettingsAsync()
    {
        var settings = await GetCreditCardSettingsAsync();
        ServicesContainer.ConfigureService(
            new PorticoConfig
            {
                SecretApiKey = settings.SecretKey,
                ServiceUrl = settings.ServiceUrl,
                DeveloperId = settings.DeveloperId,
                VersionNumber = settings.VersionNumber,
            }
        );
    }
}
