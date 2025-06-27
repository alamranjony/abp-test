using System;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using MAS.FloraFire.ClientPortal.Common;
using MAS.FloraFire.ClientPortal.Countries;
using MAS.FloraFire.ClientPortal.EAPIMessageService;
using MAS.FloraFire.ClientPortal.Orders;
using MAS.FloraFire.ClientPortal.Payment;
using MAS.FloraFire.ClientPortal.PaymentHistories;
using MAS.FloraFire.ClientPortal.Recipients;
using MAS.FloraFire.ClientPortal.Settings.StoreSpecificSettings;
using MAS.FloraFire.ClientPortal.StateProvinces;
using MAS.FloraFire.ClientPortal.Utils;
using MAS.FloraFire.ClientPortal.WireServices.BloomNet;
using MAS.FloraFire.ClientPortal.WireServices.BloomNet.RequestDto;
using MAS.FloraFire.ClientPortal.WireServices.FlowerShopNetwork;
using MAS.FloraFire.ClientPortal.WireServices.FlowerShopNetwork.CommonDtos;
using MAS.FloraFire.ClientPortal.WireServices.FlowerShopNetwork.RequestDtos;
using MAS.FloraFire.ClientPortal.WireServices.FTD;
using MAS.FloraFire.ClientPortal.WireServices.MasDirect;
using MAS.FloraFire.ClientPortal.WireServices.MercuryEAPI;
using MAS.FloraFire.ClientPortal.WireServices.Teleflora;
using MAS.FloraFire.ClientPortal.WireServices.Teleflora.Requests;
using Microsoft.Extensions.Logging;
using Volo.Abp;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.MultiTenancy;
using OccasionCode = MAS.FloraFire.ClientPortal.Recipients.OccasionCode;
using Recipient = MAS.FloraFire.ClientPortal.Recipients.Recipient;

namespace MAS.FloraFire.ClientPortal.WireServices.Common;

[RemoteService(false)]
public class WireServiceSendOrderService : ApplicationService
{
    private readonly ICountryAppService _countryAppService;
    private readonly IStateProvinceAppService _stateProvinceAppService;
    private readonly IBloomNetApiService _bloomNetApiService;
    private readonly ITelefloraApiService _telefloraApiService;
    private readonly IFlowerShopNetworkAppService _flowerShopNetworkAppService;
    private readonly IMasDirectAppService _masDirectAppService;
    private readonly IPaymentHistoryAppService _paymentHistoryAppService;
    private readonly IRepository<Order> _orderRepository;
    private readonly ICurrentTenant _currentTenant;
    private readonly EapiAppService _eapiAppService;
    private readonly IRepository<SubOrder> _subOrderRepository;
    private readonly IRepository<WireServiceOrderAdditionalData> _wireServiceOrderAdditionalDataRepository;

    public WireServiceSendOrderService(
        ICountryAppService countryAppService,
        IStateProvinceAppService stateProvinceAppService,
        IBloomNetApiService bloomNetApiService,
        ITelefloraApiService telefloraApiService,
        IFlowerShopNetworkAppService flowerShopNetworkAppService,
        IMasDirectAppService masDirectAppService,
        IPaymentHistoryAppService paymentHistoryAppService,
        IRepository<Order> orderRepository,
        ICurrentTenant currentTenant,
        EapiAppService eapiAppService,
        IRepository<SubOrder> subOrderRepository,
        IRepository<WireServiceOrderAdditionalData> wireServiceOrderAdditionalDataRepository
    )
    {
        _countryAppService = countryAppService;
        _stateProvinceAppService = stateProvinceAppService;
        _bloomNetApiService = bloomNetApiService;
        _telefloraApiService = telefloraApiService;
        _flowerShopNetworkAppService = flowerShopNetworkAppService;
        _masDirectAppService = masDirectAppService;
        _paymentHistoryAppService = paymentHistoryAppService;
        _orderRepository = orderRepository;
        _currentTenant = currentTenant;
        _eapiAppService = eapiAppService;
        _subOrderRepository = subOrderRepository;
        _wireServiceOrderAdditionalDataRepository = wireServiceOrderAdditionalDataRepository;
    }

