using System;
using Volo.Abp;
using Volo.Abp.Domain.Entities;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.Values;

public class ValueType : AggregateRoot<Guid>, IMultiTenant, ISoftDelete
{
    public Guid? TenantId { get; set; }
    public string Name { get; set; }
    public bool IsActive { get; set; }
    public bool IsDeleted { get; set; }
}
