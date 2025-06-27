using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Common;
using MAS.FloraFire.ClientPortal.CorporateSettings;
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
using MAS.FloraFire.ClientPortal.WireServices.Common;
using MAS.FloraFire.ClientPortal.WireServices.WireServiceMessages;
using Microsoft.Extensions.Logging;
using Quartz;
using Volo.Abp.BackgroundWorkers.Quartz;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.SettingManagement;

namespace MAS.FloraFire.ClientPortal.WireServices.MasDirect;

public class MasDirectOrderSyncWorker : QuartzBackgroundWorkerBase
{
    private readonly IWireServiceSyncOrderService _wireServiceSyncOrderService;
    private readonly IMasDirectAppService _masDirectApiService;
    private readonly IWireServiceSetupAppService _wireServiceSetupAppService;
    private readonly WireServiceAllocationSettingAppService _wireServiceAllocationSettingAppService;
    private readonly ICountryAppService _countryAppService;
    private readonly IStoreAppService _storeAppService;
    private readonly ISettingManager _settingManager;
    private readonly IRepository<StateProvince> _stateProvinceRepository;
    private readonly IRepository<WireServiceMessage> _wireServiceMessageRepository;
    private readonly IRepository<Shop> _shopRepository;

    public MasDirectOrderSyncWorker(
        IWireServiceSyncOrderService wireServiceSyncOrderService,
        IMasDirectAppService masDirectApiService,
        IWireServiceSetupAppService wireServiceSetupAppService,
        WireServiceAllocationSettingAppService wireServiceAllocationSettingAppService,
        ICountryAppService countryAppService,
        IStoreAppService storeAppService,
        ICorporateSettingAppService corporateSettingAppService,
        ISettingManager settingManager,
        IRepository<StateProvince> stateProvinceRepository,
        IRepository<WireServiceMessage> wireServiceMessageRepository,
        IRepository<Shop> shopRepository
    )
    {
        _wireServiceSyncOrderService = wireServiceSyncOrderService;
        _masDirectApiService = masDirectApiService;
        _wireServiceSetupAppService = wireServiceSetupAppService;
        _wireServiceAllocationSettingAppService = wireServiceAllocationSettingAppService;
        _countryAppService = countryAppService;
        _storeAppService = storeAppService;
        _settingManager = settingManager;
        _stateProvinceRepository = stateProvinceRepository;
        _wireServiceMessageRepository = wireServiceMessageRepository;
        _shopRepository = shopRepository;

        JobDetail = JobBuilder
            .Create<MasDirectOrderSyncWorker>()
            .WithIdentity(nameof(MasDirectOrderSyncWorker), SchedulerDefaults.JobGroupDefaultValue)
            .Build();

        Trigger = TriggerBuilder
            .Create()
            .WithIdentity(nameof(MasDirectOrderSyncWorker), SchedulerDefaults.JobGroupDefaultValue)
            .WithSimpleSchedule(s =>
                s.WithIntervalInMinutes(OrderSyncDefaults.MasDirectWireServiceOrderSyncInterval)
                    .RepeatForever()
                    .WithMisfireHandlingInstructionIgnoreMisfires()
            )
            .Build();
    }

    public override async Task Execute(IJobExecutionContext context)
    {
        await _wireServiceSyncOrderService.PerformOrderSyncAsync(
            nameof(MasDirectOrderSyncWorker),
            async () =>
            {
                var wireServiceOrderDto = await GetAndMapOrdersAsync();
                return wireServiceOrderDto;
            }
        );
    }

