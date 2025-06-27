using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using MAS.FloraFire.ClientPortal.Common;
using MAS.FloraFire.ClientPortal.Countries;
using MAS.FloraFire.ClientPortal.Defaults;
using MAS.FloraFire.ClientPortal.Deliveries;
using MAS.FloraFire.ClientPortal.Exceptions;
using MAS.FloraFire.ClientPortal.Orders;
using MAS.FloraFire.ClientPortal.Recipients;
using MAS.FloraFire.ClientPortal.Shops;
using MAS.FloraFire.ClientPortal.StateProvinces;
using MAS.FloraFire.ClientPortal.Stores;
using MAS.FloraFire.ClientPortal.StoreSpecificSettings;
using MAS.FloraFire.ClientPortal.StoreSpecificSettings.WireServices;
using MAS.FloraFire.ClientPortal.Utils;
using MAS.FloraFire.ClientPortal.WireServices.Common;
using MAS.FloraFire.ClientPortal.WireServices.Teleflora.Requests;
using MAS.FloraFire.ClientPortal.WireServices.Teleflora.Responses;
using MAS.FloraFire.ClientPortal.WireServices.WireServiceMessages;
using Quartz;
using Volo.Abp.BackgroundWorkers.Quartz;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.SettingManagement;

namespace MAS.FloraFire.ClientPortal.WireServices.Teleflora;

public class TelefloraWireServiceOrderSyncWorker : QuartzBackgroundWorkerBase
{
    private readonly ITelefloraApiService _telefloraApiService;
    private readonly IWireServiceSetupAppService _wireServiceSetupAppService;
    private readonly IWireServiceSyncOrderService _wireServiceSyncOrderService;
    private readonly WireServiceAllocationSettingAppService _wireServiceAllocationSettingAppService;
    private readonly IStateProvinceAppService _stateProvinceAppService;
    private readonly ICountryAppService _countryAppService;
    private readonly IRepository<WireServiceMessage> _wireServiceMessageRepository;
    private readonly ISettingManager _settingManager;
    private readonly IStoreAppService _storeAppService;
    private readonly IRepository<Shop> _shopRepository;

    public TelefloraWireServiceOrderSyncWorker(
        ITelefloraApiService telefloraApiService,
        IWireServiceSetupAppService wireServiceSetupAppService,
        IWireServiceSyncOrderService wireServiceSyncOrderService,
        WireServiceAllocationSettingAppService wireServiceAllocationSettingAppService,
        IStateProvinceAppService stateProvinceAppService,
        ICountryAppService countryAppService,
        IRepository<WireServiceMessage> wireServiceMessageRepository,
        ISettingManager settingManager,
        IStoreAppService storeAppService,
        IRepository<Shop> shopRepository
    )
    {
        _telefloraApiService = telefloraApiService;
        _wireServiceSetupAppService = wireServiceSetupAppService;
        _wireServiceSyncOrderService = wireServiceSyncOrderService;
        _wireServiceAllocationSettingAppService = wireServiceAllocationSettingAppService;
        _stateProvinceAppService = stateProvinceAppService;
        _countryAppService = countryAppService;
        _wireServiceMessageRepository = wireServiceMessageRepository;
        _settingManager = settingManager;
        _storeAppService = storeAppService;
        _shopRepository = shopRepository;

        JobDetail = JobBuilder
            .Create<TelefloraWireServiceOrderSyncWorker>()
            .WithIdentity(
                nameof(TelefloraWireServiceOrderSyncWorker),
                SchedulerDefaults.JobGroupDefaultValue
            )
            .Build();

        Trigger = TriggerBuilder
            .Create()
            .WithIdentity(
                nameof(TelefloraWireServiceOrderSyncWorker),
                SchedulerDefaults.JobGroupDefaultValue
            )
            .WithSimpleSchedule(s =>
                s.WithIntervalInMinutes(OrderSyncDefaults.TeleflroraWireServiceOrderSyncInterval)
                    .RepeatForever()
                    .WithMisfireHandlingInstructionIgnoreMisfires()
            )
            .Build();
    }

