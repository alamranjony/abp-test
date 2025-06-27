using System.Collections.Generic;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Orders;
using Volo.Abp.Application.Services;

namespace MAS.FloraFire.ClientPortal.Reports;

public interface ISalesComparisonsReportAppService : IApplicationService
{
    Task<List<SubOrderControlListDto>> GenerateProductSalesByDeliveryTypeReportAsync(
        FilterPagedAndSortedOrderControlListResultRequestDto input
    );
    Task<ProductSalesComparisonsByCustomerReportDto> GenerateProductSalesComparisonByCustomerReportAsync(
        FilterPagedAndSortedOrderControlListResultRequestDto filterParams
    );
    Task<List<SubOrderControlListDto>> GenerateProductSalesComparisonsByOccasionReportAsync(
        FilterPagedAndSortedOrderControlListResultRequestDto filterParams
    );
    Task<List<SubOrderControlListDto>> GenerateProductSalesComparisonsBySalesPersonReportAsync(
        FilterPagedAndSortedOrderControlListResultRequestDto filterParams
    );
}
