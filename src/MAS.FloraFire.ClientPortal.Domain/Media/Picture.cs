using MAS.FloraFire.ClientPortal.Pictures;
using System;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.Media
{
    public class Picture : AuditedEntity<Guid>, IMultiTenant
    {
        public Guid? TenantId { get; set; }

        public string? Name { get; set; }

        public string MimeType { get; set; }

        public PictureSizeType PictureSizeType { get; set; }

        public string AltAttribute { get; set; }

        public string TitleAttribute { get; set; }
    }
}