    public override async Task Execute(IJobExecutionContext context)
    {
        await _wireServiceSyncOrderService.PerformOrderSyncAsync(
            nameof(TelefloraWireServiceOrderSyncWorker),
            async () =>
            {
                var wireServiceOrderDto = await GetAndMapOrderAsync();
                return wireServiceOrderDto;
            }
        );
    }

    private async Task<WireServiceOrderDto?> GetAndMapOrderAsync()
    {
        try
        {
            var stores = (await _storeAppService.GetStoreLookupAsync()).Items;

            var allocations =
                await _wireServiceAllocationSettingAppService.GetWireServiceAllocationSettingDtosByWireServiceAsync(
                    WireService.Teleflora
                );

            var wireServiceSetups =
                await _wireServiceSetupAppService.GetWireServiceSetupDtosByWireServiceAsync(
                    WireService.Teleflora
                );
            var allocationStoreMap = allocations.ToImmutableDictionary(e => e.StoreId, e => e);
            var wireServiceSetupStoreMap = wireServiceSetups.ToImmutableDictionary(
                e => e.StoreId,
                e => e
            );

            List<RecipientDto> recipientDtos = [];
            List<OrderDto> orderDtos = [];
            List<DeliveryDetailsDto> deliveryDetailsDtos = [];
            Dictionary<OrderDto, List<SubOrderDto>> orderSubOrderMap = [];
            List<WireServiceSenderDto> wireServiceSenderDtos = [];
            List<WireServiceOrderAdditionalDataDto> wireServiceOrderAdditionalDataDtos = [];

            foreach (var store in stores)
            {
                _ = allocationStoreMap.TryGetValue(store.Id, out var allocation);
                if (allocation is { Quota: <= 0 })
                {
                    continue;
                }

                _ = wireServiceSetupStoreMap.TryGetValue(store.Id, out var wireServiceSetup);
                if (
                    wireServiceSetup is null
                    || string.IsNullOrEmpty(wireServiceSetup.Username)
                    || string.IsNullOrEmpty(wireServiceSetup.Password)
                )
                {
                    throw new TelefloraException("Username or Password Not found for the tenant.");
                }

                var requestEnvelope = BuildRequestEnvelope(wireServiceSetup);
                var response = await _telefloraApiService.SendReceiveTransactionAsync(
                    requestEnvelope
                );
                var transactions = response
                    ?.Body
                    .ReceiveTransactionsResponse
                    ?.ReceiveTransactionsResult
                    .Transactions;

                if (transactions is null || transactions.Count == 0)
                {
                    continue;
                }

                _ = decimal.TryParse(
                    await _settingManager.GetOrNullForCurrentTenantAsync(
                        Settings.CorporateSettings.MinOrderAmount
                    ),
                    out var minOrderAmount
                );

                var blockedShopCodes = await GetBlockedShopCodesAsync();

                foreach (var transaction in transactions)
                {
                    var headerContent = transaction.Header?.Content;
                    var bodyContent = transaction.Body?.Content;

                    if (string.IsNullOrEmpty(headerContent) || string.IsNullOrEmpty(bodyContent))
                    {
                        continue;
                    }

                    var header = await XmlSerializer.DeserializeAsync<TFETransactionHeader>(
                        HttpUtility.HtmlDecode(headerContent)
                    );
                    var orderRequest = await XmlSerializer.DeserializeAsync<OrderRequest>(
                        HttpUtility.HtmlDecode(bodyContent)
                    );

                    if (header is null || orderRequest is null)
                    {
                        continue;
                    }

                    _ = decimal.TryParse(orderRequest.Price, out var price);
                    if (
                        minOrderAmount > price
                        || (
                            blockedShopCodes.Contains(header.SenderPSC)
                            || blockedShopCodes.Contains(header.SenderVSC)
                        )
                    )
                    {
                        await SendOrderRejectMessageAsync(
                            storeId: store.Id,
                            requestEnvelope: requestEnvelope,
                            transactionResponse: transaction
                        );
                        continue;
                    }

                    await MapTransactionAsync(
                        store.Id,
                        transaction,
                        recipientDtos,
                        orderDtos,
                        deliveryDetailsDtos,
                        orderSubOrderMap,
                        wireServiceSenderDtos,
                        wireServiceOrderAdditionalDataDtos
                    );
                }
            }

            return new WireServiceOrderDto
            {
                OrderDtos = orderDtos,
                WireServiceSenderDtos = wireServiceSenderDtos,
                RecipientDtos = recipientDtos,
                DeliveryDetailsDtos = deliveryDetailsDtos,
                OrderSubOrderMap = orderSubOrderMap,
                WireServiceOrderAdditionalDataDtos = wireServiceOrderAdditionalDataDtos,
            };
        }
        catch (Exception e)
        {
            throw new TelefloraException("Something went wrong while getting orders.", e);
        }
    }