    private async Task<WireServiceOrderDto?> GetAndMapOrdersAsync()
    {
        try
        {
            var stores = (await _storeAppService.GetStoreLookupAsync()).Items;
            var allocations =
                await _wireServiceAllocationSettingAppService.GetWireServiceAllocationSettingDtosByWireServiceAsync(
                    WireService.MasDirect
                );
            var wireServiceSetups =
                await _wireServiceSetupAppService.GetWireServiceSetupDtosByWireServiceAsync(
                    WireService.MasDirect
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

            var country = await _countryAppService.FromCountryCode("US");
            var stateProvincesList = await _stateProvinceRepository.GetListAsync(s =>
                s.CountryId == country.Id
            );

            var stateProvinceDict = stateProvincesList.ToImmutableDictionary(
                s => s.Abbreviation.ToLower(),
                s => s
            );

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
                        $"MasDirect: Username, password, or shopCode not found for storeId: {store.Id}, storeCode: {store.StoreCode}"
                    );
                    continue;
                }

                var security = new SecurityRequestDto
                {
                    Username = wireServiceSetup.Username,
                    Password = wireServiceSetup.Password,
                    MasDirectId = wireServiceSetup.ShopCode,
                };

                var masDirectOrderResponse = await _masDirectApiService.GetNewOrdersAsync(security);
                var blockedShopCodes = await GetBlockedShopCodesFromOrdersAsync(
                    masDirectOrderResponse
                );

                foreach (var masDirectOrder in masDirectOrderResponse)
                {
                    if (masDirectOrder.MessageType != MessageType.InternetOrder)
                    {
                        continue;
                    }

                    _ = decimal.TryParse(masDirectOrder.TotalAmount, out var totalAmount);
                    if (
                        minOrderAmount > totalAmount
                        || blockedShopCodes.Contains(masDirectOrder.SenderMdNumber)
                    )
                    {
                        await SendOrderRejectMessageAsync(store.Id, masDirectOrder, security);
                        continue;
                    }

                    await MapOrderAsync(
                        store.Id,
                        masDirectOrder,
                        recipientDtos,
                        orderDtos,
                        deliveryDetailsDtos,
                        orderSubOrderMap,
                        wireServiceSenderDtos,
                        wireServiceOrderAdditionalDataDtos,
                        country,
                        stateProvinceDict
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
            throw new MasDirectException("Something went wrong while getting orders.", e);
        }
    }

    private async Task MapOrderAsync(
        Guid currentStoreId,
        OrderMessage masDirectOrder,
        List<RecipientDto> recipientDtos,
        List<OrderDto> orderDtos,
        List<DeliveryDetailsDto> deliveryDetailsDtos,
        Dictionary<OrderDto, List<SubOrderDto>> orderSubOrderMap,
        List<WireServiceSenderDto> wireServiceSenderDtos,
        List<WireServiceOrderAdditionalDataDto> wireServiceOrderAdditionalDataDtos,
        CountryDto countryDto,
        ImmutableDictionary<string, StateProvince> stateProvinceDict
    )
    {
        var orderRecipient = masDirectOrder.RecipientDetail;

        if (orderRecipient is null)
        {
            Logger.LogError(
                $"Bloomnet:No recipient is found from incoming order:{masDirectOrder.OrderId}"
            );
            return;
        }

        _ = stateProvinceDict.TryGetValue(
            masDirectOrder.RecipientDetail.RecipientState.ToLower(),
            out var stateProvince
        );

        if (stateProvince is null)
        {
            Logger.LogError(
                $"No State or Province Found from incoming order:{masDirectOrder.OrderId}"
            );
            return;
        }

        var recipientDto = new RecipientDto
        {
            FirstName = orderRecipient.RecipientFirstName,
            LastName = orderRecipient.RecipientLastName,
            Address1 = orderRecipient.RecipientAddress,
            Attention = orderRecipient.RecipientAttention,
            Address2 = orderRecipient.RecipientAddress2,
            City = orderRecipient.RecipientCity,
            CountryId = countryDto.Id,
            StateProvinceId = stateProvince.Id,
            ZipCode = orderRecipient.RecipientZip,
            PhoneNumber = orderRecipient.RecipientPhone,
            LocationType = LocationType.Other,
            Email = orderRecipient.RecipientEmail,
        };

        recipientDtos.Add(recipientDto);

        var wireServiceSenderDto = new WireServiceSenderDto
        {
            WireServiceType = WireService.MasDirect,
            SenderId = masDirectOrder.SenderMdNumber,
        };
        wireServiceSenderDtos.Add(wireServiceSenderDto);

        _ = decimal.TryParse(masDirectOrder.TaxAmount, out var tax);
        _ = decimal.TryParse(masDirectOrder.TotalAmount, out var total);

        var orderDto = new OrderDto
        {
            EmployeeId = string.Empty,
            CurrentStoreId = currentStoreId,
            TaxAmount = tax,
            OrderTotal = total,
            OrderStatus = OrderStatus.InProgress,
            OrderType = OrderType.WI,
            DeliveryStatus = OrderDeliveryStatus.ToBeDelivered,
            PaymentStatus = PaymentStatus.Paid,
        };
        orderDtos.Add(orderDto);

        List<SubOrderDto> subOrderDtos = [];

        foreach (var item in masDirectOrder.OrderItems)
        {
            _ = decimal.TryParse(item.ItemCost, out var price);
            _ = decimal.TryParse(item.DiscountAmount, out var discount);

            var occasionCode = masDirectOrder.RecipientDetail.OccasionCode switch
            {
                OccasionCode.Wedding => Recipients.OccasionCode.Wedding,
                OccasionCode.Birthday => Recipients.OccasionCode.Birthday,
                OccasionCode.Holiday => Recipients.OccasionCode.Holiday,
                OccasionCode.Anniversary => Recipients.OccasionCode.Anniversary,
                OccasionCode.Business => Recipients.OccasionCode.Business,
                OccasionCode.NewBaby => Recipients.OccasionCode.NewBaby,
                OccasionCode.GetWell => Recipients.OccasionCode.GetWell,
                OccasionCode.Funeral => Recipients.OccasionCode.Funeral,
                _ => Recipients.OccasionCode.Other,
            };

            _ = int.TryParse(item.Quantity, out var quantity);

            var subOrder = new SubOrderDto
            {
                StoreId = currentStoreId,
                IsWireServiceOrder = true,
                WireOrderId = masDirectOrder.OrderNumber,
                UnitPrice = price,
                DiscountAmount = discount,
                OrderDetails = string.Concat(
                    item.ItemName,
                    ",",
                    item.ItemDescription,
                    ",",
                    item.ItemCode
                ),
                OccasionCode = occasionCode,
                Qty = quantity,
                CardMsg = orderRecipient.CardMessage,
                WireService = WireService.MasDirect,
                DeliveryCategory = DeliveryCategory.Recipient,
                DeliveryStatus = SubOrderDeliveryStatus.ToBeDelivered,
                //TODO: This status needs to be changed when the design module is implemented.
            };
            subOrderDtos.Add(subOrder);
        }
        orderSubOrderMap.Add(orderDto, subOrderDtos);

        _ = decimal.TryParse(masDirectOrder.DeliveryCharge, out var charge);

        _ = DateTime.TryParse(
            masDirectOrder.RecipientDetail.DeliveryDate,
            out DateTime deliveryFromDate
        );
        _ = DateTime.TryParse(
            masDirectOrder.RecipientDetail.DeliveryEndDate,
            out DateTime deliveryToDate
        );

        var deliveryDetailsDto = new DeliveryDetailsDto
        {
            DeliveryType = DeliveryType.WireOut,
            DeliveryFee = charge,
            DeliveryFromDate = deliveryFromDate,
            DeliveryToDate = deliveryToDate,
            WireServiceId = (int)WireService.MasDirect,
        };
        deliveryDetailsDtos.Add(deliveryDetailsDto);

        var wireServiceOrderAdditionalDataDto = new WireServiceOrderAdditionalDataDto
        {
            WireService = WireService.MasDirect,
            StoreId = currentStoreId,
            WireServiceOrderStatus = WireServiceOrderStatus.Pending,
            MasOrderNumber = masDirectOrder.OrderNumber,
            MasMessageId = masDirectOrder.MessageId,
        };
        wireServiceOrderAdditionalDataDtos.Add(wireServiceOrderAdditionalDataDto);
    }

    private async Task SendOrderRejectMessageAsync(
        Guid storeId,
        OrderMessage orderMessage,
        SecurityRequestDto securityRequestDto
    )
    {
        var messageText =
            (
                await _wireServiceMessageRepository.FindAsync(e =>
                    e.StoreId == storeId && e.MessageType == (int)MasDirectMessageType.Reject
                )
            )?.Message ?? string.Empty;
        var message = new OrderMessage
        {
            MessageType = MessageType.RejectOrder,
            MessageText = messageText,
            SenderMdNumber = orderMessage.SenderMdNumber,
            FulfillerMdNumber = orderMessage.FulfillerMdNumber,
            OrderId = orderMessage.OrderId,
        };
        await _masDirectApiService.PostOrderMessageAsync(message, securityRequestDto);
    }

    private async Task<HashSet<string>> GetBlockedShopCodesFromOrdersAsync(
        List<OrderMessage> orderMessages
    )
    {
        var senderShopCodes = orderMessages.Select(e => e.SenderMdNumber).Distinct();
        return (
            await _shopRepository.GetListAsync(e =>
                e.IsBlocked && e.IsShopInMAS && senderShopCodes.Contains(e.ShopCode)
            )
        )
            .Select(e => e.ShopCode)
            .ToHashSet();
    }
}