    public async Task SendWireServiceOrderAsync(
        WireServiceSetup wireServiceSetup,
        Order order,
        SubOrder subOrder,
        Recipient recipient,
        WireServiceOrderAdditionalData wireServiceOrderAdditionalData
    )
    {
        var wireService = wireServiceOrderAdditionalData.WireService;
        if (!ValidateWireServiceSetup(wireServiceSetup, wireService))
        {
            return;
        }

        switch (wireService)
        {
            case WireService.Bloomnet:
                await SendBloomNetOrderAsync(
                    wireServiceSetup,
                    order,
                    subOrder,
                    recipient,
                    wireServiceOrderAdditionalData
                );
                break;
            case WireService.Teleflora:
                await SendTelefloraOrderAsync(
                    wireServiceSetup,
                    order,
                    subOrder,
                    recipient,
                    wireServiceOrderAdditionalData
                );
                break;
            case WireService.MasDirect:
                await SendMasDirectOderAsync(
                    wireServiceSetup,
                    order,
                    subOrder,
                    recipient,
                    wireServiceOrderAdditionalData
                );
                break;
            case WireService.FSN:
                await SendFSNOrderAsync(
                    wireServiceSetup.AccountToken!,
                    order,
                    subOrder,
                    recipient,
                    wireServiceOrderAdditionalData
                );
                break;
            case WireService.FTD:
                await SendFTDOrderAsync(
                    wireServiceSetup,
                    order,
                    subOrder,
                    recipient,
                    wireServiceOrderAdditionalData
                );
                break;
        }
    }

    private bool ValidateWireServiceSetup(
        WireServiceSetup wireServiceSetup,
        WireService wireService
    )
    {
        if (wireService == WireService.FTD)
        {
            if (
                string.IsNullOrEmpty(wireServiceSetup.Username)
                || string.IsNullOrEmpty(wireServiceSetup.Password)
                || string.IsNullOrEmpty(wireServiceSetup.MemberCode)
            )
            {
                LogErrorMessage();
                return false;
            }
            return true;
        }

        if (wireService == WireService.FSN)
        {
            if (string.IsNullOrEmpty(wireServiceSetup.AccountToken))
            {
                LogErrorMessage();
                return false;
            }
            return true;
        }

        if (
            string.IsNullOrEmpty(wireServiceSetup.Username)
            || string.IsNullOrEmpty(wireServiceSetup.Password)
            || string.IsNullOrEmpty(wireServiceSetup.ShopCode)
        )
        {
            LogErrorMessage();
            return false;
        }
        return true;

        void LogErrorMessage()
        {
            Logger.LogError(
                $"{wireService} wire service setup isn't configured for the tenantId: {_currentTenant.Id}, "
                    + $"tenantName: {_currentTenant.Name}"
            );
        }
    }

