using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Shared;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace MAS.FloraFire.ClientPortal.Orders;

public interface IOrderAppService
    : ICrudAppService<OrderDto, Guid, FilterPagedAndSortedResultRequestDto, CreateUpdateOrderDto>
{
    public Task ApplyPaymentToOrderAsync(Guid orderId, ApplyPaymentDto applyPaymentDto);
    Task<OrderDto> ReOrderForCancelledOrderAsync(Guid orderId, OrderType orderType);
    Task<List<SubOrderControlListDto>> GenerateOrderReportAsync(
        FilterPagedAndSortedOrderControlListResultRequestDto input
    );
    Task<List<SubOrderControlListDto>> GenerateProductRankingReportAsync(
        FilterPagedAndSortedOrderControlListResultRequestDto input
    );
    Task<List<SubOrderControlListDto>> GenerateCustomerProductAnalysisReportAsync(
        FilterPagedAndSortedOrderControlListResultRequestDto input
    );
    Task<List<SubOrderControlListDto>> GenerateStoreSalesAnalysisReportAsync(
        FilterPagedAndSortedOrderControlListResultRequestDto input
    );
    Task<List<SubOrderControlListDto>> GenerateProductSalesComparisonsReportAsync(
        FilterPagedAndSortedOrderControlListResultRequestDto input
    );
    Task<List<SubOrderControlListDto>> GenerateProductSalesByOrderPlacementReportAsync(
        FilterPagedAndSortedOrderControlListResultRequestDto input
    );
    Task<List<SubOrderControlListDto>> GenerateProductTypeComparisonsReportAsync(
        FilterPagedAndSortedOrderControlListResultRequestDto input
    );

    Task<List<SubOrderControlListDto>> GenerateCustomerSalePerformanceReportAsync(
        FilterPagedAndSortedOrderControlListResultRequestDto filterParams
    );

    Task<bool> UnassignUserFromOrderIfExistsAsync(Guid userId);
    Task AssignUserToOrderAsync(Guid orderId, Guid userId);
    Task<PagedResultDto<LockedOrderDto>> GetLockedOrdersAsync(PagedAndSortedResultRequestDto input);
    Task UnassignUserFromOrdersAsync(Guid[] orderIds);
    Task CancelOrderAsync(Guid orderId, CancelOrderDto cancelOrderDto);
    Task ReplacementOrderAsync(Guid orderId, ReplacementOrderDto replacementOrderDto);
}
