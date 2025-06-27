using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using MAS.FloraFire.ClientPortal.Common;
using MAS.FloraFire.ClientPortal.Countries;
using MAS.FloraFire.ClientPortal.EAPIMessageService;
using MAS.FloraFire.ClientPortal.Localization;
using MAS.FloraFire.ClientPortal.Logs;
using MAS.FloraFire.ClientPortal.Orders;
using MAS.FloraFire.ClientPortal.Recipients;
using MAS.FloraFire.ClientPortal.SchedulerSettings;
using MAS.FloraFire.ClientPortal.Services;
using MAS.FloraFire.ClientPortal.Settings.StoreSpecificSettings;
using MAS.FloraFire.ClientPortal.StateProvinces;
using MAS.FloraFire.ClientPortal.Stores;
using MAS.FloraFire.ClientPortal.StoreSpecificSettings.WireServices;
using MAS.FloraFire.ClientPortal.Utils;
using MAS.FloraFire.ClientPortal.WireServices.BloomNet;
using MAS.FloraFire.ClientPortal.WireServices.BloomNet.RequestDto;
using MAS.FloraFire.ClientPortal.WireServices.FlowerShopNetwork;
using MAS.FloraFire.ClientPortal.WireServices.FlowerShopNetwork.RequestDtos;
using MAS.FloraFire.ClientPortal.WireServices.FTD;
using MAS.FloraFire.ClientPortal.WireServices.MasDirect;
using MAS.FloraFire.ClientPortal.WireServices.MercuryEAPI;
using MAS.FloraFire.ClientPortal.WireServices.Teleflora;
using MAS.FloraFire.ClientPortal.WireServices.Teleflora.Requests;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using Volo.Abp;
using Volo.Abp.Application.Services;
using Volo.Abp.Auditing;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.MultiTenancy;
using Volo.Abp.TenantManagement;
using Volo.Abp.Timing;
using Volo.Abp.Uow;
using Volo.Abp.Validation;
using BloomnetSecurity = MAS.FloraFire.ClientPortal.WireServices.BloomNet.RequestDto.Security;
using MessageType = MAS.FloraFire.ClientPortal.WireServices.MasDirect.MessageType;
using Recipient = MAS.FloraFire.ClientPortal.Recipients.Recipient;
using TelefloraRecipient = MAS.FloraFire.ClientPortal.WireServices.Teleflora.Requests.Recipient;
using TelefloraSecurity = MAS.FloraFire.ClientPortal.WireServices.Teleflora.Requests.Security;

namespace MAS.FloraFire.ClientPortal.WireServices.Common;

[RemoteService(false)]
public class WireServiceSyncOrderService : ApplicationService, IWireServiceSyncOrderService
{
    private const string DateFormat = "yyyyMMddHHmmss";
    private readonly IUnitOfWorkManager _uowManager;
    private readonly ICurrentTenant _currentTenant;
    private readonly ITenantRepository _tenantRepository;
    private readonly IRepository<SchedulerSetting> _schedulerRepository;
    private readonly IRepository<Order> _orderRepository;
    private readonly IRepository<SubOrder> _subOrderRepository;
    private readonly IRepository<Recipient> _recipientRepository;
    private readonly IRepository<DeliveryDetail> _deliveryDetailRepository;
    private readonly IRepository<WireServiceSender> _wireServiceSenderRepository;
    private readonly WireServiceSendOrderService _wireServiceSendOrderService;
    private readonly IRepository<WireServiceSetup> _wireServiceSetupRepository;
    private readonly IRepository<WireServiceOrderAdditionalData> _wireServiceOrderAdditionalDataRepository;
    private readonly IRepository<Country, Guid> _countryRepository;
    private readonly IRepository<StateProvince, Guid> _stateProvinceRepository;
    private readonly IStringLocalizer<ClientPortalResource> _stringLocalizer;
    private readonly MasDirectApiService _masDirectApiService;
    private readonly IBloomNetApiService _bloomnetApiService;
    private readonly EapiAppService _eapiAppService;
    private readonly ITelefloraApiService _telefloraApiService;
    private readonly IClock _clock;
    private readonly IFlowerShopNetworkAppService _flowerShopNetworkAppService;
    private readonly IStoreContextService _storeContextService;
    private readonly IAuditLogAppService _auditLogAppService;

