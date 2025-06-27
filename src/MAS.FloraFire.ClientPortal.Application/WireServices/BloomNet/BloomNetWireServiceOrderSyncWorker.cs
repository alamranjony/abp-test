using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Threading.Tasks;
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
using MAS.FloraFire.ClientPortal.WireServices.BloomNet.RequestDto;
using MAS.FloraFire.ClientPortal.WireServices.Common;
using MAS.FloraFire.ClientPortal.WireServices.WireServiceMessages;
using Microsoft.Extensions.Logging;
using Quartz;
using Volo.Abp.BackgroundWorkers.Quartz;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.SettingManagement;
using Volo.Abp.Timing;

namespace MAS.FloraFire.ClientPortal.WireServices.BloomNet;

public class BloomNetWireServiceOrderSyncWorker : QuartzBackgroundWorkerBase
{
    private readonly IWireServiceSyncOrderService _wireServiceSyncOrderService;
    private readonly IStoreAppService _storeAppService;
    private readonly IWireServiceSetupAppService _wireServiceSetupAppService;
    private readonly WireServiceAllocationSettingAppService _wireServiceAllocationSettingAppService;
    private readonly IBloomNetApiService _bloomNetApiService;
    private readonly ICountryAppService _countryAppService;
    private readonly IStateProvinceAppService _stateProvinceAppService;
    private readonly ISettingManager _settingManager;
    private readonly IClock _clock;
    private readonly IRepository<WireServiceMessage> _wireServiceMessageRepository;
    private readonly IRepository<Shop> _shopRepository;

    public BloomNetWireServiceOrderSyncWorker(
        IWireServiceSyncOrderService wireServiceSyncOrderService,
        IStoreAppService storeAppService,
        IWireServiceSetupAppService wireServiceSetupAppService,
        WireServiceAllocationSettingAppService wireServiceAllocationSettingAppService,
        IBloomNetApiService bloomNetApiService,
        ICountryAppService countryAppService,
        IStateProvinceAppService stateProvinceAppService,
        ISettingManager settingManager,
        IClock clock,
        IRepository<WireServiceMessage> wireServiceMessageRepository,
        IRepository<Shop> shopRepository
    )
    {
        _wireServiceSyncOrderService = wireServiceSyncOrderService;
        _storeAppService = storeAppService;
        _wireServiceSetupAppService = wireServiceSetupAppService;
        _wireServiceAllocationSettingAppService = wireServiceAllocationSettingAppService;
        _bloomNetApiService = bloomNetApiService;
        _countryAppService = countryAppService;
        _stateProvinceAppService = stateProvinceAppService;
        _settingManager = settingManager;
        _clock = clock;
        _wireServiceMessageRepository = wireServiceMessageRepository;
        _shopRepository = shopRepository;

        JobDetail = JobBuilder
            .Create<BloomNetWireServiceOrderSyncWorker>()
            .WithIdentity(
                nameof(BloomNetWireServiceOrderSyncWorker),
                SchedulerDefaults.JobGroupDefaultValue
            )
            .Build();

        Trigger = TriggerBuilder
            .Create()
            .WithIdentity(
                nameof(BloomNetWireServiceOrderSyncWorker),
                SchedulerDefaults.JobGroupDefaultValue
            )
            .WithSimpleSchedule(s =>
                s.WithIntervalInMinutes(OrderSyncDefaults.BloomNetWireServiceOderSyncInterval)
                    .RepeatForever()
                    .WithMisfireHandlingInstructionIgnoreMisfires()
            )
            .Build();
    }

