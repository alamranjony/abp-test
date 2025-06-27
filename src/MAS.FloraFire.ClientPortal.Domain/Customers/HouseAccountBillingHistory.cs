using System;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.Customers;

public class HouseAccountBillingHistory : FullAuditedAggregateRoot<Guid>, IMultiTenant
{
    public DateOnly DurationFrom { get; set; }
    public DateOnly DurationTill { get; set; }
    public decimal PreviousMonthBilledAmount { get; set; }
    public decimal PreviousMonthUnappliedAmount { get; set; }
    public decimal BilledCharge { get; set; }
    public decimal Balance { get; set; }
    public decimal CurrentAmount { get; set; }
    public decimal Balance30Days { get; set; }
    public decimal Balance60Days { get; set; }
    public decimal Balance90Days { get; set; }
    public decimal Balance120Days { get; set; }
    public decimal BalanceOver120Days { get; set; }
    public bool LateFeeChargeable { get; set; }

    public Guid CustomerHouseAccountId { get; set; }
    public Guid? TenantId { get; set; }
}
