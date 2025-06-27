using System;
using Volo.Abp.Application.Dtos;

namespace MAS.FloraFire.ClientPortal.Products
{
    public class GetRecipeListDto : PagedAndSortedResultRequestDto
    {
        public Guid ProductId { get; set; }
    }
}