    public override async Task Execute(IJobExecutionContext context)
    {
        await _wireServiceSyncOrderService.PerformOrderSyncAsync(
            nameof(BloomNetWireServiceOrderSyncWorker),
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
                    WireService.Bloomnet
                );
            var wireServiceSetups =
                await _wireServiceSetupAppService.GetWireServiceSetupDtosByWireServiceAsync(
                    WireService.Bloomnet
                );

            var allocationStoreMap = allocations.ToImmutableDictionary(e => e.StoreId, e => e);
            var wireServiceSetupStoreMap = wireServiceSetups.ToImmutableDictionary(
                e => e.StoreId,
                e => e
            );
            _ = decimal.TryParse(
                await _settingManager.GetOrNullForCurrentTenantAsync(
                    Settings.CorporateSettings.MinOrderAmount
                ),
                out var minOrderAmount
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
                    || string.IsNullOrEmpty(wireServiceSetup.ShopCode)
                )
                {
                    Logger.LogError(
                        $"Bloomnet: Username, password, or shopCode not found for storeId: {store.Id}, storeCode: {store.StoreCode}"
                    );
                    continue;
                }

                var security = new Security(
                    wireServiceSetup.Username,
                    wireServiceSetup.Password,
                    wireServiceSetup.ShopCode
                );
                var data = new ForeignSystemInterfaceOutboundRequest(
                    security,
                    wireServiceSetup.ShopCode
                );
                var response = await _bloomNetApiService.ReceiveOrderAndMessageAsync(data);

                if (response.Errors is { Count: > 0 })
                {
                    var errorMessages = string.Join(
                        "\n",
                        response.Errors.Select(e => e.ErrorMessage)
                    );
                    Logger.LogError(
                        "Blooment: Got error response from Bloomnet while get new orders"
                            + errorMessages
                    );
                }

                var messageOnOrders = response.MessagesOnOrder;

                foreach (var messageOnOrder in messageOnOrders)
                {
                    var messageOrders = messageOnOrder.MessageOrders ?? [];

                    await MapMessageAsync(
                        minOrderAmount,
                        security,
                        store,
                        messageOrders,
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
                RecipientDtos = recipientDtos,
                DeliveryDetailsDtos = deliveryDetailsDtos,
                OrderSubOrderMap = orderSubOrderMap,
                WireServiceSenderDtos = wireServiceSenderDtos,
                WireServiceOrderAdditionalDataDtos = wireServiceOrderAdditionalDataDtos,
            };
        }
        catch (Exception e)
        {
            throw new BloomnetException("Something went wrong while getting orders.", e);
        }
    }