    private async Task SendBloomNetOrderAsync(
        WireServiceSetup wireServiceSetup,
        Order order,
        SubOrder subOrder,
        Recipient recipient,
        WireServiceOrderAdditionalData wireServiceOrderAdditionalData
    )
    {
        var deliveryDetail = subOrder.DeliveryDetail;
        var security = new BloomNet.RequestDto.Security(
            wireServiceSetup.Username,
            wireServiceSetup.Password,
            wireServiceSetup.ShopCode!
        );

        var recipientCountry = await _countryAppService.GetAsync(recipient.CountryId);
        var recipientStateProvince = await _stateProvinceAppService.GetAsync(
            recipient.StateProvinceId
        );
        var occasionCode = MapBloomNetOccasionCode(subOrder.OccasionCode);
        var identifier = new Identifiers(
            new GeneralIdentifiers { ExternalShopOrderNumber = subOrder.SubOrderNumber.ToString() }
        );

        var messageOrder = new MessageOrder(
            sendingShopCode: wireServiceSetup.ShopCode!,
            receivingShopCode: wireServiceOrderAdditionalData.ReceiverShop!.ShopCode,
            fulfillingShopCode: wireServiceOrderAdditionalData.ReceiverShop.ShopCode,
            identifiers: identifier,
            messageCreateTimestamp: subOrder.CreationTime.ToString("yyyyMMddHHmmss")
        )
        {
            Recipient = new BloomNet.RequestDto.Recipient
            {
                RecipientFirstName = recipient.FirstName,
                RecipientLastName = recipient.LastName,
                RecipientAddress1 = recipient.Address1,
                RecipientAddress2 = recipient.Address2,
                RecipientPhoneNumber = recipient.PhoneNumber ?? string.Empty,
                RecipientZipCode = recipient.ZipCode,
                RecipientCity = recipient.City,
                RecipientState = recipientStateProvince.Abbreviation,
                RecipientCountryCode = recipientCountry.TwoLetterIsoCode,
            },
            DeliveryDetails = new DeliveryDetails(
                deliveryDate: deliveryDetail!.DeliveryToDate,
                specialInstruction: deliveryDetail.SpecialInstruction ?? string.Empty
            ),
            OrderDetails = new OrderDetails(
                orderNumber: subOrder.SubOrderNumber.ToString(),
                occasionCode: (int)occasionCode,
                totalCostOfMerchandise: subOrder.SubTotal,
                orderProductsInfo:
                [
                    new OrderProductInfoDetails(
                        unit: subOrder.Qty,
                        costOfSingleProduct: subOrder.UnitPrice,
                        productCode: new string('0', 3),
                        productDescription: subOrder.OrderDetails ?? string.Empty
                    ),
                ],
                orderCardMessage: subOrder.CardMsg
            ),
            WireServiceCode = BloomNetDefaults.ServiceCode,
        };

        var data = new ForeignSystemInterface(
            security,
            new MessagesOnOrder { MessageOrders = [messageOrder] }
        );

        try
        {
            var response = await _bloomNetApiService.SendRequestAsync(data);
            var messageResponse = response.MessagesOnOrder.FirstOrDefault();
            var ackResponse = messageResponse?.MessageAcknowledgmentResponses?.FirstOrDefault();
            if (
                ackResponse != null
                && (
                    response.Errors == null
                    || response.Errors.Count == 0
                    || ackResponse is { Errors: null }
                    || !ackResponse.Errors.Any()
                )
            )
            {
                var generalIdentifiers = ackResponse.Identifiers.GeneralIdentifiers;

                order.OrderStatus = OrderStatus.Complete;

                subOrder.WireOrderId = generalIdentifiers.BmtOrderNumber;

                wireServiceOrderAdditionalData.BloomNetBmtOrderNumber =
                    generalIdentifiers.BmtOrderNumber;
                wireServiceOrderAdditionalData.BloomNetBmtSeqNumberOfOrder =
                    generalIdentifiers.BmtSeqNumberOfOrder;
                wireServiceOrderAdditionalData.BloomNetInWireSequenceNo =
                    generalIdentifiers.InWireSequenceNo;
                wireServiceOrderAdditionalData.BloomNetBmtSeqNumberOfMessage =
                    generalIdentifiers.BmtSeqNumberOfMessage;

                await _orderRepository.UpdateAsync(order);
                await _subOrderRepository.UpdateAsync(subOrder);
                await _wireServiceOrderAdditionalDataRepository.UpdateAsync(
                    wireServiceOrderAdditionalData
                );
            }
            else
            {
                await UpdateSubOrderRetryNumberAsync(subOrder);

                Logger.LogError(
                    "Bloomnet: Getting error response  while sending order."
                        + string.Join(", ", ackResponse?.Errors?.Select(e => e.ErrorMessage) ?? [])
                );
            }
        }
        catch (Exception e)
        {
            await UpdateSubOrderRetryNumberAsync(subOrder);

            Logger.LogError(e, "Bloomnet: something went wrong while performing sending order");
        }
    }

