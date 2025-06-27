using System;

namespace MAS.FloraFire.ClientPortal.SalesCommissions
{
    public class CreateUpdateCommissionOnLocalOrderDto
    {
        public Guid CommissionId { get; set; }
        public decimal LocalOrderMinValue { get; set; }
        public decimal LocalOrderMaxValue { get; set; }
        public decimal PayoutAmount { get; set; }
        public Guid? TenantId { get; set; }
    }    
}
