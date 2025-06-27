using Volo.Abp.Application.Dtos;

namespace MAS.FloraFire.ClientPortal.WireServiceShops
{
    public class GetWireShopListDto : PagedAndSortedResultRequestDto
    {
        public int? WireServiceId { get; set; } = 0;
    }
}