    private async Task MapMessageAsync(
        decimal minOrderAmount,
        Security security,
        StoreLookupDto store,
        List<MessageOrder> messageOrders,
        List<RecipientDto> recipientDtos,
        List<OrderDto> orderDtos,
        List<DeliveryDetailsDto> deliveryDetailsDtos,
        Dictionary<OrderDto, List<SubOrderDto>> orderSubOrderMap,
        List<WireServiceSenderDto> wireServiceSenderDtos,
        List<WireServiceOrderAdditionalDataDto> wireServiceOrderAdditionalDataDtos
    )
    {
        var countriesStateProvinces = await GetCountriesAndStateProvinces(messageOrders);

        var blockedShopCodes = await GetBlockedShopCodesFromOrdersAsync(messageOrders);
        foreach (var messageOrder in messageOrders)
        {
            if (
                minOrderAmount > messageOrder.OrderDetails.TotalCostOfMerchandise
                || blockedShopCodes.Contains(messageOrder.SendingShopCode)
            )
            {
                await SendRejectOrderMessageAsync(store.Id, security, messageOrder);
                continue;
            }

            var responseRecipient = messageOrder.Recipient;
            var country = countriesStateProvinces.countries.FirstOrDefault(e =>
                string.Equals(
                    e.TwoLetterIsoCode,
                    messageOrder.Recipient.RecipientCountryCode,
                    StringComparison.InvariantCultureIgnoreCase
                )
                || string.Equals(
                    e.ThreeLetterIsoCode,
                    messageOrder.Recipient.RecipientCountryCode,
                    StringComparison.InvariantCultureIgnoreCase
                )
            );
            var stateProvince = countriesStateProvinces.stateProvinces.FirstOrDefault(e =>
                string.Equals(e.Abbreviation, messageOrder.Recipient.RecipientState)
            );

            var recipient = new RecipientDto
            {
                FirstName = responseRecipient.RecipientFirstName,
                LastName = responseRecipient.RecipientLastName,
                Address1 = responseRecipient.RecipientAddress1,
                Address2 = responseRecipient.RecipientAddress2,
                PhoneNumber = responseRecipient.RecipientPhoneNumber,
                ZipCode = responseRecipient.RecipientZipCode,
                LocationType = LocationType.Other,
                City = responseRecipient.RecipientCity,
                CountryId = country?.Id ?? Guid.Empty,
                StateProvinceId = stateProvince?.Id ?? Guid.Empty,
            };
            recipientDtos.Add(recipient);

            var responseDeliveryDetails = messageOrder.DeliveryDetails;
            var deliveryDetails = new DeliveryDetailsDto
            {
                DeliveryToDate = responseDeliveryDetails.DeliveryDate,
                SpecialInstruction = responseDeliveryDetails.SpecialInstruction,
                DeliveryType = DeliveryType.WireOut,
                WireServiceId = (int)WireService.Bloomnet,
            };
            deliveryDetailsDtos.Add(deliveryDetails);

            var responseOrderDetails = messageOrder.OrderDetails;
            var order = new OrderDto
            {
                CurrentStoreId = store.Id,
                EmployeeId = string.Empty,
                OrderTotal = responseOrderDetails.TotalCostOfMerchandise,
                OrderType = OrderType.WI,
                OrderStatus = OrderStatus.InProgress,
                DeliveryStatus = OrderDeliveryStatus.ToBeDelivered,
                PaymentStatus = PaymentStatus.Paid,
            };
            orderDtos.Add(order);

            var wireServiceSender = new WireServiceSenderDto
            {
                SenderId = messageOrder.SendingShopCode,
                WireServiceType = WireService.Bloomnet,
            };
            wireServiceSenderDtos.Add(wireServiceSender);

            List<SubOrderDto> subOrderDtos = [];
            var responseOrderProductInfos = messageOrder.OrderDetails.OrderProductsInfo;
            foreach (var productInfo in responseOrderProductInfos)
            {
                var occasionCode = (OccasionCode)responseOrderDetails.OccasionCode switch
                {
                    OccasionCode.Funeral => Recipients.OccasionCode.Funeral,
                    OccasionCode.GetWell => Recipients.OccasionCode.GetWell,
                    OccasionCode.Birthday => Recipients.OccasionCode.Birthday,
                    OccasionCode.BusinessGift => Recipients.OccasionCode.Business,
                    OccasionCode.Holiday => Recipients.OccasionCode.Holiday,
                    OccasionCode.Maternity => Recipients.OccasionCode.NewBaby,
                    OccasionCode.Anniversary => Recipients.OccasionCode.Anniversary,
                    _ => Recipients.OccasionCode.Other,
                };
                var subOrder = new SubOrderDto
                {
                    StoreId = store.Id,
                    IsWireServiceOrder = true,
                    WireOrderId = messageOrder.OrderDetails.OrderNumber,
                    UnitPrice = productInfo.CostOfSingleProduct,
                    Qty = productInfo.Uint,
                    SpecialInstruction =
                        $"{productInfo.ProductSecondChoice}{Environment.NewLine}Recipe: {productInfo.Recipe}",
                    OrderDetails = productInfo.ProductDescription,
                    OccasionCode = occasionCode,
                    CardMsg = responseOrderDetails.OrderCardMessage,
                    WireService = WireService.Bloomnet,
                    DeliveryCategory = DeliveryCategory.Recipient,
                    DeliveryStatus = SubOrderDeliveryStatus.ToBeDelivered,
                    //TODO: This status needs to be changed when the design module is implemented.
                };
                subOrderDtos.Add(subOrder);
            }

            orderSubOrderMap.Add(order, subOrderDtos);

            var generalIdentifiers = messageOrder.Identifiers.GeneralIdentifiers;
            var wireServiceAdditionalDataDto = new WireServiceOrderAdditionalDataDto
            {
                WireService = WireService.Bloomnet,
                StoreId = store.Id,
                WireServiceOrderStatus = WireServiceOrderStatus.Pending,
                BloomNetBmtOrderNumber = generalIdentifiers.BmtOrderNumber,
                BloomNetBmtSeqNumberOfOrder = generalIdentifiers.BmtSeqNumberOfOrder,
                BloomNetBmtSeqNumberOfMessage = generalIdentifiers.BmtSeqNumberOfMessage,
                BloomNetInWireSequenceNo = generalIdentifiers.InWireSequenceNo,
            };
            wireServiceOrderAdditionalDataDtos.Add(wireServiceAdditionalDataDto);
        }
    }

