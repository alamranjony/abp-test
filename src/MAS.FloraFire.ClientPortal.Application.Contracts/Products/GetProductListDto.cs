using Volo.Abp.Application.Dtos;

namespace MAS.FloraFire.ClientPortal.Products
{
    public class GetProductListDto : PagedAndSortedResultRequestDto
    {
        public string? Filter { get; set; }
    }
}
