using System;
using Volo.Abp.Application.Dtos;

namespace MAS.FloraFire.ClientPortal.ProductRecipes
{
    public class CreateUpdateProductRecipeDto : AuditedEntityDto<Guid>
    {
        public Guid? TenantId { get; set; }
        public Guid MasterProductId { get; set; }
        public Guid ProductId { get; set; }
        public decimal BasePrice { get; set; }
        public int Quantity { get; set; }
        public decimal TotalPrice { get; set; }
        public string? Comments { get; set; }
    }
}