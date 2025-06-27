using System.Collections.Generic;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Orders;
using Volo.Abp.Application.Services;

namespace MAS.FloraFire.ClientPortal.GlobalSearches;

public class GlobalSearchAppService : ApplicationService, IGlobalSearchAppService
{
    private readonly IOrderSearchRepository _orderInfoViewRepository;

    public GlobalSearchAppService(IOrderSearchRepository orderInfoViewRepository)
    {
        _orderInfoViewRepository = orderInfoViewRepository;
    }

    public async Task<List<GlobalOrderSearchResultListItemDto>> GetOrderSearchResults(
        GlobalSearchPagedResultRequestDto pagedResultRequestDto
    )
    {
        var orderInfoList = await _orderInfoViewRepository.GetOrderSearchResultsAsync(
            pagedResultRequestDto.SearchText,
            pagedResultRequestDto.FilterDateFrom,
            pagedResultRequestDto.FilterDateTo.AddDays(1).AddSeconds(-1)
        );
        var result = ObjectMapper.Map<
            List<OrderSummary>,
            List<GlobalOrderSearchResultListItemDto>
        >(orderInfoList);

        return result;
    }
}