    public WireServiceSyncOrderService(
        IUnitOfWorkManager uowManager,
        ICurrentTenant currentTenant,
        ITenantRepository tenantRepository,
        IRepository<SchedulerSetting> schedulerRepository,
        IRepository<Order> orderRepository,
        IRepository<SubOrder> subOrderRepository,
        IRepository<Recipient> recipientRepository,
        IRepository<DeliveryDetail> deliveryDetailRepository,
        IRepository<WireServiceSender> wireServiceSenderRepository,
        WireServiceSendOrderService wireServiceSendOrderService,
        IRepository<WireServiceSetup> wireServiceSetupRepository,
        IRepository<WireServiceOrderAdditionalData> wireServiceOrderAdditionalDataRepository,
        IRepository<Country, Guid> countryRepository,
        IRepository<StateProvince, Guid> stateProvinceRepository,
        IStringLocalizer<ClientPortalResource> stringLocalizer,
        MasDirectApiService masDirectApiService,
        IBloomNetApiService bloomnetApiService,
        EapiAppService eapiAppService,
        ITelefloraApiService telefloraApiService,
        IClock clock,
        IFlowerShopNetworkAppService flowerShopNetworkApiService,
        IStoreContextService storeContextService,
        IAuditLogAppService auditLogAppService
    )
    {
        _uowManager = uowManager;
        _currentTenant = currentTenant;
        _tenantRepository = tenantRepository;
        _schedulerRepository = schedulerRepository;
        _orderRepository = orderRepository;
        _subOrderRepository = subOrderRepository;
        _recipientRepository = recipientRepository;
        _deliveryDetailRepository = deliveryDetailRepository;
        _wireServiceSenderRepository = wireServiceSenderRepository;
        _wireServiceSendOrderService = wireServiceSendOrderService;
        _wireServiceSetupRepository = wireServiceSetupRepository;
        _wireServiceOrderAdditionalDataRepository = wireServiceOrderAdditionalDataRepository;
        _countryRepository = countryRepository;
        _stateProvinceRepository = stateProvinceRepository;
        _stringLocalizer = stringLocalizer;
        _masDirectApiService = masDirectApiService;
        _bloomnetApiService = bloomnetApiService;
        _eapiAppService = eapiAppService;
        _telefloraApiService = telefloraApiService;
        _clock = clock;
        _flowerShopNetworkAppService = flowerShopNetworkApiService;
        _storeContextService = storeContextService;
        _auditLogAppService = auditLogAppService;
    }

    [DisableAuditing]
    [DisableValidation]
    public async Task PerformOrderSyncAsync(
        string wireServiceWorkerName,
        Func<Task<WireServiceOrderDto?>> func
    )
    {
        var tenants = await _tenantRepository.GetListAsync();

        foreach (var tenant in tenants)
        {
            using (_currentTenant.Change(tenant.Id))
            {
                var schedulerSettings = await _schedulerRepository.GetListAsync();
                var schedulerSetting = schedulerSettings.FirstOrDefault(e =>
                    e.Name == wireServiceWorkerName
                );

                if (schedulerSetting is null || !schedulerSetting.IsEnabled)
                    continue;

                var wireServiceOrderDto = await func();

                if (wireServiceOrderDto == null || wireServiceOrderDto.OrderDtos.Count == 0)
                {
                    continue;
                }

                var (
                    orderDtos,
                    orderSubOrderMap,
                    senderDtos,
                    recipientDtos,
                    deliveryDetailsDtos,
                    wireServiceOrderAdditionalDataDtos
                ) = wireServiceOrderDto;

                await ProcessOrdersAsync(
                    orderDtos,
                    orderSubOrderMap,
                    senderDtos,
                    recipientDtos,
                    deliveryDetailsDtos,
                    wireServiceOrderAdditionalDataDtos
                );
            }
        }
    }

