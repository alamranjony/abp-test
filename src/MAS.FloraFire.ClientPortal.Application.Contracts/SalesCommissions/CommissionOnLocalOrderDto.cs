using System;
using Volo.Abp.Application.Dtos;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.SalesCommissions
{
    public class CommissionOnLocalOrderDto : AuditedEntityDto<Guid>, IMultiTenant
    {
        public Guid CommissionId { get; set; }
        public decimal LocalOrderMinValue { get; set; }
        public decimal LocalOrderMaxValue { get; set; }
        public decimal PayoutAmount { get; set; }
        public Guid? TenantId { get; set; }
    }    
}
