using System;
using Volo.Abp.Application.Dtos;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.Media
{
    public class PictureBinaryDto : AuditedEntityDto<Guid>, IMultiTenant
    {
        public Guid? TenantId { get; set; }

        public byte[] BinaryData { get; set; }

        public Guid PictureId { get; set; }
    }
}
