using System;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.SalesCommissions
{
    public class CommissionOnLocalOrder : AuditedEntity<Guid>, IMultiTenant
    {
        public Guid CommissionId { get; set; }
        public decimal LocalOrderMinValue { get; set; }
        public decimal LocalOrderMaxValue { get; set; }
        public decimal PayoutAmount { get; set; }
        public Guid? TenantId { get; set; }
    }    
}
