using System;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.SalesCommissions
{
    public class CommissionOnWireOrder : AuditedEntity<Guid>, IMultiTenant
    {
        public Guid CommissionId { get; set; }
        public decimal WireOrderMinValue { get; set; }
        public decimal WireOrderMaxValue { get; set; }
        public decimal Commission { get; set; }
        public Guid? TenantId { get; set; }
    }    
}
