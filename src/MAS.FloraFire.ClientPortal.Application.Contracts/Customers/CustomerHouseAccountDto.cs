using System;
using Volo.Abp.Application.Dtos;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.Customers;

public class CustomerHouseAccountDto : AuditedEntityDto<Guid>, IMultiTenant
{
    public Guid CustomerId { get; set; }
    public decimal PreviousMonthBilledAmount { get; set; }
    public decimal UnBilledCharge { get; set; }
    public decimal BilledCharge { get; set; }
    public decimal Credit { get; set; }
    public decimal Payment { get; set; }
    public decimal Balance { get; set; }
    public decimal CurrentAmount { get; set; }
    public decimal CreditLimit { get; set; }
    public decimal UnAppliedAmount { get; set; }
    public decimal RemainingCreditAmount { get; set; }
    public Guid? TenantId { get; set; }
    public decimal Balance30Days { get; set; }
    public decimal Balance60Days { get; set; }
    public decimal Balance90Days { get; set; }
    public decimal Balance120Days { get; set; }
    public decimal BalanceOver120Days { get; set; }
    public decimal TotalChargeAmount { get; set; }
    public StatementBillingCycle StatementBillingCycle { get; set; }
    public bool LateFeeChargeable { get; set; }
    public Guid? TermsCodeId { get; set; }
}
