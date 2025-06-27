using System;
using Volo.Abp.Application.Dtos;

namespace MAS.FloraFire.ClientPortal.Customers;

public class CustomerCardHistoryDto : AuditedEntityDto<Guid>
{
    public Guid CustomerId { get; set; }
    public Guid? TenantId { get; set; }
    public bool IsDeleted { get; set; }
    public string CardType { get; set; } = string.Empty;
    public string MaskedCardNumber { get; set; } = string.Empty;
    public string Token { get; set; } = string.Empty;
}
