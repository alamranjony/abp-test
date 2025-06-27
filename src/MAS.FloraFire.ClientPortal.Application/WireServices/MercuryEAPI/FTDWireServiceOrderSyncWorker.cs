using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Common;
using MAS.FloraFire.ClientPortal.Countries;
using MAS.FloraFire.ClientPortal.Defaults;
using MAS.FloraFire.ClientPortal.Deliveries;
using MAS.FloraFire.ClientPortal.EAPIMessageService;
using MAS.FloraFire.ClientPortal.Orders;
using MAS.FloraFire.ClientPortal.Recipients;
using MAS.FloraFire.ClientPortal.Shops;
using MAS.FloraFire.ClientPortal.StateProvinces;
using MAS.FloraFire.ClientPortal.Stores;
using MAS.FloraFire.ClientPortal.StoreSpecificSettings;
using MAS.FloraFire.ClientPortal.StoreSpecificSettings.WireServices;
using MAS.FloraFire.ClientPortal.WireServices.Common;
using MAS.FloraFire.ClientPortal.WireServices.WireServiceMessages;
using Microsoft.Extensions.Logging;
using Quartz;
using Volo.Abp.BackgroundWorkers.Quartz;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.MultiTenancy;
using Volo.Abp.SettingManagement;

namespace MAS.FloraFire.ClientPortal.WireServices.MercuryEAPI;

public class FTDWireServiceOrderSyncWorker : QuartzBackgroundWorkerBase
{
    private const int MaxResult = 10;
    private readonly IWireServiceSyncOrderService _wireServiceSyncOrderService;
    private readonly WireServiceAllocationSettingAppService _wireServiceAllocationSettingAppService;
    private readonly IWireServiceSetupAppService _wireServiceSetupAppService;
    private readonly EapiAppService _eapiAppService;
    private readonly IStoreAppService _storeAppService;
    private readonly ICountryAppService _countryAppService;
    private readonly IStateProvinceAppService _stateProvinceAppService;
    private readonly ISettingManager _settingManager;
    private readonly IRepository<WireServiceMessage> _wireServiceMessageRepository;
    private readonly IRepository<Shop> _shopRepository;

    public FTDWireServiceOrderSyncWorker(
        IWireServiceSyncOrderService wireServiceSyncOrderService,
        WireServiceAllocationSettingAppService wireServiceAllocationSettingAppService,
        IWireServiceSetupAppService wireServiceSetupAppService,
        EapiAppService eapiAppService,
        IStoreAppService storeAppService,
        ICountryAppService countryAppService,
        IStateProvinceAppService stateProvinceAppService,
        ISettingManager settingManager,
        ICurrentTenant currentTenant,
        IRepository<WireServiceMessage> wireServiceMessageRepository,
        IRepository<Shop> shopRepository
    )
    {
        _wireServiceSyncOrderService = wireServiceSyncOrderService;
        _wireServiceAllocationSettingAppService = wireServiceAllocationSettingAppService;
        _wireServiceSetupAppService = wireServiceSetupAppService;
        _eapiAppService = eapiAppService;
        _storeAppService = storeAppService;
        _countryAppService = countryAppService;
        _stateProvinceAppService = stateProvinceAppService;
        _settingManager = settingManager;
        _wireServiceMessageRepository = wireServiceMessageRepository;
        _shopRepository = shopRepository;

        JobDetail = JobBuilder
            .Create<FTDWireServiceOrderSyncWorker>()
            .WithIdentity(
                nameof(FTDWireServiceOrderSyncWorker),
                SchedulerDefaults.JobGroupDefaultValue
            )
            .Build();

        Trigger = TriggerBuilder
            .Create()
            .WithIdentity(
                nameof(FTDWireServiceOrderSyncWorker),
                SchedulerDefaults.JobGroupDefaultValue
            )
            .WithSimpleSchedule(s =>
                s.WithIntervalInMinutes(OrderSyncDefaults.FTDWireServiceOrderSyncInterval)
                    .RepeatForever()
                    .WithMisfireHandlingInstructionIgnoreMisfires()
            )
            .Build();
    }

