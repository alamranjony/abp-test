using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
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
using MAS.FloraFire.ClientPortal.WireServices.Common;
using MAS.FloraFire.ClientPortal.WireServices.FlowerShopNetwork.RequestDtos;
using MAS.FloraFire.ClientPortal.WireServices.FlowerShopNetwork.ResponseDtos;
using MAS.FloraFire.ClientPortal.WireServices.WireServiceMessages;
using Microsoft.Extensions.Logging;
using Quartz;
using Volo.Abp.BackgroundWorkers.Quartz;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.SettingManagement;

namespace MAS.FloraFire.ClientPortal.WireServices.FlowerShopNetwork;

public class FLowerShopNetworkOrderSyncWorker : QuartzBackgroundWorkerBase
{
    private readonly IFlowerShopNetworkAppService _flowerShopNetworkAppService;
    private readonly IWireServiceSetupAppService _wireServiceSetupAppService;
    private readonly WireServiceAllocationSettingAppService _wireServiceAllocationSettingAppService;
    private readonly ICountryAppService _countryAppService;
    private readonly IWireServiceSyncOrderService _wireServiceSyncOrderService;
    private readonly IStoreAppService _storeAppService;
    private readonly IRepository<StateProvince> _stateProvinceRepository;
    private readonly IRepository<WireServiceMessage> _wireServiceMessageRepository;
    private readonly ISettingManager _settingManager;
    private readonly IRepository<Shop> _shopRepository;

    public FLowerShopNetworkOrderSyncWorker(
        IFlowerShopNetworkAppService flowerShopNetworkAppService,
        IWireServiceSetupAppService wireServiceSetupAppService,
        WireServiceAllocationSettingAppService wireServiceAllocationSettingAppService,
        IStateProvinceAppService stateProvinceAppService,
        ICountryAppService countryAppService,
        IWireServiceSyncOrderService wireServiceSyncOrderService,
        IRepository<Order> orderRepository,
        IStoreAppService storeAppService,
        IRepository<StateProvince> stateProvinceRepository,
        IRepository<WireServiceMessage> wireServiceMessageRepository,
        ISettingManager settingManager,
        IRepository<Shop> shopRepository
    )
    {
        _flowerShopNetworkAppService = flowerShopNetworkAppService;
        _wireServiceSetupAppService = wireServiceSetupAppService;
        _wireServiceAllocationSettingAppService = wireServiceAllocationSettingAppService;
        _countryAppService = countryAppService;
        _wireServiceSyncOrderService = wireServiceSyncOrderService;
        _storeAppService = storeAppService;
        _stateProvinceRepository = stateProvinceRepository;
        _wireServiceMessageRepository = wireServiceMessageRepository;
        _settingManager = settingManager;
        _shopRepository = shopRepository;

        JobDetail = JobBuilder
            .Create<FLowerShopNetworkOrderSyncWorker>()
            .WithIdentity(
                nameof(FLowerShopNetworkOrderSyncWorker),
                SchedulerDefaults.JobGroupDefaultValue
            )
            .Build();

        Trigger = TriggerBuilder
            .Create()
            .WithIdentity(
                nameof(FLowerShopNetworkOrderSyncWorker),
                SchedulerDefaults.JobGroupDefaultValue
            )
            .WithSimpleSchedule(s =>
                s.WithIntervalInMinutes(
                        OrderSyncDefaults.FlowerShopNetworkWireServiceOrderSyncInterval
                    )
                    .RepeatForever()
                    .WithMisfireHandlingInstructionIgnoreMisfires()
            )
            .Build();
    }

