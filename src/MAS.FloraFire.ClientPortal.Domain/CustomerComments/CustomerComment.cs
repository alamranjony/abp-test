using System;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.CustomerComments
{
    public class CustomerComment : AuditedAggregateRoot<Guid>, IMultiTenant
    {
        public Guid? TenantId { get; set; }
        public required string Comment { get; set; }
        public Guid? CustomerId { get; set; }
        public bool CommentAsLocationNote { get; set; }
    }
}
