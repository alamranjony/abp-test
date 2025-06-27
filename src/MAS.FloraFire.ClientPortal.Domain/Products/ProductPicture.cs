using System;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.Products
{
    public class ProductPicture : AuditedEntity<Guid>, IMultiTenant
    {
        public Guid? TenantId { get; set; }

        public Guid ProductId { get; set; }

        public Guid PictureId { get; set; }

        public int DisplayOrder { get; set; }
    }
}
