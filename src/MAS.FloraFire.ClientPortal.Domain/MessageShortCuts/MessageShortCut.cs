using System;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.MessageShortCuts
{
    public class MessageShortCut : AuditedAggregateRoot<Guid>, IMultiTenant
    {
        public Guid? TenantId { get; set; }
        public required string ShortCut { get; set; }
        public required string Description { get; set; }
    }
}
