using System;
using Volo.Abp;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.Customers;

public class CustomerCardHistory : AuditedAggregateRoot<Guid>, IMultiTenant, ISoftDelete
{
    public Guid CustomerId { get; set; }
    public Guid? TenantId { get; set; }
    public bool IsDeleted { get; set; }
    public string CardType { get; set; } = string.Empty;
    public string MaskedCardNumber { get; set; } = string.Empty;
    public string Token { get; set; } = string.Empty;
}
