using System;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.Products;

public class ProductStoreMap : AuditedAggregateRoot<Guid>, IMultiTenant
{
    public Guid ProductId { get; set; }
    public Guid StoreId { get; set; }
    public int OnHandQuantity { get; set; }
    public int OnOrderQuantity { get; set; }
    public Guid? TenantId { get; set; }
}