    private RequestEnvelope BuildRequestEnvelope(WireServiceSetupDto wireServiceSetup)
    {
        return new RequestEnvelope
        {
            RequestHeader = new RequestHeader
            {
                Action = TelefloraUrl.ReceiveTransaction,
                MessageId = Guid.NewGuid(),
                Security = new Security
                {
                    Timestamp = new Timestamp
                    {
                        TimestampId = Guid.NewGuid(),
                        Created = DateTime.UtcNow,
                    },
                    UsernameToken = new UsernameToken
                    {
                        TokenId = Guid.NewGuid(),
                        Username = wireServiceSetup.Username!,
                        Created = DateTime.UtcNow,
                        Password = new Password { Value = wireServiceSetup.Password! },
                    },
                },
            },
            RequestBody = new RequestBody
            {
                ReceiveTransaction = new ReceiveTransaction
                {
                    IncomingEnvelope = new IncomingEnvelope
                    {
                        GuidId = Guid.NewGuid(),
                        UserId = wireServiceSetup.Username!,
                        Password = wireServiceSetup.Password!,
                        DatabaseVersion = "01.00",
                        CommsVendor = "MAS_DIRECT",
                        CommsSoftwareVersion = "01.00",
                        SoftwareVendor = "MAS_DIRECT",
                        SoftwareVersion = "01.00",
                    },
                },
            },
        };
    }

    private async Task MapTransactionAsync(
        Guid currentStoreId,
        TransactionResponse transaction,
        List<RecipientDto> recipientDtos,
        List<OrderDto> orderDtos,
        List<DeliveryDetailsDto> deliveryDetailsDtos,
        Dictionary<OrderDto, List<SubOrderDto>> orderSubOrderMap,
        List<WireServiceSenderDto> wireServiceSenderDtos,
        List<WireServiceOrderAdditionalDataDto> wireServiceOrderAdditionalDataDtos
    )
    {
        var responseBody = transaction.Body;
        var xmlContent = responseBody?.Content;
        var orderRequest = await XmlSerializer.DeserializeAsync<OrderRequest>(xmlContent!);
        var header = await XmlSerializer.DeserializeAsync<TFETransactionHeader>(
            transaction.Header?.Content!
        );

        var orderRecipient = orderRequest!.Recipient;
        var country = await _countryAppService.FromCountryCode("US");
        var stateProvince = await _stateProvinceAppService.GetStateProvinceByAbbreviationAsync(
            orderRecipient.State,
            country.Id
        );

        var recipientDto = new RecipientDto
        {
            FirstName = orderRecipient.FirstName,
            LastName = orderRecipient.LastName,
            Address1 = string.Join(", ", orderRecipient.AddressLines.Select(e => e.Address)),
            City = orderRecipient.City,
            CountryId = country.Id,
            StateProvinceId = stateProvince.Id,
            ZipCode = orderRecipient.PostalCode,
            PhoneNumber = string.Join(
                ", ",
                orderRequest.Recipient.Phones.OrderBy(e => e.Preference).Select(e => e.Number)
            ),
            LocationType = LocationType.Other,
        };
        recipientDtos.Add(recipientDto);

        var florist = orderRequest.Florist;
        var wireServiceSenderDto = new WireServiceSenderDto
        {
            WireServiceType = WireService.Teleflora,
            Name = florist.Name,
            City = florist.City,
            State = florist.State,
            PhoneNumber = string.Join(
                ", ",
                florist.Phones.OrderBy(e => e.Preference).Select(e => e.Number)
            ),
        };
        wireServiceSenderDtos.Add(wireServiceSenderDto);

        _ = decimal.TryParse(orderRequest.Price, out var orderTotal);
        var orderDto = new OrderDto
        {
            EmployeeId = string.Empty,
            OrderTotal = orderTotal,
            CurrentStoreId = currentStoreId,
            OrderType = OrderType.WI,
            OrderStatus = OrderStatus.InProgress,
            DeliveryStatus = OrderDeliveryStatus.ToBeDelivered,
            PaymentStatus = PaymentStatus.Paid,
        };
        orderDtos.Add(orderDto);

        List<SubOrderDto> subOrderDtos = [];
        foreach (var product in orderRequest.Products)
        {
            var subOrder = new SubOrderDto
            {
                StoreId = currentStoreId,
                ProductId = Guid.Empty,
                CardMsg = string.Join(
                    "\n",
                    orderRequest.CardMessages.OrderBy(e => e.Line).Select(e => e.Message)
                ),
                Qty = 1,
                OrderDetails = string.Join(
                    ", ",
                    product.DescriptionLines.OrderBy(e => e.Sort).Select(e => e.Description)
                ),
                SpecialInstruction = string.Join(
                    "\n",
                    orderRequest.Instructions.OrderBy(e => e.Line).Select(e => e.Message)
                ),
            };
            subOrderDtos.Add(subOrder);
        }
        orderSubOrderMap.Add(orderDto, subOrderDtos);

        _ = DateTime.TryParse(orderRequest.DeliveryDate, out var deliveryDate);
        var deliveryDetailsDto = new DeliveryDetailsDto
        {
            DeliveryToDate = deliveryDate,
            DeliveryType = DeliveryType.WireOut,
        };
        deliveryDetailsDtos.Add(deliveryDetailsDto);

        var wireServiceOrderAdditionalDataDto = new WireServiceOrderAdditionalDataDto
        {
            WireService = WireService.Teleflora,
            StoreId = currentStoreId,
            WireServiceOrderStatus = WireServiceOrderStatus.Pending,
            TelefloraTransactionId = header?.Tid,
            TelefloraOperator = orderRequest?.Operator,
            TelefloraReceiverSequenceNumber = header?.ReceiverSequenceNumber,
            TelefloraSenderSequenceNumber = header?.SenderSequenceNumber,
        };
        wireServiceOrderAdditionalDataDtos.Add(wireServiceOrderAdditionalDataDto);
    }

