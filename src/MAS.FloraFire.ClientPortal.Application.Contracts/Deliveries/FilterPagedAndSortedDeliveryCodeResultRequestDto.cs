using Volo.Abp.Application.Dtos;

namespace MAS.FloraFire.ClientPortal.Deliveries;

public class FilterPagedAndSortedDeliveryCodeResultRequestDto : PagedAndSortedResultRequestDto
{
    public string? Code { get; set; }
    public int StatusCategoryId { get; set; }
}