    private async Task SendTelefloraOrderAsync(
        WireServiceSetup wireServiceSetup,
        Order order,
        SubOrder subOrder,
        Recipient recipient,
        WireServiceOrderAdditionalData wireServiceOrderAdditionalData
    )
    {
        const int phoneNumberPreference = 1;
        var deliveryDetail = subOrder.DeliveryDetail;
        var username = wireServiceSetup.Username;
        var password = wireServiceSetup.Password;
        var orderId = subOrder.Id;
        var dateTime = DateTime.UtcNow;
        var country = await _countryAppService.GetAsync(recipient.CountryId);
        var stateProvince = await _stateProvinceAppService.GetAsync(recipient.StateProvinceId);

        var header = new TFETransactionHeader
        {
            ReceiverPSC = wireServiceOrderAdditionalData.ReceiverShop!.ShopCode,
            ReceiverVSC = wireServiceOrderAdditionalData.ReceiverShop.ShopCode,
            SenderPSC = username,
            SenderVSC = username,
            SenderSequenceNumber = subOrder.SubOrderNumber.ToString(),
        };
        var occasionCode = MapTelefloraOccasionCode(subOrder.OccasionCode);
        var senderStore = wireServiceOrderAdditionalData.Store!;
        var senderStateProvince = await _stateProvinceAppService.GetAsync(senderStore.ProvinceId);

        var body = new OrderRequest
        {
            OccassionCode = occasionCode,
            Confirmation = wireServiceSetup.ConfirmationReq ?? false ? "Y" : "N",
            AutoForward = wireServiceSetup.AutoForward ?? false ? "Y" : "Z",
            Operator = TelefloraDefaults.Operator,
            Recipient = new Teleflora.Requests.Recipient
            {
                FirstName = recipient.FirstName,
                LastName = recipient.LastName,
                AddressLines =
                [
                    new AddressLine { Line = 1, Address = recipient.Address1 },
                    new AddressLine { Line = 2, Address = recipient.Address2 ?? string.Empty },
                ],
                City = recipient.City,
                PostalCode = recipient.ZipCode,
                Phones =
                [
                    new Phone
                    {
                        Preference = phoneNumberPreference,
                        Number = recipient.PhoneNumber ?? string.Empty,
                    },
                ],
                Email = recipient.Email ?? string.Empty,
                State = stateProvince.Abbreviation,
                Country = country.TwoLetterIsoCode,
            },
            Florist = new Florist
            {
                Name = senderStore.ContactName,
                City = senderStore.City,
                State = senderStateProvince.Abbreviation,
                Phones =
                [
                    new Phone { Preference = phoneNumberPreference, Number = senderStore.Phone },
                ],
            },
            Products =
            [
                new Product
                {
                    Index = 1,
                    DescriptionLines =
                    [
                        new DescriptionLine
                        {
                            Sort = 1,
                            Description = subOrder.OrderDetails ?? string.Empty,
                        },
                    ],
                },
            ],
            Instructions =
            [
                new Instruction { Line = 1, Message = subOrder.SpecialInstruction ?? string.Empty },
            ],
            CardMessages =
            [
                new CardMessage { Line = 1, Message = subOrder.CardMsg ?? string.Empty },
            ],
            Price = subOrder.SubTotal.ToString(CultureInfo.InvariantCulture),
            DeliveryDate = deliveryDetail?.DeliveryToDate.ToString("yyyyMMddHHmmss"),
            OrderDate = subOrder.CreationTime.ToString("yyyyMMddHHmmss"),
        };

        var envelope = new RequestEnvelope
        {
            RequestHeader = new RequestHeader
            {
                Action = TelefloraUrl.SendTransaction,
                MessageId = orderId,
                Security = new Teleflora.Requests.Security
                {
                    Timestamp = new Timestamp { TimestampId = orderId, Created = dateTime },
                    UsernameToken = new UsernameToken
                    {
                        TokenId = orderId,
                        Username = username,
                        Password = new Password { Value = password },
                        Created = dateTime,
                    },
                },
            },
            RequestBody = new RequestBody
            {
                SendTransaction = new SendTransaction
                {
                    IncomingEnvelope = new IncomingEnvelope
                    {
                        GuidId = orderId,
                        UserId = username,
                        Password = password,
                        TWSXMLVersion = TelefloraDefaults.TWSXMLVersion,
                        DatabaseVersion = TelefloraDefaults.SoftwareVersion,
                        CommsVendor = TelefloraDefaults.Vendor,
                        CommsSoftwareVersion = TelefloraDefaults.SoftwareVersion,
                        SoftwareVendor = TelefloraDefaults.Vendor,
                        SoftwareVersion = TelefloraDefaults.SoftwareVersion,
                        Transactions =
                        [
                            new Transaction
                            {
                                TransactionGuid = orderId,
                                TransactionType = TelefloraDefaults.OrderTransactionType,
                                LocalTime = dateTime.ToString("yyyyMMddHHmmss"),
                            },
                        ],
                    },
                },
            },
        };

        try
        {
            var response = await _telefloraApiService.SendTransactionRequestAsync(
                envelope: envelope,
                transactionHeaders: [header],
                transactionBodies: [body]
            );

            var overallResult = response!
                .Body
                .SendTransactionsResponse!
                .SendTransactionsResult
                .OverallResult;
            if (overallResult.Status)
            {
                var responseHeaderContent = response
                    .Body.SendTransactionsResponse.SendTransactionsResult.Transactions.FirstOrDefault()
                    ?.Header?.Content;
                var responseHeader = await XmlSerializer.DeserializeAsync<TFETransactionHeader>(
                    HttpUtility.HtmlEncode(responseHeaderContent!)
                );

                if (responseHeader is null)
                {
                    throw new Exception("Teleflora: Unable to deserialize the response header.");
                }
                order.OrderStatus = OrderStatus.Complete;

                wireServiceOrderAdditionalData.TelefloraSenderSequenceNumber =
                    subOrder.SubOrderNumber.ToString();

                await _orderRepository.UpdateAsync(order);
                await _wireServiceOrderAdditionalDataRepository.UpdateAsync(
                    wireServiceOrderAdditionalData
                );
            }
            else
            {
                await UpdateSubOrderRetryNumberAsync(subOrder);

                Logger.LogError(
                    "Teleflora: Getting error response  while sending the order."
                        + overallResult.Message
                );
            }
        }
        catch (Exception e)
        {
            await UpdateSubOrderRetryNumberAsync(subOrder);
            Logger.LogError(e, "Teleflora: something went wrong while performing sending order");
        }
    }