    public async Task PublishOrdersAsync()
    {
        var tenants = await _tenantRepository.GetListAsync();

        foreach (var tenant in tenants)
        {
            using (_currentTenant.Change(tenant.Id))
            {
                var wireServiceSetups = await _wireServiceSetupRepository.GetListAsync();
                var orders = await GetOrdersWithDetailsAsync();
                if (orders.Count == 0)
                {
                    continue;
                }

                List<Task> sendTasks = [];
                var orderIds = orders.Select(e => e.Id).ToList();

                var additionalDataQuery =
                    await _wireServiceOrderAdditionalDataRepository.GetQueryableAsync();
                var wireServiceOrderAdditionalData = await additionalDataQuery
                    .Include(e => e.ReceiverShop)
                    .Include(e => e.Store)
                    .AsNoTracking()
                    .Where(e => orderIds.Contains(e.OrderId))
                    .ToListAsync();
                var wireServiceOrderAdditionalDict = wireServiceOrderAdditionalData.ToDictionary(
                    e => e.SubOrderId
                );

                foreach (var order in orders)
                {
                    foreach (var subOrder in order.SubOrders)
                    {
                        var additionalData = wireServiceOrderAdditionalDict.GetValueOrDefault(
                            subOrder.Id
                        );

                        if (additionalData == null)
                        {
                            continue;
                        }

                        var wireServiceSetup = wireServiceSetups.FirstOrDefault(e =>
                            e.StoreId == order.CurrentStoreId
                            && e.WireService == additionalData.WireService
                        );

                        if (wireServiceSetup is null)
                        {
                            continue;
                        }

                        sendTasks.Add(
                            _wireServiceSendOrderService.SendWireServiceOrderAsync(
                                wireServiceSetup,
                                order,
                                subOrder,
                                subOrder.Recipient!,
                                additionalData
                            )
                        );
                    }
                }

                await Task.WhenAll(sendTasks);
            }
        }
    }

    public async Task RejectWireServiceOrderAsync(Guid orderId, string message)
    {
        var order = await GetOrderByIdAsync(orderId);
        var sender = await GetWireServiceSenderAsync(orderId);
        var additionalData = await GetWireServiceAdditionalDataAsync(orderId);
        var currentStore = await GetCurrentStoreAsync();
        var wireServiceSetting = await GetWireServiceSettingAsync(order, currentStore);

        await (
            order.WireServiceType switch
            {
                WireService.MasDirect => RejectMasDirectOrderAsync(
                    sender,
                    additionalData,
                    wireServiceSetting,
                    order,
                    message
                ),

                WireService.Bloomnet => RejectBloomnetOrderAsync(
                    sender,
                    additionalData,
                    wireServiceSetting,
                    order,
                    message
                ),

                WireService.FTD => RejectFtdOrderAsync(
                    sender,
                    additionalData,
                    wireServiceSetting,
                    order,
                    message
                ),
                WireService.Teleflora => RejectTelefloraOrderAsync(
                    sender,
                    additionalData,
                    wireServiceSetting,
                    order,
                    message
                ),
                WireService.FSN => RejectFSNOrderAsync(
                    additionalData,
                    wireServiceSetting,
                    order,
                    message
                ),

                _ => throw new UserFriendlyException(
                    _stringLocalizer["StoreSpecificWireServiceAllocation:InvalidWireServiceType"]
                ),
            }
        );
    }

    private async Task<Order> GetOrderByIdAsync(Guid orderId)
    {
        var order = await _orderRepository.FirstOrDefaultAsync(x => x.Id == orderId);
        if (order is null)
            throw new UserFriendlyException(_stringLocalizer["Order:NotFoundException"]);

        return order;
    }

    private async Task<WireServiceSenderDto> GetWireServiceSenderAsync(Guid orderId)
    {
        var sender = await _wireServiceSenderRepository.FirstOrDefaultAsync(s =>
            s.OrderId == orderId
        );
        if (sender is null || string.IsNullOrEmpty(sender.SenderId))
            throw new UserFriendlyException(
                _stringLocalizer["WireService:SenderNotFoundException"]
            );

        return ObjectMapper.Map<WireServiceSender, WireServiceSenderDto>(sender);
    }

