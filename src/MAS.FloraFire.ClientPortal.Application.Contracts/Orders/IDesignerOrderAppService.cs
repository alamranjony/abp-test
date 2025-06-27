using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace MAS.FloraFire.ClientPortal.Orders;

public interface IDesignerOrderAppService : IApplicationService
{
    Task<PagedResultDto<DesignerSubOrderControlListDto>> GetAllDesignerOrdersAsync(
        FilterPagedAndSortedDesignerOrderListRequestDto filter
    );
    Task<SubOrderDto> GetAssignedAndCompletedSubOrderAsync(string subOrderNo);
    Task ChangeAssignedEmployeeAsync(int subOrderNo, string employeeId);
}
