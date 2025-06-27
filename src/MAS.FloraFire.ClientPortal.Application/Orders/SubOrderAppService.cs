using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Common;
using MAS.FloraFire.ClientPortal.Deliveries;
using MAS.FloraFire.ClientPortal.DeliveryManagement;
using MAS.FloraFire.ClientPortal.Localization;
using MAS.FloraFire.ClientPortal.Logs;
using MAS.FloraFire.ClientPortal.OrderNotes;
using MAS.FloraFire.ClientPortal.Products;
using MAS.FloraFire.ClientPortal.Recipients;
using MAS.FloraFire.ClientPortal.Services;
using MAS.FloraFire.ClientPortal.Shared;
using MAS.FloraFire.ClientPortal.Shops;
using MAS.FloraFire.ClientPortal.Stores;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Volo.Abp;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Uow;

namespace MAS.FloraFire.ClientPortal.Orders;

public class SubOrderAppService
    : CrudAppService<
        SubOrder,
        SubOrderDto,
        Guid,
        FilterPagedAndSortedResultRequestDto,
        CreateUpdateSubOrderDto
    >,
        ISubOrderAppService
{
    private readonly IRepository<SubOrder, Guid> _subOrderRepository;
    private readonly IRepository<Store, Guid> _storeRepository;
    private readonly IRepository<Recipient, Guid> _recipientRepository;
    private readonly IRepository<DeliveryDetail, Guid> _recipientDeliveryDetailRepository;
    private readonly IRecipientPersonalizationAppService _recipientPersonalizationAppService;
    private readonly IOrderNoteAppService _orderNoteAppService;
    private readonly IAuditLogAppService _auditLogAppService;
    private readonly IUnitOfWorkManager _uowManager;
    private readonly IStringLocalizer<ClientPortalResource> _stringLocalizer;
    private readonly IDeliverySlotAppService _deliverySlotAppService;
    private readonly IRepository<DeliverySlotSubOrderMap, Guid> _deliverySlotSubOrderMapRepository;
    private readonly IStoreContextService _storeContextService;
    private readonly IRepository<Shop, Guid> _shopRepository;
    private readonly IProductStockAppService _productStockAppService;
    private readonly IRepository<Order, Guid> _orderRepository;

    public SubOrderAppService(
        IRepository<SubOrder, Guid> subOrderRepository,
        IRepository<Recipient, Guid> recipientRepository,
        IRepository<DeliveryDetail, Guid> recipientDeliveryDetailRepository,
        IRecipientPersonalizationAppService recipientPersonalizationAppService,
        IOrderNoteAppService orderNoteAppService,
        IAuditLogAppService auditLogAppService,
        IUnitOfWorkManager uowManager,
        IStringLocalizer<ClientPortalResource> stringLocalizer,
        IDeliverySlotAppService deliverySlotAppService,
        IRepository<DeliverySlotSubOrderMap, Guid> deliverySlotSubOrderMapRepository,
        IStoreContextService storeContextService,
        IRepository<Shop, Guid> shopRepository,
        IProductStockAppService productStockAppService,
        IRepository<Order, Guid> orderRepository,
        IRepository<Store, Guid> storeRepository
    )
        : base(subOrderRepository)
    {
        _subOrderRepository = subOrderRepository;
        _recipientRepository = recipientRepository;
        _recipientDeliveryDetailRepository = recipientDeliveryDetailRepository;
        _recipientPersonalizationAppService = recipientPersonalizationAppService;
        _orderNoteAppService = orderNoteAppService;
        _auditLogAppService = auditLogAppService;
        _uowManager = uowManager;
        _stringLocalizer = stringLocalizer;
        _deliverySlotAppService = deliverySlotAppService;
        _deliverySlotSubOrderMapRepository = deliverySlotSubOrderMapRepository;
        _storeContextService = storeContextService;
        _shopRepository = shopRepository;
        _productStockAppService = productStockAppService;
        _orderRepository = orderRepository;
        _storeRepository = storeRepository;
    }

    public async Task<List<SubOrderDto>> CreateManyAsync(
        List<CreateUpdateSubOrderDto> CreateUpdateSubOrderDtos
    )
    {
        var subOrders = ObjectMapper.Map<List<CreateUpdateSubOrderDto>, List<SubOrder>>(
            CreateUpdateSubOrderDtos
        );
        await _subOrderRepository.InsertManyAsync(subOrders);

        var subOrderDtos = ObjectMapper.Map<List<SubOrder>, List<SubOrderDto>>(subOrders);

        await _orderNoteAppService.InsertManySubOrderNoteAsync(subOrderDtos);

        var adjustProductStockDtos =
            await _productStockAppService.PrepareProductStockAdjustmentDtoList(subOrderDtos);
        await _productStockAppService.UpdateProductStockAsync(
            adjustProductStockDtos,
            OrderStatus.Abandoned
        );

        return subOrderDtos;
    }

    public async Task<ShippingDetailsDto> SetShippingDetails(
        Guid subOrderId,
        CreateUpdateShippingDetailsDto createUpdateShippingDetailsDto
    )
    {
        using (var uow = _uowManager.Begin())
        {
            var subOrderQuery = await _subOrderRepository.GetQueryableAsync();
            var subOrder = await subOrderQuery.FirstOrDefaultAsync(x => x.Id == subOrderId);

            if (subOrder is null)
                throw new UserFriendlyException(_stringLocalizer["SubOrder:NotFoundException"]);

            var deliveryDetail = await HandleDeliveryDetailAsync(createUpdateShippingDetailsDto);
            var recipient = await HandleRecipientAsync(createUpdateShippingDetailsDto);

            subOrder.RecipientId = recipient?.Id;
            subOrder.DeliveryDetailId = deliveryDetail?.Id;
            subOrder.IsCarryOut =
                createUpdateShippingDetailsDto.DeliveryCategory == DeliveryCategory.CarryOut;
            subOrder.IsWillPickup =
                createUpdateShippingDetailsDto.DeliveryCategory == DeliveryCategory.WillCall;

            var wireServiceId = createUpdateShippingDetailsDto
                .CreateUpdateRecipientDeliveryDetailDto
                ?.WireServiceId;

            if (wireServiceId is not null && wireServiceId != 0)
            {
                subOrder.IsWireServiceOrder = true;
                subOrder.WireService = (WireService)wireServiceId;
            }

            var personalizationDtos =
                await _recipientPersonalizationAppService.UpdateRecipientPersonalizationsBySubOrderIdAsync(
                    subOrderId,
                    createUpdateShippingDetailsDto.CreateUpdateRecipientPersonalizationDtos
                );
            if (deliveryDetail is not null)
                await MapSubOrderToDeliverySlot(
                    createUpdateShippingDetailsDto,
                    subOrderId,
                    deliveryDetail.DeliveryFromDate
                );
            await uow.CompleteAsync();

            return new ShippingDetailsDto
            {
                RecipientDto = ObjectMapper.Map<Recipient, RecipientDto>(recipient!),
                DeliveryDetailsDto = ObjectMapper.Map<DeliveryDetail, RecipientDeliveryDetailDto>(
                    deliveryDetail!
                ),
                RecipientPersonalizationDtos = personalizationDtos,
            };
        }
    }

    private async Task<DeliveryDetail?> HandleDeliveryDetailAsync(
        CreateUpdateShippingDetailsDto createUpdateShippingDetailsDto
    )
    {
        if (
            createUpdateShippingDetailsDto.DeliveryCategory != DeliveryCategory.WillCall
            && createUpdateShippingDetailsDto.DeliveryCategory != DeliveryCategory.Recipient
        )
            return null;

        DeliveryDetail? deliveryDetail = default;

        Guid? deliverySlotId = null;
        if (createUpdateShippingDetailsDto.DeliveryCategory == DeliveryCategory.Recipient)
            deliverySlotId = await HandleDeliverySlotAsync(createUpdateShippingDetailsDto);

        if (createUpdateShippingDetailsDto.DeliveryDetailsId is null)
        {
            deliveryDetail = ObjectMapper.Map<
                CreateUpdateRecipientDeliveryDetailDto,
                DeliveryDetail
            >(createUpdateShippingDetailsDto.CreateUpdateRecipientDeliveryDetailDto!);
            deliveryDetail.DeliverySlotId = deliverySlotId;

            await _recipientDeliveryDetailRepository.InsertAsync(deliveryDetail);
            return deliveryDetail;
        }

        deliveryDetail = await _recipientDeliveryDetailRepository.FindAsync(x =>
            x.Id == createUpdateShippingDetailsDto.DeliveryDetailsId
        );

        if (deliveryDetail is null)
            throw new UserFriendlyException("Delivery Details does not exist");

        ObjectMapper.Map(
            createUpdateShippingDetailsDto.CreateUpdateRecipientDeliveryDetailDto,
            deliveryDetail
        );

        deliveryDetail.DeliverySlotId = deliverySlotId;

        await _recipientDeliveryDetailRepository.UpdateAsync(deliveryDetail);
        return deliveryDetail;
    }

    private async Task<Recipient?> HandleRecipientAsync(
        CreateUpdateShippingDetailsDto createUpdateShippingDetailsDto
    )
    {
        if (createUpdateShippingDetailsDto.DeliveryCategory != DeliveryCategory.Recipient)
            return null;

        Recipient? recipient = default;
        if (createUpdateShippingDetailsDto.RecipientId is null)
        {
            recipient = ObjectMapper.Map<CreateUpdateRecipientDto, Recipient>(
                createUpdateShippingDetailsDto.CreateUpdateRecipientDto!
            );

            await _recipientRepository.InsertAsync(recipient);
            return recipient;
        }

        recipient = await _recipientRepository.FindAsync(x =>
            x.Id == createUpdateShippingDetailsDto.RecipientId
        );

        if (recipient is null)
            throw new UserFriendlyException("Recipient does not exist");

        ObjectMapper.Map(createUpdateShippingDetailsDto.CreateUpdateRecipientDto, recipient);
        await _recipientRepository.UpdateAsync(recipient);

        return recipient;
    }

    public async Task DeleteManyAsync(List<Guid> subOrderIds)
    {
        var subOrders = await _subOrderRepository.GetListAsync(x => subOrderIds.Contains(x.Id));
        var subOrderDtos = ObjectMapper.Map<List<SubOrder>, List<SubOrderDto>>(subOrders);

        var adjustProductStockDtos =
            await _productStockAppService.PrepareProductStockAdjustmentDtoList(subOrderDtos);
        await _productStockAppService.UpdateProductStockAsync(
            adjustProductStockDtos,
            OrderStatus.Cancelled
        );
        await _subOrderRepository.DeleteDirectAsync(subOrder => subOrderIds.Contains(subOrder.Id));
    }

    public override async Task<SubOrderDto> CreateAsync(CreateUpdateSubOrderDto input)
    {
        var currentStore = await _storeContextService.GetCurrentStoreAsync();
        if (currentStore is null)
            throw new UserFriendlyException("Store not specified");
        input.StoreId = currentStore.Id;

        var subOrderDto = await base.CreateAsync(input);

        await _orderNoteAppService.CreateSubOrderNoteAsync(subOrderDto);

        await _auditLogAppService.InsertAuditLogAsync(
            LogTypes.AuditLogType.Order,
            "Suborder Created",
            "SubOrder",
            subOrderDto.Id
        );

        var adjustProductStockDtos =
            await _productStockAppService.PrepareProductStockAdjustmentDtoList(
                new List<SubOrderDto> { subOrderDto }
            );
        await _productStockAppService.UpdateProductStockAsync(
            adjustProductStockDtos,
            OrderStatus.Abandoned
        );

        return subOrderDto;
    }

    public async Task<ShippingDetailsDto> GetShippingDetailsBySubOrderId(Guid subOrderId)
    {
        var query = await Repository.GetQueryableAsync();
        var subOrder = await query
            .Include(x => x.Recipient)
            .Include(x => x.DeliveryDetail)
            .FirstOrDefaultAsync(x => x.Id == subOrderId);

        if (subOrder is null)
            throw new UserFriendlyException("Suborder not found");

        var personalizationDtos =
            await _recipientPersonalizationAppService.GetPersonalizationsBySubOrderIdAsync(
                subOrderId
            );

        return new ShippingDetailsDto
        {
            RecipientDto = ObjectMapper.Map<Recipient, RecipientDto>(subOrder.Recipient!),
            DeliveryDetailsDto = ObjectMapper.Map<DeliveryDetail, RecipientDeliveryDetailDto>(
                subOrder.DeliveryDetail!
            ),
            RecipientPersonalizationDtos = personalizationDtos,
        };
    }

    public async Task DeleteShippingDetails(Guid subOrderId)
    {
        var subOrder = await Repository.FindAsync(subOrderId);
        if (subOrder is null)
            throw new UserFriendlyException("Suborder not found");

        await _recipientPersonalizationAppService.DeleteBySubOrderIdAsync(subOrderId);

        if (
            subOrder.DeliveryCategory == DeliveryCategory.WillCall
            && subOrder.DeliveryDetailId.HasValue
        )
        {
            await _recipientDeliveryDetailRepository.DeleteAsync(x =>
                x.Id == subOrder.DeliveryDetailId.Value
            );

            subOrder.IsWillPickup = false;
            subOrder.RecipientId = null;
        }

        subOrder.IsCarryOut = false;
    }

    public async Task UpdateSubOrderQuantityAsync(Guid subOrderId, int quantity)
    {
        var query = await Repository.GetQueryableAsync();
        var subOrder = await query.FirstOrDefaultAsync(x => x.Id == subOrderId);
        if (subOrder is null)
            throw new UserFriendlyException(_stringLocalizer["SubOrder:NotFoundException"]);

        var currentQuantity = subOrder.Qty;
        subOrder.Qty = quantity;

        if (currentQuantity > 0)
            await UpdateProductStockAsync(subOrder, currentQuantity);
    }

    private async Task UpdateProductStockAsync(SubOrder subOrder, int currentQuantity)
    {
        var subOrders = new List<SubOrder> { subOrder };
        var subOrderDtos = ObjectMapper.Map<List<SubOrder>, List<SubOrderDto>>(subOrders);

        var productStockDtoLists =
            await _productStockAppService.PrepareProductStockAdjustmentDtoList(
                subOrderDtos,
                currentQuantity
            );

        await _productStockAppService.UpdateProductStockAsync(
            productStockDtoLists,
            OrderStatus.Abandoned
        );
    }

    public async Task UpdateSubOrderDetailsAsync(
        Guid subOrderId,
        UpdateSubOrderDetailsDto updateSubOrderDetailsDto
    )
    {
        var subOrder = await Repository.FindAsync(subOrderId);
        if (subOrder is null)
            throw new UserFriendlyException(_stringLocalizer["SubOrder:NotFoundException"]);

        subOrder.OrderDetails = updateSubOrderDetailsDto.OrderDetails;
    }

    public async Task<List<SubOrderDto>> GetSubOrdersByDeliveryDateAsync(
        DateTime deliveryDate,
        List<Guid> storeIds
    )
    {
        DateTime dateOnly = DateTime.SpecifyKind(deliveryDate.Date, DateTimeKind.Unspecified);

        var subOrderQuery = await _subOrderRepository.GetQueryableAsync();
        var storeQuery = await _storeRepository.GetQueryableAsync();
        var deliveryDetailQuery = await _recipientDeliveryDetailRepository.GetQueryableAsync();
        var deliverySlotSubOrderMapQuery =
            await _deliverySlotSubOrderMapRepository.GetQueryableAsync();

        var objCombined = await (
            from subOrder in subOrderQuery.AsNoTracking()
            join store in storeQuery.AsNoTracking() on subOrder.StoreId equals store.Id
            where storeIds.Contains(store.Id)
            join deliveryDetail in deliveryDetailQuery.AsNoTracking()
                on subOrder.DeliveryDetailId equals deliveryDetail.Id
            join slotMap in deliverySlotSubOrderMapQuery.AsNoTracking()
                on subOrder.Id equals slotMap.SubOrderId
                into slotMapGroup
            from slotMap in slotMapGroup.DefaultIfEmpty()
            where deliveryDetail.DeliveryFromDate.Date == dateOnly
            select new
            {
                SubOrder = subOrder,
                DeliveryDetail = deliveryDetail,
                DeliverySlotId = slotMap.SlotId,
            }
        ).ToListAsync();

        var subOrderDtos = objCombined
            .Select(x =>
            {
                var subOrderDto = ObjectMapper.Map<SubOrder, SubOrderDto>(x.SubOrder);
                subOrderDto.DeliveryDetail = ObjectMapper.Map<DeliveryDetail, DeliveryDetailsDto>(
                    x.DeliveryDetail
                );
                subOrderDto.DeliveryDetail.DeliverySlotId = x.DeliverySlotId;
                return subOrderDto;
            })
            .DistinctBy(x => x.Id)
            .ToList();

        return subOrderDtos;
    }

    private async Task MapSubOrderToDeliverySlot(
        CreateUpdateShippingDetailsDto createUpdateShippingDetailsDto,
        Guid subOrderId,
        DateTime deliveryDate
    )
    {
        if (createUpdateShippingDetailsDto.DeliveryCategory != DeliveryCategory.Recipient)
            return;

        if (createUpdateShippingDetailsDto.CreateUpdateRecipientDeliveryDetailDto != null)
        {
            var deliverySlotId = await HandleDeliverySlotAsync(createUpdateShippingDetailsDto);
            await _deliverySlotAppService.MapDeliverySlotToSubOrderAsync(
                deliverySlotId,
                subOrderId,
                deliveryDate
            );
        }
    }

    private async Task<Guid> HandleDeliverySlotAsync(
        CreateUpdateShippingDetailsDto createUpdateShippingDetailsDto
    )
    {
        var deliveryDate = createUpdateShippingDetailsDto
            .CreateUpdateRecipientDeliveryDetailDto!
            .DeliveryFromDate;

        var deliveryZoneId = createUpdateShippingDetailsDto
            .CreateUpdateRecipientDeliveryDetailDto!
            .DeliveryZoneId;

        var deliveryType = createUpdateShippingDetailsDto
            .CreateUpdateRecipientDeliveryDetailDto!
            .DeliveryType;

        return await _deliverySlotAppService.FindDeliverySlotByZoneIdAndModeIdAsync(
            deliveryDate,
            deliveryZoneId,
            deliveryType
        );
    }

    public async Task SetSubOrdersToBeDeliveredAsync(List<Guid> subOrderIds)
    {
        await SetSubOrderDeliveryStatusBySubOrderIdsAsync(
            subOrderIds,
            SubOrderDeliveryStatus.ToBeDelivered
        );
    }

    public async Task SetSubOrdersOnRouteAsync(List<Guid> subOrderIds)
    {
        await SetSubOrderDeliveryStatusBySubOrderIdsAsync(
            subOrderIds,
            SubOrderDeliveryStatus.Route
        );
    }

    public async Task SetSubOrdersOutOnDeliveryAsync(List<Guid> subOrderIds)
    {
        await SetSubOrderDeliveryStatusBySubOrderIdsAsync(
            subOrderIds,
            SubOrderDeliveryStatus.OutOnDelivery
        );
    }

    public async Task SetSubOrdersAlreadyDeliveredAsync(List<Guid> subOrderIds)
    {
        await SetSubOrderDeliveryStatusBySubOrderIdsAsync(
            subOrderIds,
            SubOrderDeliveryStatus.Delivered
        );
    }

    private async Task SetSubOrderDeliveryStatusBySubOrderIdsAsync(
        List<Guid> subOrderIds,
        SubOrderDeliveryStatus subOrderDeliveryStatus
    )
    {
        var subOrders = await _subOrderRepository.GetListAsync(x => subOrderIds.Contains(x.Id));
        subOrders.ForEach(x => x.DeliveryStatus = subOrderDeliveryStatus);
        await _subOrderRepository.UpdateManyAsync(subOrders);
    }

    public async Task UpdatePhoneOutOrderTypeAsync(
        Guid subOrderId,
        WireService wireService,
        Guid shopId
    )
    {
        var subOrder = await Repository.FirstOrDefaultAsync(x => x.Id == subOrderId);
        if (subOrder is null)
            throw new UserFriendlyException(_stringLocalizer["SubOrder:NotFoundException"]);

        var shop = await _shopRepository.GetAsync(s =>
            s.Id == shopId && s.WireServiceId == wireService
        );
        if (shop is null)
            throw new UserFriendlyException(_stringLocalizer["Shop:ShopNotFoundException"]);

        subOrder.WireService = wireService;
        subOrder.ShopId = shopId;

        await Repository.UpdateAsync(subOrder);
    }

    public async Task UpdateSubOrdersStatusAsync(UpdateSubOrderStatusDto updateSubOrderDetailsDtos)
    {
        if (!updateSubOrderDetailsDtos.SubOrderIds.Any())
            return;

        var subOrderIds = updateSubOrderDetailsDtos.SubOrderIds;
        var subOrders = await _subOrderRepository.GetListAsync(s => subOrderIds.Contains(s.Id));
        foreach (var subOrder in subOrders)
        {
            subOrder.DeliveryStatus = SubOrderDeliveryStatus.Delivered;
            subOrder.DeliveredDate = updateSubOrderDetailsDtos.DeliveredDate;
            subOrder.PickupPersonName = updateSubOrderDetailsDtos.PickUpPerson;
        }

        var orderQuery = await _orderRepository.GetQueryableAsync();
        var order = await orderQuery
            .Include(x => x.SubOrders)
            .FirstOrDefaultAsync(x => x.Id == subOrders[0].OrderId);

        if (order is null)
            throw new UserFriendlyException(_stringLocalizer["Order:NotFoundException"]);

        var orderSubOrderIds = order.SubOrders.Select(x => x.Id).ToHashSet();
        var updatedSubOrderIdsSet = subOrders.Select(s => s.Id).ToHashSet();
        bool allSubOrdersMatched = orderSubOrderIds.SetEquals(updatedSubOrderIdsSet);

        bool isAllSubOrderDelivered = order.SubOrders.All(x =>
            x.DeliveryStatus == SubOrderDeliveryStatus.Delivered
        );

        if (isAllSubOrderDelivered)
        {
            order.DeliveryStatus = OrderDeliveryStatus.Delivered;
            if (order.PaymentStatus == PaymentStatus.Paid)
                order.OrderStatus = OrderStatus.Complete;
        }

        await _subOrderRepository.UpdateManyAsync(subOrders);
        await _orderRepository.UpdateAsync(order);
    }

    public async Task UpdateSubOrdersDesignStatusAsync(List<Guid> subOrderIds)
    {
        if (subOrderIds == null || subOrderIds.Count == 0)
            return;

        var subOrders = await _subOrderRepository.GetListAsync(s => subOrderIds.Contains(s.Id));
        if (!subOrders.Any())
            return;

        bool hasUpdates = false;
        foreach (var item in subOrders)
        {
            if (item.DesignStatus != DesignStatus.Print)
            {
                item.DesignStatus = DesignStatus.Print;
                hasUpdates = true;
            }
        }

        if (hasUpdates)
            await _subOrderRepository.UpdateManyAsync(subOrders);
    }
}