    private async Task<WireServiceOrderAdditionalData> GetWireServiceAdditionalDataAsync(
        Guid orderId
    )
    {
        var additionalData = await _wireServiceOrderAdditionalDataRepository.FirstOrDefaultAsync(
            d => d.OrderId == orderId
        );
        if (additionalData is null)
            throw new UserFriendlyException(
                _stringLocalizer["WireService:AdditionalDataNotFoundException"]
            );

        return additionalData;
    }

    private async Task<StoreDto> GetCurrentStoreAsync()
    {
        var currentStore =
            await _storeContextService.GetCurrentStoreAsync()
            ?? throw new UserFriendlyException(
                _stringLocalizer["WireService:SetupNotFoundException"]
            );
        return currentStore;
    }

    private async Task<WireServiceSetupDto> GetWireServiceSettingAsync(
        Order order,
        StoreDto currentStore
    )
    {
        var wireServiceSetting = await _wireServiceSetupRepository.FirstOrDefaultAsync(s =>
            s.WireService == order.WireServiceType && s.StoreId == currentStore.Id
        );
        if (wireServiceSetting is null || string.IsNullOrEmpty(wireServiceSetting.ShopCode))
            throw new UserFriendlyException(_stringLocalizer["Store:StoreNotFoundException"]);

        return ObjectMapper.Map<WireServiceSetup, WireServiceSetupDto>(wireServiceSetting);
    }

    private async Task<List<Order>> GetOrdersWithDetailsAsync()
    {
        var orderQuery = await _orderRepository.GetQueryableAsync();

        var ordersWithDetails = orderQuery
            .Where(e =>
                e.OrderType == OrderType.WO
                // TODO: This status should be changed after discussion with apu
                && e.OrderStatus == OrderStatus.InProgress
                && e.TenantId == _currentTenant.Id
            )
            .Include(e => e.SubOrders)
            .ThenInclude(sub => sub.DeliveryDetail)
            .Include(e => e.SubOrders)
            .ThenInclude(sub => sub.Recipient)
            .Include(e => e.SubOrders)
            .ThenInclude(sub => sub.Personalizations)
            .Include(e => e.SubOrders)
            .ThenInclude(sub => sub.Product)
            .OrderBy(e => e.CreationTime);

        return await ordersWithDetails.AsNoTracking().ToListAsync();
    }

    private async Task ProcessOrdersAsync(
        List<OrderDto> orderDtos,
        Dictionary<OrderDto, List<SubOrderDto>> orderSubOrderMap,
        List<WireServiceSenderDto> senderDtos,
        List<RecipientDto> recipientDtos,
        List<DeliveryDetailsDto> deliveryDetailsDtos,
        List<WireServiceOrderAdditionalDataDto> wireServiceOrderAdditionalDataDtos
    )
    {
        var wireServiceIds = orderDtos.Select(e => e.WireServiceOrderId!).ToList();
        var wireService = orderDtos.FirstOrDefault()?.WireServiceType;
        if (wireService == null)
        {
            throw new Exception("No wire service found for the orders.");
        }

        var existingOrders = await GetExistingOrdersAsync(wireService.Value, wireServiceIds);

        for (var i = 0; i < orderDtos.Count; i++)
        {
            var orderDto = orderDtos[i];

            if (existingOrders.Contains(orderDto.WireServiceOrderId!))
            {
                continue;
            }

            using var orderTransaction = _uowManager.Begin(
                requiresNew: true,
                isTransactional: true,
                isolationLevel: IsolationLevel.Serializable
            );

            try
            {
                await ProcessSingleOrderAsync(
                    orderDto,
                    recipientDtos[i],
                    deliveryDetailsDtos[i],
                    senderDtos[i],
                    orderSubOrderMap.GetValueOrDefault(orderDto),
                    wireServiceOrderAdditionalDataDtos[i],
                    existingOrders
                );

                await orderTransaction.CompleteAsync();
            }
            catch (DbUpdateException ex) when (IsUniqueConstraintViolation(ex))
            {
                await orderTransaction.RollbackAsync();
            }
            catch (Exception ex)
            {
                await orderTransaction.RollbackAsync();
                Logger.LogError(
                    $"Failed to process order {orderDto.WireServiceOrderId}: {ex.Message}"
                );
            }
        }
    }

