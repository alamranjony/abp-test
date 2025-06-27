using System;
using System.Collections.Generic;
using Volo.Abp.Application.Dtos;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.SalesCommissions
{
    public class CommissionDto : AuditedEntityDto<Guid>, IMultiTenant
    {
        public Guid? EmployeeId { get; set; }
        public decimal PickupOrderAboveLimit { get; set; }
        public decimal PickupOrderBelowLimit { get; set; }
        public decimal OutgoingWireOrderBonusOver100Order { get; set; }
        public Guid? TenantId { get; set; }
        public IList<CommissionOnLocalOrderDto> CommissionOnLocalOrderDtos { get; set; } = [];
        public IList<CommissionOnWireOrderDto> CommissionOnWireOrderDtos { get; set; } = [];
    }    
}