    private async Task SendFSNOrderAsync(
        string token,
        Order order,
        SubOrder subOrder,
        Recipient recipient,
        WireServiceOrderAdditionalData wireServiceOrderAdditionalData
    )
    {
        var deliveryDetail = subOrder.DeliveryDetail;
        var country = await _countryAppService.GetAsync(recipient.CountryId);
        var stateProvince = await _stateProvinceAppService.GetAsync(recipient.StateProvinceId);
        var occasionCode = MapFSNOccasionCode(subOrder.OccasionCode);

        var cardMessage = string.Join(
            Environment.NewLine,
            subOrder.Personalizations.Select(e => e.CardMessage)
        );
        var products = Enumerable
            .Repeat(
                new FSOrderProduct
                {
                    Name = subOrder.Product!.Name,
                    Description = subOrder.OrderDetails,
                    Price = subOrder.UnitPrice.ToString(CultureInfo.InvariantCulture),
                },
                subOrder.Qty
            )
            .ToList();

        var sendOrderDto = new SendOrderRequestDto
        {
            Token = token,
            OccasionCode = occasionCode,
            SendingFloristContact = wireServiceOrderAdditionalData.Store!.ContactName,
            DeliveryDate = deliveryDetail?.DeliveryToDate.ToString("yyyy-MM-dd"),
            RecipientFirstName = recipient.FirstName,
            RecipientLastName = recipient.LastName,
            DeliveryAddress1 = recipient.Address1,
            RecipientPhone = recipient.PhoneNumber,
            DeliveryCity = recipient.City,
            DeliveryZipCode = recipient.ZipCode,
            DeliveryState = stateProvince.Abbreviation,
            DeliveryCountry = country.TwoLetterIsoCode,
            Attention = recipient.Attention,
            DeliverySpecialInstruction =
                deliveryDetail?.SpecialInstruction ?? subOrder.SpecialInstruction,
            CardMessage = cardMessage,
            TotalOrderValue = subOrder.SubTotal.ToString(CultureInfo.InvariantCulture),
            Products = products,
            ReceivingFloristId = wireServiceOrderAdditionalData.ReceiverShop!.ShopCode,
        };

        try
        {
            var response = await _flowerShopNetworkAppService.SendOrderAsync(sendOrderDto);

            if (response.Exception is null || response.Exception?.Errors?.Count == 0)
            {
                order.OrderStatus = OrderStatus.Complete;

                subOrder.WireOrderId = response.Id;

                wireServiceOrderAdditionalData.FsnOrderId = response.Id;

                await _orderRepository.UpdateAsync(order);
                await _subOrderRepository.UpdateAsync(subOrder);
                await _wireServiceOrderAdditionalDataRepository.UpdateAsync(
                    wireServiceOrderAdditionalData
                );
            }
            else
            {
                await UpdateSubOrderRetryNumberAsync(subOrder);

                var errors = response.Exception?.Errors;
                Logger.LogError(
                    "FSN: Getting error response while sending the order."
                        + string.Join(", ", errors ?? [])
                );
            }
        }
        catch (Exception e)
        {
            subOrder.RetryNumber += 1;
            await _subOrderRepository.UpdateAsync(subOrder);

            Logger.LogError(e, "FSN: something went wrong while performing sending order");
        }
    }