    public override async Task Execute(IJobExecutionContext context)
    {
        await _wireServiceSyncOrderService.PerformOrderSyncAsync(
            nameof(FLowerShopNetworkOrderSyncWorker),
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
                    WireService.FSN
                );
            var wireServiceSetups =
                await _wireServiceSetupAppService.GetWireServiceSetupDtosByWireServiceAsync(
                    WireService.FSN
                );

            var allocationStoreMap = allocations.ToImmutableDictionary(e => e.StoreId, e => e);
            var wireServiceSetupStoreMap = wireServiceSetups.ToImmutableDictionary(
                e => e.StoreId,
                e => e
            );

            var country = await _countryAppService.FromCountryCode("US");
            var stateProvincesList = await _stateProvinceRepository.GetListAsync(s =>
                s.CountryId == country.Id
            );

            var stateProvinceDict = stateProvincesList.ToImmutableDictionary(
                s => s.Abbreviation.ToLower(),
                s => s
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

                if (wireServiceSetup is null || string.IsNullOrEmpty(wireServiceSetup.AccountToken))
                {
                    Logger.LogError(
                        $"FSN: Token Not Found for storeId: {store.Id}, storeCode: {store.StoreCode}"
                    );
                    continue;
                }

                var flowerShopOrderResponse = await _flowerShopNetworkAppService.GetOrdersAsync(
                    wireServiceSetup.AccountToken
                );
                var flowerShopOrders = flowerShopOrderResponse.Orders;
                var blockedShopCodes = await GetBlockedShopCodesFromOrdersAsync(flowerShopOrders);

                _ = decimal.TryParse(
                    await _settingManager.GetOrNullForCurrentTenantAsync(
                        Settings.CorporateSettings.MinOrderAmount
                    ),
                    out var minOrderAmount
                );

                foreach (var fsnOrder in flowerShopOrders)
                {
                    _ = decimal.TryParse(fsnOrder.OrderValue, out var totalAmount);
                    if (
                        minOrderAmount > totalAmount
                        || blockedShopCodes.Contains(fsnOrder.Sender!.Id.ToString())
                    )
                    {
                        await SendOrderRefuseMessageAsync(
                            store.Id,
                            fsnOrder,
                            wireServiceSetup.AccountToken!,
                            store.StoreName
                        );
                    }

                    await MapOrderAsync(
                        store.Id,
                        fsnOrder,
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
            throw new FlowerShopNetWorkException("Something went wrong while getting orders.", e);
        }
    }

    private async Task SendOrderRefuseMessageAsync(
        Guid storeId,
        SingleOrderResponseDto orderResponseDto,
        string token,
        string storeName
    )
    {
        var messageText =
            (
                await _wireServiceMessageRepository.FindAsync(e =>
                    e.StoreId == storeId && e.MessageType == (int)FSNMessageType.RefuseOrder
                )
            )?.Message ?? string.Empty;

        var requestDto = new RefuseOrderRequestDto
        {
            Token = token,
            OrderId = orderResponseDto.Id!,
            RefuseName = storeName,
            RefuseReason = messageText,
        };

        await _flowerShopNetworkAppService.RefuseOrderAsync(requestDto);
    }

    private async Task<HashSet<string>> GetBlockedShopCodesFromOrdersAsync(
        List<SingleOrderResponseDto> orderMessages
    )
    {
        var senderShopCodes = orderMessages.Select(e => e.Sender!.Id.ToString()).Distinct();
        return (
            await _shopRepository.GetListAsync(e =>
                e.IsBlocked && e.IsShopInMAS && senderShopCodes.Contains(e.ShopCode)
            )
        )
            .Select(e => e.ShopCode)
            .ToHashSet();
    }

    private async Task MapOrderAsync(
        Guid currentStoreId,
        SingleOrderResponseDto fsnOrder,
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
        var orderRecipient = fsnOrder.Recipient;

        if (orderRecipient is null)
        {
            Logger.LogError($"FSN:No recipient is found from incoming order:{fsnOrder.Id}");
            return;
        }

        _ = stateProvinceDict.TryGetValue(
            fsnOrder.Recipient.State.ToLower(),
            out var stateProvince
        );

        if (stateProvince is null)
        {
            Logger.LogError($"No State or Province Found from incoming order:{fsnOrder.Id}");
            return;
        }

        var recipientDto = new RecipientDto
        {
            FirstName = orderRecipient.FirstName ?? string.Empty,
            LastName = orderRecipient.LastName ?? string.Empty,
            Address1 = orderRecipient.Address ?? string.Empty,
            City = orderRecipient.City ?? string.Empty,
            CountryId = countryDto.Id,
            StateProvinceId = stateProvince.Id,
            ZipCode = orderRecipient.Zip ?? string.Empty,
            PhoneNumber = orderRecipient.Phone,
            LocationType = LocationType.Other,
            Email = orderRecipient.Email,
        };

        recipientDtos.Add(recipientDto);

        var sender = fsnOrder.Sender;

        if (sender is null)
        {
            Logger.LogError($"No Sender is found for incoming order:{fsnOrder.Id}");
            return;
        }

        var wireServiceSenderDto = new WireServiceSenderDto
        {
            WireServiceType = WireService.FSN,
            SenderId = sender.Id.ToString(),
            Name = sender.Name,
            City = sender.City,
            Address = sender.Address,
            State = sender.State,
            Zip = sender.Zip,
            PhoneNumber = sender.PhoneNumber,
            Email = sender.Email,
        };
        wireServiceSenderDtos.Add(wireServiceSenderDto);

        var salesTax = fsnOrder.Taxes?.Sum(x =>
        {
            _ = decimal.TryParse(x.Amount, out var amount);
            return amount;
        });

        _ = decimal.TryParse(fsnOrder.Discount?.Amount, out var disCountAmount);
        _ = decimal.TryParse(fsnOrder.OrderValue, out var orderTotal);

        var orderDto = new OrderDto
        {
            CurrentStoreId = currentStoreId,
            OrderType = OrderType.WI,
            EmployeeId = string.Empty,
            OrderDiscount = disCountAmount,
            OrderTotal = orderTotal,
            TaxAmount = salesTax ?? 0,
            OrderStatus = OrderStatus.InProgress,
            DeliveryStatus = OrderDeliveryStatus.ToBeDelivered,
            PaymentStatus = PaymentStatus.Paid,
        };
        orderDtos.Add(orderDto);

        List<SubOrderDto> subOrderDtos = [];

        if (fsnOrder.Products is null || fsnOrder.Products.Count == 0)
        {
            Logger.LogError($"No products found from incoming order:{fsnOrder.Id}");
            return;
        }

        foreach (var product in fsnOrder.Products)
        {
            _ = decimal.TryParse(product.Price, out var productPrice);
            var subOrder = new SubOrderDto
            {
                StoreId = currentStoreId,
                IsWireServiceOrder = true,
                WireOrderId = fsnOrder.Id,
                UnitPrice = productPrice,
                OrderDetails = string.Concat(product.Name, ",", product.Description),
                Qty = 1,
                SpecialInstruction = fsnOrder.AddInfo,
                CardMsg = fsnOrder.CardMessage,
                WireService = WireService.FSN,
                DeliveryCategory = DeliveryCategory.Recipient,
                DeliveryStatus = SubOrderDeliveryStatus.ToBeDelivered,
                //TODO: This status needs to be changed when the design module is implemented.
            };
            subOrderDtos.Add(subOrder);
        }
        orderSubOrderMap.Add(orderDto, subOrderDtos);

        _ = DateTime.TryParseExact(
            fsnOrder.DateDelivery,
            "yyyy-MM-dd",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out var deliveryDate
        );

        _ = decimal.TryParse(fsnOrder.DeliveryCharge, out var deliveryCharge);

        var deliveryDetailsDto = new DeliveryDetailsDto
        {
            DeliveryToDate = deliveryDate,
            DeliveryType = DeliveryType.WireOut,
            DeliveryFee = deliveryCharge,
            WireServiceId = (int)WireService.Teleflora,
        };
        deliveryDetailsDtos.Add(deliveryDetailsDto);

        var wireServiceAdditionalOrderDataDto = new WireServiceOrderAdditionalDataDto
        {
            WireService = WireService.FSN,
            WireServiceOrderStatus = WireServiceOrderStatus.Pending,
            StoreId = currentStoreId,
            FsnOrderId = fsnOrder.Id,
        };
        wireServiceOrderAdditionalDataDtos.Add(wireServiceAdditionalOrderDataDto);
    }
}
