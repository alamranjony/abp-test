using System;
using Volo.Abp.Application.Dtos;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.OpeningBalances;

public class OpeningBalanceDto : EntityDto<Guid>, IMultiTenant
{
    public Guid? StoreId { get; set; }
    public Guid? UserId { get; set; }
    public decimal Balance { get; set; }
    public Guid? TenantId { get; set; }
}
