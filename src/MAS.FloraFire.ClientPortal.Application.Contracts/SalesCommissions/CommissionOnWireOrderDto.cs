using System;
using Volo.Abp.Application.Dtos;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.SalesCommissions
{
    public class CommissionOnWireOrderDto : AuditedEntityDto<Guid>, IMultiTenant
    {
        public Guid CommissionId { get; set; }
        public decimal WireOrderMinValue { get; set; }
        public decimal WireOrderMaxValue { get; set; }
        public decimal Commission { get; set; }
        public Guid? TenantId { get; }
    }    
}
