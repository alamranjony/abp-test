using System;
using System.Threading.Tasks;
using GlobalPayments.Api.Entities;
using GlobalPayments.Api.PaymentMethods;
using GlobalPayments.Api.Services;
using MAS.FloraFire.ClientPortal.Customers;
using MAS.FloraFire.ClientPortal.Localization;
using MAS.FloraFire.ClientPortal.Payment;
using Microsoft.Extensions.Localization;
using Volo.Abp;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Security.Encryption;
using Customer = MAS.FloraFire.ClientPortal.Customers.Customer;

namespace MAS.FloraFire.ClientPortal.Card;

public class CardService : ApplicationService, ICardService
{
    private readonly HpsCreditAppService _hpsCreditAppService;
    private readonly IRepository<Customer, Guid> _customerRepository;
    private readonly IStringEncryptionService _stringEncryptionService;
    private readonly ICustomerCardHistoryAppService _customerCardHistoryAppService;
    private readonly IStringLocalizer<ClientPortalResource> _stringLocalizer;

    public CardService(
        HpsCreditAppService hpsCreditAppService,
        IRepository<Customer, Guid> customerRepository,
        IStringEncryptionService stringEncryptionService,
        ICustomerCardHistoryAppService customerCardHistoryAppService,
        IStringLocalizer<ClientPortalResource> stringLocalizer
    )
    {
        _hpsCreditAppService = hpsCreditAppService;
        _customerRepository = customerRepository;
        _stringEncryptionService = stringEncryptionService;
        _customerCardHistoryAppService = customerCardHistoryAppService;
        _stringLocalizer = stringLocalizer;
    }

    public async Task<CardPaymentResponseDto> ProcessCreditCardPaymentAsync(
        CardPaymentRequestDto input
    )
    {
        if (input.CustomerId == Guid.Empty || string.IsNullOrEmpty(input.CardToken))
            throw new UserFriendlyException(
                _stringLocalizer["Card:Payment:CreditCard:ArgumentNullException"]
            );

        var customer = await _customerRepository.GetAsync(input.CustomerId);
        if (customer is null)
            throw new UserFriendlyException(
                _stringLocalizer["Pos:Payment:CreditCard:InvalidCustomer"]
            );

        var card = new CreditCardData { Token = input.CardToken };
        var response = await _hpsCreditAppService.VerifyCardAsync(card, customer);

        if (
            response.Transaction is null
            || response.Transaction?.ResponseCode != PaymentResponse.Success
            || string.IsNullOrEmpty(response.Token)
        )
            throw new UserFriendlyException(
                _stringLocalizer["Pos:Payment:CreditCard:CardVerifyFailed"]
            );

        var details = GetTransactionDetails(response.Transaction.TransactionId);
        if (details is null)
            throw new UserFriendlyException(
                _stringLocalizer["Pos:Payment:CreditCard:TransactionDetailsNotFound"]
            );

        var encryptedCardData = new CreateCustomerCardHistoryDto
        {
            CustomerId = input.CustomerId,
            CardType = _stringEncryptionService.Encrypt(response.Transaction.CardType) ?? "",
            MaskedCardNumber = _stringEncryptionService.Encrypt(details.MaskedCardNumber) ?? "",
            Token = _stringEncryptionService.Encrypt(response.Token) ?? "",
        };

        await _customerCardHistoryAppService.CreateAsync(encryptedCardData);

        var amountIncPaymentMethodAdditionalFee = Math.Round(
            input.Amount + input.PaymentMethodAdditionalFee,
            2
        );
        var chargeResponse = await ChargeCardAsync(
            response.Token,
            customer,
            amountIncPaymentMethodAdditionalFee
        );

        return GetResponse(input, chargeResponse);
    }

    public async Task<CardPaymentResponseDto> ProcessSavedCardPaymentAsync(
        CardPaymentRequestDto input
    )
    {
        if (input.CustomerId == Guid.Empty || string.IsNullOrEmpty(input.SavedToken))
            throw new UserFriendlyException(
                _stringLocalizer["Card:Payment:CreditCard:ArgumentNullException"]
            );

        var customer = await _customerRepository.GetAsync(input.CustomerId);
        if (customer is null)
            throw new UserFriendlyException(
                _stringLocalizer["Pos:Payment:CreditCard:InvalidCustomer"]
            );

        var chargeResponse = await ChargeCardAsync(input.SavedToken, customer, input.Amount);

        return GetResponse(input, chargeResponse);
    }

    private static TransactionSummary GetTransactionDetails(string transactionId) =>
        ReportingService.TransactionDetail(transactionId).Execute();

    private async Task<Transaction?> ChargeCardAsync(
        string token,
        Customer customer,
        decimal amount
    )
    {
        var cardData = new CreditCardData { Token = token };
        return await _hpsCreditAppService.ChargeCardAsync(cardData, customer, amount);
    }

    private static CardPaymentResponseDto GetResponse(
        CardPaymentRequestDto input,
        Transaction? transaction
    )
    {
        return new()
        {
            CardToken = input.CardToken,
            SavedToken = input.SavedToken,
            Amount = input.Amount,
            PaymentMethodAdditionalFee = input.PaymentMethodAdditionalFee,
            CustomerId = input.CustomerId,
            IsSuccess = transaction?.ResponseCode == PaymentResponse.Success,
            ResponseCode = transaction?.ResponseCode,
            AuthorizationCode = transaction?.AuthorizationCode,
            ReferenceNumber = transaction?.ReferenceNumber,
            ResponseMessage = transaction?.ResponseMessage,
            TransactionId = transaction?.TransactionId,
            CardType = transaction?.CardType,
            CardBrandTransactionId = transaction?.CardBrandTransactionId,
        };
    }
}