    private async Task ProcessSingleOrderAsync(
        OrderDto orderDto,
        RecipientDto recipientDto,
        DeliveryDetailsDto deliveryDetailsDto,
        WireServiceSenderDto senderDto,
        List<SubOrderDto>? subOrderDtos,
        WireServiceOrderAdditionalDataDto wireServiceOrderAdditionalDataDto,
        ICollection<string> existingOrders
    )
    {
        var recipient = await InsertRecipientAsync(recipientDto);
        var order = await InsertOrderAsync(orderDto, existingOrders);
        await InsertSenderAsync(senderDto, order.Id);
        if (subOrderDtos != null && subOrderDtos.Any())
        {
            await InsertSubordersWithRelatedDataAsync(
                subOrderDtos,
                deliveryDetailsDto,
                wireServiceOrderAdditionalDataDto,
                recipient.Id,
                order.Id
            );
        }
    }

    private async Task<Recipient> InsertRecipientAsync(RecipientDto recipientDto)
    {
        var recipient = ObjectMapper.Map<RecipientDto, Recipient>(recipientDto);
        await _recipientRepository.InsertAsync(recipient);
        return recipient;
    }

    private async Task<Order> InsertOrderAsync(
        OrderDto orderDto,
        ICollection<string> existingOrders
    )
    {
        var order = ObjectMapper.Map<OrderDto, Order>(orderDto);
        await _orderRepository.InsertAsync(order);
        existingOrders.Add(orderDto.WireServiceOrderId!);
        return order;
    }

    private async Task InsertSenderAsync(WireServiceSenderDto senderDto, Guid orderId)
    {
        var sender = ObjectMapper.Map<WireServiceSenderDto, WireServiceSender>(senderDto);
        sender.OrderId = orderId;
        await _wireServiceSenderRepository.InsertAsync(sender);
    }

    private async Task InsertSubordersWithRelatedDataAsync(
        List<SubOrderDto> subOrderDtos,
        DeliveryDetailsDto deliveryDetailsDto,
        WireServiceOrderAdditionalDataDto additionalDataDto,
        Guid recipientId,
        Guid orderId
    )
    {
        var subOrders = ObjectMapper.Map<List<SubOrderDto>, List<SubOrder>>(subOrderDtos);
        var deliveryDetails = new List<DeliveryDetail>();

        foreach (var subOrder in subOrders)
        {
            var deliveryDetail = ObjectMapper.Map<DeliveryDetailsDto, DeliveryDetail>(
                deliveryDetailsDto
            );
            deliveryDetail.RecipientId = recipientId;
            deliveryDetails.Add(deliveryDetail);

            subOrder.RecipientId = recipientId;
            subOrder.OrderId = orderId;
            subOrder.DeliveryDetail = deliveryDetail;
        }

        await _deliveryDetailRepository.InsertManyAsync(deliveryDetails);
        await _subOrderRepository.InsertManyAsync(subOrders);

        var additionalDatas = subOrders
            .Select(subOrder =>
            {
                var additionalData = ObjectMapper.Map<
                    WireServiceOrderAdditionalDataDto,
                    WireServiceOrderAdditionalData
                >(additionalDataDto);
                additionalData.SubOrderId = subOrder.Id;
                additionalData.OrderId = orderId;
                return additionalData;
            })
            .ToList();

        await _wireServiceOrderAdditionalDataRepository.InsertManyAsync(additionalDatas);
    }

    private async Task<HashSet<string>> GetExistingOrdersAsync(
        WireService wireService,
        IEnumerable<string> wireServiceIds
    )
    {
        var query = await _orderRepository.GetQueryableAsync();
        query = query.Where(e =>
            e.WireServiceType == wireService && wireServiceIds.Contains(e.WireServiceOrderId)
        );

        var existingIds = await query.Select(e => e.WireServiceOrderId).ToListAsync();

        return existingIds.ToHashSet()!;
    }

