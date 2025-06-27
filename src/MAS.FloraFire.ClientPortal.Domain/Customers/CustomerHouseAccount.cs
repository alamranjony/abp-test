using System;
using System.Collections.Generic;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.Customers;

public class CustomerHouseAccount : FullAuditedAggregateRoot<Guid>, IMultiTenant
{
    public Guid CustomerId { get; set; }
    public decimal PreviousMonthBilledAmount { get; set; }
    public decimal PreviousMonthUnappliedAmount { get; set; }
    public decimal UnBilledCharge { get; set; }
    public decimal BilledCharge { get; set; }
    public decimal Credit { get; set; }
    public decimal Payment { get; set; }
    public decimal Balance { get; set; }
    public decimal RemainingCreditAmount { get; set; }
    public decimal CreditLimit { get; set; }
    public decimal UnAppliedAmount { get; set; }
    public decimal Balance30Days { get; set; }
    public decimal Balance60Days { get; set; }
    public decimal Balance90Days { get; set; }
    public decimal Balance120Days { get; set; }
    public decimal BalanceOver120Days { get; set; }
    public StatementBillingCycle StatementBillingCycle { get; set; }
    public bool LateFeeChargeable { get; set; }
    public Guid? TermsCodeId { get; set; }
    public List<HouseAccountBillingHistory> HouseAccountBillingHistories { get; set; } = [];
    public Guid? TenantId { get; set; }
}
