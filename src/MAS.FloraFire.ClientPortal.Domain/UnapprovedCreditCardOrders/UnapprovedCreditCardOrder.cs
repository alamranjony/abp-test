using System;
using Volo.Abp.Domain.Entities;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.UnapprovedCreditCardOrders;

public class UnapprovedCreditCardOrder : Entity<Guid>, IMultiTenant
{
    public Guid OrderId { get; set; }
    public Guid StoreId { get; set; }
    public Guid? TenantId { get; set; }
}