    private async Task SendMasDirectOderAsync(
        WireServiceSetup wireServiceSetup,
        Order order,
        SubOrder subOrder,
        Recipient recipient,
        WireServiceOrderAdditionalData wireServiceOrderAdditionalData
    )
    {
        var deliveryDetail = subOrder.DeliveryDetail;
        var residenceType = MapLocationTypeToResidenceType(recipient.LocationType);
        var country = await _countryAppService.GetAsync(recipient.CountryId);
        var stateProvince = await _stateProvinceAppService.GetAsync(recipient.StateProvinceId);
        var paymentHistories = await _paymentHistoryAppService.GetPaymentHistoriesByOrderIdAsync(
            order.Id
        );

        var orderMessage = new OrderMessage
        {
            MessageType = MasDirect.MessageType.InternetOrder,
            MessageText = subOrder.SpecialInstruction ?? string.Empty,
            SenderMdNumber = wireServiceSetup.ShopCode!,
            ReceivingWireServiceId = wireServiceOrderAdditionalData.ReceiverShop!.ShopCode,
            FulfillerMdNumber = wireServiceOrderAdditionalData.ReceiverShop!.ShopCode,
            Location = deliveryDetail?.SpecialInstruction ?? string.Empty,
            OrderItems =
            [
                new OrderItem
                {
                    ItemCode = subOrder.Product?.ProductCode ?? string.Empty,
                    ItemName = subOrder.Product?.Name ?? string.Empty,
                    ItemDescription = subOrder.OrderDetails ?? string.Empty,
                    ItemCost = (subOrder.UnitPrice * subOrder.Qty).ToString(
                        CultureInfo.InvariantCulture
                    ),
                    Quantity = subOrder.Qty.ToString(),
                    DiscountAmount = subOrder.DiscountAmount.ToString(CultureInfo.InvariantCulture),
                },
            ],
            RecipientDetail = new RecipientDetail
            {
                RecipientFirstName = recipient.FirstName,
                RecipientLastName = recipient.LastName,
                ResidenceType = residenceType,
                RecipientAttention = recipient.Attention ?? string.Empty,
                RecipientEmail = recipient.Email,
                RecipientPhone = recipient.PhoneNumber,
                RecipientAddress = recipient.Address1,
                RecipientAddress2 = recipient.Address2,
                RecipientCity = recipient.City,
                RecipientZip = recipient.ZipCode,
                RecipientState = stateProvince.Abbreviation,
                RecipientCountry = country.TwoLetterIsoCode,
                OccasionCode = (MasDirect.OccasionCode)subOrder.OccasionCode,
                DeliveryDate =
                    deliveryDetail?.DeliveryFromDate.ToString("MM/dd/yyyy") ?? string.Empty,
                DeliveryEndDate =
                    deliveryDetail?.DeliveryToDate.ToString("MM/dd/yyyy") ?? string.Empty,
                CardMessage = subOrder.CardMsg,
            },
            TaxAmount = subOrder.SalesTax.ToString(CultureInfo.InvariantCulture),
            TotalAmount = subOrder.SubTotal.ToString(CultureInfo.InvariantCulture),
            DeliveryCharge = order.DeliveryTotal.ToString(CultureInfo.InvariantCulture),
            Payments =
            [
                .. paymentHistories.Select(e => new MasDirect.Payment
                {
                    PaymentType = e.PaymentMethod switch
                    {
                        PaymentMethod.Card => PaymentType.CreditCard,
                        PaymentMethod.Cash => PaymentType.Cash,
                        PaymentMethod.GiftCard => PaymentType.GiftCard,
                        PaymentMethod.HouseAccount => PaymentType.HouseAccount,
                        PaymentMethod.Check => PaymentType.ElectronicCheck,
                        _ => PaymentType.Cash,
                    },
                    PaymentAmount = e.AmountCharged.ToString(CultureInfo.InvariantCulture),
                    GiftCardNumber = e.GiftCardNumber,
                    TransactionId = e.TransactionId,
                }),
            ],
        };

        try
        {
            var response = await _masDirectAppService.PostOrderMessageAsync(
                orderMessage,
                new SecurityRequestDto
                {
                    Username = wireServiceSetup.Username,
                    Password = wireServiceSetup.Password,
                    MasDirectId = wireServiceSetup.ShopCode!,
                }
            );

            order.OrderStatus = OrderStatus.Complete;
            subOrder.WireOrderId = response.MessageNumber.ToString();

            wireServiceOrderAdditionalData.MasOrderNumber = response.MessageNumber.ToString();
            wireServiceOrderAdditionalData.MasMessageId = response.ControlNumber.ToString();

            await _orderRepository.UpdateAsync(order);
            await _subOrderRepository.UpdateAsync(subOrder);
            await _wireServiceOrderAdditionalDataRepository.UpdateAsync(
                wireServiceOrderAdditionalData
            );
        }
        catch (Exception e)
        {
            await UpdateSubOrderRetryNumberAsync(subOrder);
            Logger.LogError(e, "MAS Direct: something went wrong while performing sending order");
        }
    }

