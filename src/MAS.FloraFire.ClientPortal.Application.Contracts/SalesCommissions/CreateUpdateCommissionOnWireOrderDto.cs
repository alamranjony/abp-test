using System;

namespace MAS.FloraFire.ClientPortal.SalesCommissions
{
    public class CreateUpdateCommissionOnWireOrderDto
    {
        public Guid CommissionId { get; set; }
        public decimal WireOrderMinValue { get; set; }
        public decimal WireOrderMaxValue { get; set; }
        public decimal Commission { get; set; }
        public Guid? TenantId { get; }
    }    
}