    public override async Task Execute(IJobExecutionContext context)
    {
        await _wireServiceSyncOrderService.PerformOrderSyncAsync(
            nameof(FTDWireServiceOrderSyncWorker),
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
            var storeTask = _storeAppService.GetStoreLookupAsync();
            var allocationTask =
                _wireServiceAllocationSettingAppService.GetWireServiceAllocationSettingDtosByWireServiceAsync(
                    WireService.FTD
                );
            var setupTask = _wireServiceSetupAppService.GetWireServiceSetupDtosByWireServiceAsync(
                WireService.FTD
            );

            await Task.WhenAll(storeTask, allocationTask, setupTask);

            var stores = storeTask.Result.Items;
            var allocations = allocationTask.Result;
            var wireServiceSetups = setupTask.Result;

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
                if (allocation is not { Quota: > 0 })
                {
                    continue;
                }

                _ = wireServiceSetupStoreMap.TryGetValue(store.Id, out var wireServiceSetup);
                if (
                    wireServiceSetup is null
                    || string.IsNullOrEmpty(wireServiceSetup.Username)
                    || string.IsNullOrEmpty(wireServiceSetup.Password)
                    || string.IsNullOrEmpty(wireServiceSetup.MemberCode)
                )
                {
                    Logger.LogError(
                        $"FTD: Username, Password, or Member Code is missing for the storeId: {store.Id}, storeCode: {store.StoreCode}"
                    );
                    continue;
                }

                _ = decimal.TryParse(
                    await _settingManager.GetOrNullForCurrentTenantAsync(
                        Settings.CorporateSettings.MinOrderAmount
                    ),
                    out var minOrderAmount
                );

                var newMessageListResponse = await _eapiAppService.GetNewMessageListAsync(
                    username: wireServiceSetup.Username,
                    password: wireServiceSetup.Password,
                    mainMemberCode: wireServiceSetup.MemberCode,
                    maxResults: MaxResult
                );

                var response = newMessageListResponse.multiMessageNewListResponse;

                if (!response.newMessageList.Any())
                {
                    continue;
                }

                var blockedShopCodes = await GetBlockedShopCodesAsync();

                foreach (
                    var newMessage in response.newMessageList.Where(e =>
                        e.messageType == nameof(messageTypeCode.ORD)
                    )
                )
                {
                    var messageIdResponse = await _eapiAppService.GetMessageDetailsByIdAsync(
                        username: wireServiceSetup.Username,
                        password: wireServiceSetup.Password,
                        mainMemberCode: wireServiceSetup.MemberCode,
                        messageId: newMessage.messageId,
                        memberCode: null
                    );

                    var message = messageIdResponse.singleMessageResponse?.processedErosMessage;
                    if (message is null)
                    {
                        Logger.LogError(
                            $"FTD: got null message response for messageId: {newMessage.messageId}"
                        );
                        continue;
                    }

                    if (message.erosMessage is not orderMessage orderMessage)
                    {
                        continue;
                    }

                    if (
                        minOrderAmount > orderMessage.price
                        || blockedShopCodes.Contains(orderMessage.sendingMemberCode)
                    )
                    {
                        await SendOrderRejectMessageAsync(
                            storeId: store.Id,
                            username: wireServiceSetup.Username,
                            password: wireServiceSetup.Password,
                            mainMemberCode: wireServiceSetup.MemberCode,
                            orderMessage: orderMessage
                        );
                        continue;
                    }

                    await MapMessageAsync(
                        store,
                        message,
                        orderMessage,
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
            throw new Exception("FTD: Something went wrong while getting orders.", e);
        }
    }

    private async Task MapMessageAsync(
        StoreLookupDto store,
        processedErosMessage message,
        orderMessage orderMessage,
        List<RecipientDto> recipientDtos,
        List<OrderDto> orderDtos,
        List<DeliveryDetailsDto> deliveryDetailsDtos,
        Dictionary<OrderDto, List<SubOrderDto>> orderSubOrderMap,
        List<WireServiceSenderDto> wireServiceSenderDtos,
        List<WireServiceOrderAdditionalDataDto> wireServiceOrderAdditionalDataDtos
    )
    {
        var wireServiceSender = MapWireServiceSender(message, orderMessage);
        wireServiceSenderDtos.Add(wireServiceSender);

        var recipient = await MapRecipientAsync(orderMessage);
        recipientDtos.Add(recipient);

        var order = MapOrder(store, message, orderMessage);
        orderDtos.Add(order);

        var deliveryDetails = MapDeliveryDetails(orderMessage);
        deliveryDetailsDtos.Add(deliveryDetails);

        var subOrder = MapSubOrder(store, message, orderMessage);
        orderSubOrderMap.Add(order, [subOrder]);

        var additionalData = MapWireServiceOrderAdditionalData(store, message);
        wireServiceOrderAdditionalDataDtos.Add(additionalData);
    }

    private WireServiceSenderDto MapWireServiceSender(
        processedErosMessage message,
        orderMessage orderMessage
    )
    {
        return new WireServiceSenderDto
        {
            WireServiceType = WireService.FTD,
            SenderId = orderMessage.sendingMemberCode,
            Name = message.sender.businessName,
            Address = message.sender.address,
            City = message.sender.city,
            PhoneNumber = message.sender.phone,
            Zip = message.sender.postalCode,
            State = message.sender.stateCode,
        };
    }

    private async Task<RecipientDto> MapRecipientAsync(orderMessage orderMessage)
    {
        var country = await _countryAppService.GetCountryDtoByTwoOrThreeLettersIsoCodeAsync(
            orderMessage.recipientCountryCode
        );
        var stateProvince = await _stateProvinceAppService.GetStateProvinceByAbbreviationAsync(
            orderMessage.recipientStateCode,
            country!.Id
        );

        var nameParts = orderMessage.recipientName.Split();
        var firstName = nameParts.Length > 0 ? nameParts[0] : string.Empty;
        var lastName = nameParts.Length > 1 ? string.Join(" ", nameParts[1..]) : string.Empty;

        return new RecipientDto
        {
            FirstName = firstName,
            LastName = lastName,
            PhoneNumber = orderMessage.recipientPhoneNumber,
            Address1 = orderMessage.recipientStreetAddress,
            ZipCode = orderMessage.recipientPostalCode,
            City = orderMessage.recipientCity,
            StateProvinceId = stateProvince.Id,
            CountryId = country.Id,
            LocationType = LocationType.Other,
        };
    }

    private OrderDto MapOrder(
        StoreLookupDto store,
        processedErosMessage message,
        orderMessage orderMessage
    )
    {
        return new OrderDto
        {
            OrderTotal = orderMessage.price,
            EmployeeId = string.Empty,
            CurrentStoreId = store.Id,
            OrderStatus = OrderStatus.InProgress,
            DeliveryStatus = OrderDeliveryStatus.ToBeDelivered,
            PaymentStatus = PaymentStatus.Paid,
            OrderType = OrderType.WI,
        };
    }

    private DeliveryDetailsDto MapDeliveryDetails(orderMessage orderMessage)
    {
        return new DeliveryDetailsDto
        {
            DeliveryToDate = orderMessage.deliveryDate,
            DeliveryType = DeliveryType.WireOut,
            SpecialInstruction = orderMessage.deliveryDetails,
            WireServiceId = (int)WireService.FTD,
        };
    }

    private SubOrderDto MapSubOrder(
        StoreLookupDto store,
        processedErosMessage message,
        orderMessage orderMessage
    )
    {
        var occasion = orderMessage.occasionCode switch
        {
            occasionCode.FUNERAL => OccasionCode.Funeral,
            occasionCode.GET_WELL => OccasionCode.GetWell,
            occasionCode.BIRTHDAY => OccasionCode.Birthday,
            occasionCode.HOLIDAY => OccasionCode.Holiday,
            occasionCode.MATERNITY => OccasionCode.NewBaby,
            occasionCode.BUSINESS => OccasionCode.Business,
            _ => OccasionCode.Other,
        };

        return new SubOrderDto
        {
            StoreId = store.Id,
            Qty = 1,
            OccasionCode = occasion,
            CardMsg = orderMessage.cardMessage,
            SpecialInstruction =
                $"{orderMessage.specialInstructions}{Environment.NewLine}Second Choice: {orderMessage.secondChoiceProductDescription}",
            OrderDetails = orderMessage.firstChoiceProductDescription,
            IsWireServiceOrder = true,
            WireOrderId = message.messageId.ToString(),
            WireService = WireService.FTD,
            DeliveryCategory = DeliveryCategory.Recipient,
            DeliveryStatus = SubOrderDeliveryStatus.ToBeDelivered,
            //TODO: This status needs to be changed when the design module is implemented.
        };
    }

    private WireServiceOrderAdditionalDataDto MapWireServiceOrderAdditionalData(
        StoreLookupDto store,
        processedErosMessage message
    )
    {
        return new WireServiceOrderAdditionalDataDto
        {
            WireService = WireService.FTD,
            WireServiceOrderStatus = WireServiceOrderStatus.Pending,
            StoreId = store.Id,
            FtdReferenceNumber = message.referenceNumber,
            FtdExternalReferenceNumber = message.erosMessage.externalReferenceNumber,
            FtdTransmissionId = message.transmissionId,
            FtdAdminSequenceNumber = message.adminSequenceNumber,
            FtdOrderSequenceNumber = message.orderSequenceNumber,
        };
    }

    private async Task SendOrderRejectMessageAsync(
        Guid storeId,
        string username,
        string password,
        string mainMemberCode,
        orderMessage orderMessage
    )
    {
        var messageText =
            (
                await _wireServiceMessageRepository.FindAsync(e =>
                    e.StoreId == storeId && e.MessageType == (int)FTDMessageType.Reject
                )
            )?.Message ?? string.Empty;

        var rejectMessage = new rejectOrderMessage
        {
            correlationReference = orderMessage.correlationReference,
            externalReferenceNumber = orderMessage.externalReferenceNumber,
            receivingMemberCode = orderMessage.sendingMemberCode,
            sendingMemberCode = orderMessage.receivingMemberCode,
            @operator = "MAS",
            service = service.FTD,
            deliveryDate = orderMessage.deliveryDate,
            reasonText = messageText,
            recipientAddress = orderMessage.recipientStreetAddress,
            recipientCity = orderMessage.recipientCity,
            recipientCountryCode = orderMessage.recipientCountryCode,
            recipientName = orderMessage.recipientName,
            recipientPhone = orderMessage.recipientPhoneNumber,
            recipientPostalCode = orderMessage.recipientPostalCode,
            recipientStateCode = orderMessage.recipientStateCode,
            relatedOrderReferenceNumber = orderMessage.originalOrderReferenceNumber,
            relatedOrderSequenceNumber = orderMessage.originalOrderSequenceNumber,
        };

        await _eapiAppService.SendPostMessageAsync(
            username: username,
            password: password,
            mainMemberCode: mainMemberCode,
            erosMessage: rejectMessage
        );
    }

    private async Task<HashSet<string>> GetBlockedShopCodesAsync()
    {
        return (await _shopRepository.GetListAsync(e => e.IsBlocked && e.IsShopInFTD))
            .Select(e => e.ShopCode)
            .ToHashSet();
    }
}
