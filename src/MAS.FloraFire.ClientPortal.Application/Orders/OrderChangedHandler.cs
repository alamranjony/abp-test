using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Common;
using MAS.FloraFire.ClientPortal.CorporateSettings;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Domain.Entities.Events;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.EventBus;
using Volo.Abp.Timing;

namespace MAS.FloraFire.ClientPortal.Orders;

public class OrderChangedHandler
    : ILocalEventHandler<EntityChangedEventData<Order>>,
        ITransientDependency
{
    private readonly IRepository<SubOrder> _subOrderRepository;
    private readonly ICorporateSettingAppService _corporateSettingAppService;
    private readonly IClock _clock;

    public OrderChangedHandler(
        IRepository<SubOrder, Guid> subOrderRepository,
        ICorporateSettingAppService corporateSettingAppService,
        IClock clock
    )
    {
        _subOrderRepository = subOrderRepository;
        _corporateSettingAppService = corporateSettingAppService;
        _clock = clock;
    }

    public async Task HandleEventAsync(EntityChangedEventData<Order> eventData)
    {
        var order = eventData.Entity;

        if (
            !await _corporateSettingAppService.IsDesignModuleActiveAsync()
            || CommonHelper.IsDesignModuleNotApplicable(order.OrderType)
            || order.OrderStatus == OrderStatus.Abandoned
        )
            return;

        DateTime currentTime = _clock.Now;
        int cutOffTime = await _corporateSettingAppService.GetOrderCutOffTimeAsync();
        var subOrders = await _subOrderRepository.GetListAsync(x => x.OrderId == order.Id);

        switch (order.OrderStatus)
        {
            case OrderStatus.InProgress
                when currentTime < order.CreationTime.AddMinutes(cutOffTime):
                UpdateSubOrderStatus(
                    subOrders,
                    DesignStatus.UnPrint,
                    SubOrderDeliveryStatus.PackageNotReady
                );
                break;
            case OrderStatus.Review:
                foreach (var subOrder in subOrders)
                {
                    subOrder.DeliveryStatus = SubOrderDeliveryStatus.PackageNotReady;
                }
                break;
            default:
                foreach (var subOrder in subOrders)
                {
                    if (
                        subOrder.DesignStatus == DesignStatus.Review
                        && order.OrderStatus != OrderStatus.Review
                    )
                    {
                        subOrder.DesignStatus = DesignStatus.UnPrint;
                    }

                    subOrder.DeliveryStatus = GetSubOrderDeliveryStatus(
                        subOrder.DeliveryCategory,
                        subOrder.DesignStatus
                    );

                    if (order.OrderStatus == OrderStatus.Complete)
                        subOrder.DeliveryStatus = SubOrderDeliveryStatus.Delivered;
                }
                break;
        }

        foreach (var subOrder in order.SubOrders)
        {
            if (
                subOrder.DeliveryCategory == DeliveryCategory.CarryOut
                && subOrder.DesignStatus == DesignStatus.UnPrint
            )
            {
                subOrder.DeliveredDate = null;
            }
        }

        await _subOrderRepository.UpdateManyAsync(subOrders);
    }

    private void UpdateSubOrderStatus(
        List<SubOrder> subOrders,
        DesignStatus designStatus,
        SubOrderDeliveryStatus deliveryStatus
    )
    {
        foreach (var subOrder in subOrders)
        {
            subOrder.DesignStatus = designStatus;
            subOrder.DeliveryStatus = deliveryStatus;
        }
    }

    private static SubOrderDeliveryStatus GetSubOrderDeliveryStatus(
        DeliveryCategory category,
        DesignStatus designStatus
    )
    {
        if (designStatus != DesignStatus.Complete)
            return SubOrderDeliveryStatus.PackageNotReady;

        return category switch
        {
            DeliveryCategory.CarryOut => SubOrderDeliveryStatus.Delivered,
            DeliveryCategory.WillCall => SubOrderDeliveryStatus.ToBePickedUp,
            _ => SubOrderDeliveryStatus.ToBeDelivered,
        };
    }
}