    private async Task RejectMasDirectOrderAsync(
        WireServiceSenderDto wireServiceSender,
        WireServiceOrderAdditionalData wireServiceOrderAdditionalData,
        WireServiceSetupDto wireServiceSetup,
        Order order,
        string message
    )
    {
        var securityRequestDto = new SecurityRequestDto
        {
            Username = wireServiceSetup.Username!,
            Password = wireServiceSetup.Password!,
            MasDirectId = wireServiceSetup.ShopCode,
        };

        var orderMessage = new OrderMessage
        {
            MessageType = MessageType.RejectOrder,
            MessageText = message,
            SenderMdNumber = wireServiceSender.SenderId!,
            FulfillerMdNumber = wireServiceSetup.ShopCode!,
            OrderId = wireServiceOrderAdditionalData.MasOrderNumber,
        };
        try
        {
            await _masDirectApiService.PostOrderMessageAsync(orderMessage, securityRequestDto);
            await UpdateOrderAndAdditionalDataStatus(order, wireServiceOrderAdditionalData);
        }
        catch (Exception e)
        {
            Logger.LogError(
                e,
                "MAS Direct: something went wrong while rejecting order with Id: {OrderId}",
                order.Id
            );
        }
    }

    private async Task UpdateOrderAndAdditionalDataStatus(
        Order order,
        WireServiceOrderAdditionalData wireServiceOrderAdditionalData
    )
    {
        order.OrderStatus = OrderStatus.Reject;
        wireServiceOrderAdditionalData.WireServiceOrderStatus = WireServiceOrderStatus.Reject;

        await _orderRepository.UpdateAsync(order);
        await _wireServiceOrderAdditionalDataRepository.UpdateAsync(wireServiceOrderAdditionalData);

        await _auditLogAppService.InsertAuditLogAsync(
            LogTypes.AuditLogType.Order,
            $"Order Rejected for wireService {order.WireServiceType.ToString()}",
            "Order",
            order.Id
        );
    }

