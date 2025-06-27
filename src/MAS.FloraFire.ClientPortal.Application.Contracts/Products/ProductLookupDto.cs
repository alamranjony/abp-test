using System;
using Volo.Abp.Application.Dtos;

namespace MAS.FloraFire.ClientPortal.Products
{
    public class ProductLookupDto : AuditedEntityDto<Guid>
    {
        public string ProductCode { get; set; } = string.Empty;
        public string Sku { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public decimal BasePrice { get; set; }
    }
}