using System;
using Volo.Abp.Domain.Entities;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.ProductRecipes
{
    public class ProductRecipe : AggregateRoot<Guid>, IMultiTenant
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