    private async Task RejectBloomnetOrderAsync(
        WireServiceSenderDto wireServiceSender,
        WireServiceOrderAdditionalData wireServiceOrderAdditionalData,
        WireServiceSetupDto wireServiceSetup,
        Order order,
        string message
    )
    {
        var security = new BloomnetSecurity(
            wireServiceSetup.Username!,
            wireServiceSetup.Password!,
            wireServiceSetup.ShopCode!
        );

        var generalIdentifiers = new GeneralIdentifiers
        {
            BmtOrderNumber = wireServiceOrderAdditionalData.BloomNetBmtOrderNumber,
            BmtSeqNumberOfOrder = wireServiceOrderAdditionalData.BloomNetBmtSeqNumberOfOrder,
            BmtSeqNumberOfMessage = wireServiceOrderAdditionalData.BloomNetBmtSeqNumberOfMessage,
        };

        var messageReject = new MessageReject(
            sendingShopCode: wireServiceSetup.ShopCode!,
            receivingShopCode: wireServiceSender.SenderId!,
            fulfillingShopCode: wireServiceSetup.ShopCode!,
            identifiers: new Identifiers(generalIdentifiers),
            messageCreateTimestamp: _clock.Now.ToString(DateFormat),
            messageText: message
        );
        try
        {
            var response = await _bloomnetApiService.RejectOrderMessageAsync(
                security,
                messageReject
            );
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
                await UpdateOrderAndAdditionalDataStatus(order, wireServiceOrderAdditionalData);
            }
            else
            {
                Logger.LogError(
                    "Bloomnet: Getting error response while sending order, {ErrorMessage}",
                    string.Join(", ", ackResponse?.Errors?.Select(e => e.ErrorMessage) ?? [])
                );
            }
        }
        catch (Exception e)
        {
            Logger.LogError(
                e,
                "Bloomnet: something went wrong while rejecting order with Id: {OrderId}",
                order.Id
            );
        }
    }

    private async Task RejectFtdOrderAsync(
        WireServiceSenderDto wireServiceSender,
        WireServiceOrderAdditionalData wireServiceOrderAdditionalData,
        WireServiceSetupDto wireServiceSetup,
        Order order,
        string message
    )
    {
        var deliveryDetailDto = await GetDeliveryDetailsAsync(order.Id);
        if (deliveryDetailDto is null)
        {
            throw new UserFriendlyException(_stringLocalizer["DeliveryDetailNotFound"]);
        }

        var rejectMessage = new rejectOrderMessage
        {
            externalReferenceNumber = wireServiceOrderAdditionalData.FtdExternalReferenceNumber,
            receivingMemberCode = wireServiceSender.SenderId!,
            sendingMemberCode = wireServiceSetup.ShopCode!,
            @operator = "MAS",
            service = service.FTD,
            deliveryDate = deliveryDetailDto.DeliveryDate!.Value,
            reasonText = message,
            recipientAddress = deliveryDetailDto.DeliveryAddress,
            recipientCity = deliveryDetailDto.RecipientCity,
            recipientCountryCode = deliveryDetailDto.RecipientCountryCode,
            recipientName = deliveryDetailDto.RecipientName,
            recipientPhone = deliveryDetailDto.RecipientPhoneNo,
            recipientPostalCode = deliveryDetailDto.RecipientPostalCode,
            recipientStateCode = deliveryDetailDto.RecipientStateCode,
            relatedOrderReferenceNumber = wireServiceOrderAdditionalData.FtdReferenceNumber,
            relatedOrderSequenceNumber = wireServiceOrderAdditionalData.FtdOrderSequenceNumber,
        };
        try
        {
            var response = await _eapiAppService.SendPostMessageAsync(
                username: wireServiceSetup.Username!,
                password: wireServiceSetup.Password!,
                mainMemberCode: wireServiceSetup.MemberCode!,
                erosMessage: rejectMessage
            );

            if (response.responseCode.code == FtdDefaults.VerifiedResponse)
            {
                await UpdateOrderAndAdditionalDataStatus(order, wireServiceOrderAdditionalData);
            }
        }
        catch (Exception e)
        {
            Logger.LogError(
                e,
                "FTD: something went wrong while rejecting order with Id: {OrderId}",
                order.Id
            );
        }
    }

    private async Task RejectTelefloraOrderAsync(
        WireServiceSenderDto wireServiceSender,
        WireServiceOrderAdditionalData wireServiceOrderAdditionalData,
        WireServiceSetupDto wireServiceSetup,
        Order order,
        string message
    )
    {
        var deliveryDetailDto = await GetDeliveryDetailsAsync(order.Id);
        if (deliveryDetailDto is null)
        {
            throw new UserFriendlyException(_stringLocalizer["DeliveryDetailNotFound"]);
        }

        var header = new TFETransactionHeader
        {
            ReceiverPSC = wireServiceSender.SenderId ?? string.Empty,
            ReceiverVSC = wireServiceSender.SenderId ?? string.Empty,
            ReceiverSequenceNumber =
                wireServiceOrderAdditionalData.TelefloraReceiverSequenceNumber ?? string.Empty,
            SenderPSC = wireServiceSetup.ShopCode ?? string.Empty,
            SenderVSC = wireServiceSetup.ShopCode ?? string.Empty,
            SenderSequenceNumber =
                wireServiceOrderAdditionalData.TelefloraSenderSequenceNumber ?? string.Empty,
        };

        var teleFloraRecipient = new TelefloraRecipient
        {
            FirstName = deliveryDetailDto.RecipientName,
            LastName = deliveryDetailDto.RecipientName,
            City = deliveryDetailDto.RecipientCity,
            State = deliveryDetailDto.RecipientStateCode!,
            AddressLines =
            [
                new AddressLine { Line = 1, Address = deliveryDetailDto.DeliveryAddress! },
            ],
            PostalCode = deliveryDetailDto.RecipientPostalCode!,
        };

        var body = new RefusalRequest
        {
            OrigTId = wireServiceOrderAdditionalData.TelefloraTransactionId!,
            Operator = wireServiceOrderAdditionalData.TelefloraOperator!,
            Recipient = teleFloraRecipient,
            DeliveryDate = deliveryDetailDto.DeliveryDate!.Value.ToString(DateFormat),
            OrderDate = deliveryDetailDto.OrderDate.ToString(DateFormat),
            MessageTexts = [new MessageText { Line = 1, Message = message }],
        };

        var requestEnvelope = BuildTelefloraRequestEnvelope(wireServiceSetup);
        try
        {
            var response = await _telefloraApiService.SendTransactionRequestAsync(
                envelope: requestEnvelope,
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

                await UpdateOrderAndAdditionalDataStatus(order, wireServiceOrderAdditionalData);
            }
            else
            {
                Logger.LogError(
                    "Teleflora: Getting error response while sending the order, {OrderMessage}",
                    overallResult.Message
                );
            }
        }
        catch (Exception e)
        {
            Logger.LogError(
                e,
                "Teleflora: something went wrong while rejecting order with Id: {OrderId}",
                order.Id
            );
        }
    }

    private async Task RejectFSNOrderAsync(
        WireServiceOrderAdditionalData wireServiceOrderAdditionalData,
        WireServiceSetupDto wireServiceSetup,
        Order order,
        string message
    )
    {
        var requestDto = new RefuseOrderRequestDto
        {
            Token = wireServiceSetup.AccountToken!,
            OrderId = wireServiceOrderAdditionalData.FsnOrderId!,
            RefuseName = CurrentUser.Name!,
            RefuseReason = message,
        };

        try
        {
            var response = await _flowerShopNetworkAppService.RefuseOrderAsync(requestDto);
            if (response.Exception is null)
                await UpdateOrderAndAdditionalDataStatus(order, wireServiceOrderAdditionalData);
            else
            {
                var error = response.Exception?.Message;
                Logger.LogError(
                    "FSN: Getting error response while rejecting the order, {Message}",
                    error
                );
            }
        }
        catch (Exception e)
        {
            Logger.LogError(
                e,
                "FSN: something went wrong while rejecting order with Id {OrderId}",
                order.Id
            );
        }
    }

    private async Task<SubOrderControlListDto?> GetDeliveryDetailsAsync(Guid orderId)
    {
        var baseQuery =
            from o in await _orderRepository.GetQueryableAsync()
            join so in await _subOrderRepository.GetQueryableAsync() on o.Id equals so.OrderId
            join r in await _recipientRepository.GetQueryableAsync()
                on so.RecipientId equals r.Id
                into recipientGroup
            from r in recipientGroup.DefaultIfEmpty()
            join c in await _countryRepository.GetQueryableAsync()
                on r.CountryId equals c.Id
                into countryGroup
            from c in countryGroup.DefaultIfEmpty()
            join sp in await _stateProvinceRepository.GetQueryableAsync()
                on r.StateProvinceId equals sp.Id
                into stateProvinceGroup
            from sp in stateProvinceGroup.DefaultIfEmpty()
            join dd in await _deliveryDetailRepository.GetQueryableAsync()
                on so.DeliveryDetailId equals dd.Id
                into deliveryDetailsGroup
            from dd in deliveryDetailsGroup.DefaultIfEmpty()
            where o.Id == orderId
            select new SubOrderControlListDto
            {
                DeliveryDate = dd != null ? dd.DeliveryToDate : null,
                OrderDate = o.CreationTime,
                DeliveryAddress = r != null ? r.Address1 : string.Empty,
                RecipientCity = r != null ? r.City : string.Empty,
                RecipientCountryCode = c != null ? c.ThreeLetterIsoCode : string.Empty,
                RecipientName = r != null ? r.FirstName + ' ' + r.LastName : string.Empty,
                RecipientPhoneNo = r != null ? r.PhoneNumber ?? string.Empty : string.Empty,
                RecipientPostalCode = r != null ? r.ZipCode : string.Empty,
                RecipientStateCode = sp != null ? sp.Abbreviation : string.Empty,
            };

        return await baseQuery.FirstOrDefaultAsync();
    }

    private static RequestEnvelope BuildTelefloraRequestEnvelope(
        WireServiceSetupDto wireServiceSetup
    )
    {
        return new RequestEnvelope
        {
            RequestHeader = new RequestHeader
            {
                Action = TelefloraUrl.ReceiveTransaction,
                MessageId = Guid.NewGuid(),
                Security = new TelefloraSecurity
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

    private static bool IsUniqueConstraintViolation(DbUpdateException ex)
    {
        const int error2601HResult = -2146232063;
        const int error2627HResult = -2146232059;

        return ex.InnerException?.HResult is error2601HResult or error2627HResult;
    }
}
