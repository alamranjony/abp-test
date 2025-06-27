using System;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.SalesCommissions
{
    public class Commission : AuditedEntity<Guid>, IMultiTenant
    {
        public Guid? EmployeeId { get; set; }
        public decimal PickupOrderAboveLimit { get; set; }
        public decimal PickupOrderBelowLimit { get; set; }
        public decimal OutgoingWireOrderBonusOver100Order { get; set; }
        public Guid? TenantId { get; set; }
    }    
}
