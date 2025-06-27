using System;
using Volo.Abp.Application.Dtos;

namespace MAS.FloraFire.ClientPortal.ShopProducts;

public class ProductListRequestDto : PagedAndSortedResultRequestDto
{
    public Guid ShopId { get; set; }
}
