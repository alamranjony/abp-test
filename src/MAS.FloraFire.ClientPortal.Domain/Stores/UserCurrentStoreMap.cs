using System;
using Volo.Abp.Domain.Entities;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.Stores;

public class UserCurrentStoreMap : Entity<Guid>, IMultiTenant
{
    public Guid UserId { get; set; }
    public Guid? StoreId { get; set; }
    public Guid? TenantId { get; set; }
}
