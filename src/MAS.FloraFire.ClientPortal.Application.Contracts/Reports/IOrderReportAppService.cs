using System.Collections.Generic;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Orders;
using Volo.Abp.Application.Services;

namespace MAS.FloraFire.ClientPortal.Reports;

public interface IOrderReportAppService : IApplicationService
{
    Task<List<SubOrderControlListDto>> GenerateOrderMasterListReportAsync(
        FilterPagedAndSortedOrderControlListResultRequestDto filterParams
    );
}