    private async Task<(
        List<CountryDto> countries,
        List<StateProvinceDto> stateProvinces
    )> GetCountriesAndStateProvinces(List<MessageOrder> messageOrders)
    {
        var countryCodes = messageOrders
            .Select(e => e.Recipient.RecipientCountryCode)
            .Distinct()
            .ToArray();
        var countries = await _countryAppService.GetCountryDtosByTwoOrThreeLettersIsoCodesAsync(
            countryCodes
        );

        var stateProvinceCodes = messageOrders
            .Select(e =>
            {
                var countryCode = e.Recipient.RecipientCountryCode;
                var countryDto = countries.FirstOrDefault(f =>
                    string.Equals(
                        countryCode,
                        f.TwoLetterIsoCode,
                        StringComparison.InvariantCultureIgnoreCase
                    )
                    || string.Equals(
                        countryCode,
                        f.ThreeLetterIsoCode,
                        StringComparison.InvariantCultureIgnoreCase
                    )
                );

                return (
                    stateCode: e.Recipient.RecipientState,
                    countryId: countryDto?.Id ?? Guid.Empty
                );
            })
            .ToArray();
        var stateProvinces =
            await _stateProvinceAppService.GetStateProvinceDtosByAbbreviationsAndCountryIdsAsync(
                stateProvinceCodes.Select(e => e.stateCode).ToArray(),
                stateProvinceCodes.Select(e => e.countryId).ToArray()
            );

        return (countries, stateProvinces);
    }

    private async Task SendRejectOrderMessageAsync(
        Guid storeId,
        Security security,
        MessageOrder messageOrder
    )
    {
        var messageText =
            (
                await _wireServiceMessageRepository.FindAsync(e =>
                    e.StoreId == storeId
                    && e.MessageType == (int)BloomNetMessageType.Reject
                    && e.ShopCodes.Contains(messageOrder.SendingShopCode)
                )
            )?.Message ?? string.Empty;
        var messageReject = new MessageReject(
            sendingShopCode: messageOrder.SendingShopCode,
            receivingShopCode: messageOrder.ReceivingShopCode,
            fulfillingShopCode: messageOrder.FulfillingShopCode,
            identifiers: messageOrder.Identifiers,
            messageCreateTimestamp: _clock.Now.ToString("yyyyMMddHHmmss"),
            messageText: messageText
        );
        var messageOnOrder = new MessagesOnOrder { MessageRejects = [messageReject] };
        var data = new ForeignSystemInterface(security: security, messagesOnOrder: messageOnOrder);
        await _bloomNetApiService.SendRequestAsync(data);
    }

    private async Task<HashSet<string>> GetBlockedShopCodesFromOrdersAsync(
        List<MessageOrder> messageOrders
    )
    {
        var shopCodes = messageOrders.Select(e => e.SendingShopCode).ToHashSet();

        return (
            await _shopRepository.GetListAsync(e =>
                e.IsBlocked && e.IsShopInBloomNet && shopCodes.Contains(e.ShopCode)
            )
        )
            .Select(e => e.ShopCode)
            .ToHashSet();
    }
}
