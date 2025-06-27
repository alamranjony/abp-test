using System;
using Volo.Abp.Application.Dtos;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.ProductRecipes
{
    public class ProductRecipeDto : AuditedEntityDto<Guid>, IMultiTenant
    {
        public Guid? TenantId { get; set; }
        public Guid MasterProductId { get; set; }
        public Guid ProductId { get; set; }
        public string? ProductCode { get; set; }
        public string? Description { get; set; }
        public decimal BasePrice { get; set; }
        public int Quantity { get; set; }
        public decimal TotalPrice { get; set; }
        public string? Comments { get; set; }
    }
}
