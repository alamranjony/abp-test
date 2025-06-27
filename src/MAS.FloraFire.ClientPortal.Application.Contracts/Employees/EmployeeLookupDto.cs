using System;
using Volo.Abp.Application.Dtos;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.Employees
{
    public class EmployeeLookupDto : FullAuditedEntityDto<Guid>, IMultiTenant
    {
        public Guid? TenantId { get; set; }
        public string DisplayName { get; set; } = string.Empty;
        public string EmployeeId { get; set; } = string.Empty;
    }
}
