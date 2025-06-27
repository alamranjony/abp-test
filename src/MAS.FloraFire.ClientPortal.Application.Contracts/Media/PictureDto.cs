using System;
using Volo.Abp.Application.Dtos;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.Media
{
    public class PictureDto : AuditedEntityDto<Guid>, IMultiTenant
    {
        public Guid? TenantId { get; set; }

        public string MimeType { get; set; }

        public string AltAttribute { get; set; }

        public string TitleAttribute { get; set; }
    }
}
