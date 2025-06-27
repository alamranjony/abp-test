using System;
using Volo.Abp.Application.Dtos;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.MessageShortCuts
{
    public class MessageShortCutDto : AuditedEntityDto<Guid>, IMultiTenant
    {
        public Guid? TenantId { get; set; }
        public required string ShortCut { get; set; }
        public required string Description { get; set; }
    }
}