    private async Task SendFTDOrderAsync(
        WireServiceSetup wireServiceSetup,
        Order order,
        SubOrder subOrder,
        Recipient recipient,
        WireServiceOrderAdditionalData wireServiceOrderAdditionalData
    )
    {
        var country = await _countryAppService.GetAsync(recipient.CountryId);
        var stateProvince = await _stateProvinceAppService.GetAsync(recipient.StateProvinceId);

        var orderMessage = new orderMessage
        {
            receivingMemberCode = wireServiceOrderAdditionalData.ReceiverShop!.ShopCode,
            service = service.FTD,
            cardMessage = subOrder.CardMsg,
            deliveryDate = subOrder.DeliveryDetail!.DeliveryToDate,
            deliveryDetails = subOrder.DeliveryDetail.SpecialInstruction,
            firstChoiceProductCode = new string('0', 3),
            firstChoiceProductDescription = subOrder.OrderDetails,
            occasionCode = MapFTDOccasionCode(subOrder.OccasionCode),
            price = subOrder.SubTotal,
            recipientName = recipient.FirstName + " " + recipient.LastName,
            recipientStreetAddress = recipient.Address1,
            recipientPostalCode = recipient.ZipCode,
            recipientPhoneNumber = recipient.PhoneNumber,
            recipientCity = recipient.City,
            recipientStateCode = stateProvince.Abbreviation,
            recipientCountryCode = country.ThreeLetterIsoCode,
            allowAutoForward = wireServiceSetup.AutoForward ?? false,
        };

        try
        {
            if (string.IsNullOrEmpty(wireServiceSetup.MemberCode))
            {
                throw new Exception("FTD: Main member code not found.");
            }

            var response = await _eapiAppService.SendPostMessageAsync(
                wireServiceSetup.Username,
                wireServiceSetup.Password,
                wireServiceSetup.MemberCode,
                orderMessage
            );

            if (response.responseCode.code == FtdDefaults.VerifiedResponse)
            {
                var erosMessage = response.processedErosMessage;

                order.OrderStatus = OrderStatus.Complete;

                subOrder.WireOrderId = erosMessage.messageId.ToString();

                wireServiceOrderAdditionalData.FtdOrderSequenceNumber =
                    erosMessage.orderSequenceNumber;
                wireServiceOrderAdditionalData.FtdReferenceNumber = erosMessage.referenceNumber;
                wireServiceOrderAdditionalData.FtdTransmissionId = erosMessage.transmissionId;
                wireServiceOrderAdditionalData.FtdAdminSequenceNumber =
                    erosMessage.adminSequenceNumber;

                await _orderRepository.UpdateAsync(order);
                await _subOrderRepository.UpdateAsync(subOrder);
                await _wireServiceOrderAdditionalDataRepository.UpdateAsync(
                    wireServiceOrderAdditionalData
                );
            }
            else
            {
                await UpdateSubOrderRetryNumberAsync(subOrder);
            }
        }
        catch (Exception e)
        {
            await UpdateSubOrderRetryNumberAsync(subOrder);
            Logger.LogError(e, "FTD: Something went wrong while performing sending order");
        }
    }