    private async Task SendOrderRejectMessageAsync(
        Guid storeId,
        RequestEnvelope requestEnvelope,
        TransactionResponse transactionResponse
    )
    {
        var messageText =
            (
                await _wireServiceMessageRepository.FindAsync(e =>
                    e.StoreId == storeId && e.MessageType == (int)TelefloraMessageType.RefuseOrder
                )
            )?.Message ?? string.Empty;

        var headerContent = transactionResponse.Header?.Content;
        var bodyContent = transactionResponse.Body?.Content;

        var transactionHeader = await XmlSerializer.DeserializeAsync<TFETransactionHeader>(
            headerContent!
        );
        var order = await XmlSerializer.DeserializeAsync<OrderRequest>(bodyContent!);

        var header = new TFETransactionHeader
        {
            ReceiverPSC = transactionHeader!.SenderPSC,
            ReceiverVSC = transactionHeader.SenderVSC,
            ReceiverSequenceNumber = transactionHeader.SenderSequenceNumber,
            SenderPSC = transactionHeader.ReceiverPSC,
            SenderVSC = transactionHeader.ReceiverVSC,
            SenderSequenceNumber = transactionHeader.ReceiverSequenceNumber,
        };

        var body = new RefusalRequest
        {
            OrigTId = transactionHeader.Tid,
            Operator = order!.Operator,
            Recipient = order.Recipient,
            DeliveryDate = order.DeliveryDate!,
            OrderDate = order.OrderDate!,
            MessageTexts = [new MessageText { Line = 1, Message = messageText }],
        };
        await _telefloraApiService.SendTransactionRequestAsync(requestEnvelope, [header], [body]);
    }

    private async Task<HashSet<string>> GetBlockedShopCodesAsync()
    {
        return (await _shopRepository.GetListAsync(e => e.IsBlocked && e.IsShopInTeleFlora))
            .Select(e => e.ShopCode)
            .ToHashSet();
    }
}
