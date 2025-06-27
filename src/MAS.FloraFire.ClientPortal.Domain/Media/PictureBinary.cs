using System;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.Media
{
    public partial class PictureBinary : AuditedEntity<Guid>, IMultiTenant
    {
        public Guid? TenantId { get; set; }

        public byte[] BinaryData { get; set; }

        public Guid PictureId { get; set; }
    }
}