    private BloomNet.OccasionCode MapBloomNetOccasionCode(OccasionCode occasionCode)
    {
        return occasionCode switch
        {
            OccasionCode.Funeral => BloomNet.OccasionCode.Funeral,
            OccasionCode.GetWell => BloomNet.OccasionCode.GetWell,
            OccasionCode.Birthday => BloomNet.OccasionCode.Birthday,
            OccasionCode.Business => BloomNet.OccasionCode.BusinessGift,
            OccasionCode.Holiday => BloomNet.OccasionCode.Holiday,
            OccasionCode.NewBaby => BloomNet.OccasionCode.Maternity,
            OccasionCode.Anniversary => BloomNet.OccasionCode.Anniversary,
            _ => BloomNet.OccasionCode.Others,
        };
    }

    private Teleflora.OccasionCode MapTelefloraOccasionCode(OccasionCode occasionCode)
    {
        return occasionCode switch
        {
            OccasionCode.Birthday => Teleflora.OccasionCode.Birthday,
            OccasionCode.Holiday => Teleflora.OccasionCode.Holiday,
            OccasionCode.Anniversary => Teleflora.OccasionCode.Anniversary,
            OccasionCode.Business => Teleflora.OccasionCode.Business,
            OccasionCode.NewBaby => Teleflora.OccasionCode.NewBaby,
            OccasionCode.GetWell => Teleflora.OccasionCode.Hospital,
            OccasionCode.Funeral => Teleflora.OccasionCode.Funeral,
            _ => Teleflora.OccasionCode.Other,
        };
    }

    private occasionCode MapFTDOccasionCode(OccasionCode occasionCode)
    {
        return occasionCode switch
        {
            OccasionCode.Funeral => EAPIMessageService.occasionCode.FUNERAL,
            OccasionCode.GetWell => EAPIMessageService.occasionCode.GET_WELL,
            OccasionCode.Birthday => EAPIMessageService.occasionCode.BIRTHDAY,
            OccasionCode.Business => EAPIMessageService.occasionCode.BUSINESS,
            OccasionCode.Holiday => EAPIMessageService.occasionCode.HOLIDAY,
            OccasionCode.NewBaby => EAPIMessageService.occasionCode.MATERNITY,
            OccasionCode.Anniversary => EAPIMessageService.occasionCode.ANNIVERSARY,
            _ => EAPIMessageService.occasionCode.OTHER,
        };
    }

    private FlowerShopNetwork.OccasionCode MapFSNOccasionCode(OccasionCode occasionCode)
    {
        return occasionCode switch
        {
            OccasionCode.Anniversary => FlowerShopNetwork.OccasionCode.Anniversary,
            OccasionCode.Birthday => FlowerShopNetwork.OccasionCode.Birthday,
            OccasionCode.GetWell => FlowerShopNetwork.OccasionCode.Hospital,
            OccasionCode.Funeral => FlowerShopNetwork.OccasionCode.Funeral,
            _ => FlowerShopNetwork.OccasionCode.Other,
        };
    }

    private ResidenceType MapLocationTypeToResidenceType(LocationType locationType)
    {
        return locationType switch
        {
            LocationType.Appartment => ResidenceType.Apartment,
            LocationType.Business => ResidenceType.Business,
            LocationType.Church => ResidenceType.Church,
            LocationType.FuneralHome => ResidenceType.FuneralHome,
            LocationType.Home => ResidenceType.Home,
            LocationType.Hospital => ResidenceType.Hospital,
            LocationType.Hotel => ResidenceType.Hotel,
            LocationType.InternationalCity => ResidenceType.InternationalCity,
            LocationType.ReceptionHall => ResidenceType.ReceptionHall,
            LocationType.School => ResidenceType.School,
            LocationType.WillPickUp => ResidenceType.PickUpOrWillCall,
            _ => ResidenceType.Other,
        };
    }

    private async Task UpdateSubOrderRetryNumberAsync(SubOrder subOrder)
    {
        subOrder.RetryNumber += 1;
        await _subOrderRepository.UpdateAsync(subOrder);
    }
}
