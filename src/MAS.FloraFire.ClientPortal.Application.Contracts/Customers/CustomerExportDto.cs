using System;
using Volo.Abp.Application.Dtos;

namespace MAS.FloraFire.ClientPortal.Customers;

public class CustomerExportDto : AuditedEntityDto<Guid>
{
    public string CustomerId { get; set; } = string.Empty;
    public string TenantName { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Address1 { get; set; } = string.Empty;
    public string? Address2 { get; set; }
    public string City { get; set; } = string.Empty;
    public string Zip { get; set; } = string.Empty;
    public Guid StateProvinceId { get; set; }
    public string StateProvince { get; set; } = string.Empty;
    public Guid CountryId { get; set; }
    public string Country { get; set; } = string.Empty;
    public bool IsWholeSale { get; set; }
    public bool IsOptDirectoryMarketing { get; set; }
    public Guid? StatusValueId { get; set; }
    public string Status { get; set; } = string.Empty;
    public Guid? AcctClassValueId { get; set; }
    public string AcctClassValue { get; set; } = string.Empty;
    public Guid? AcctManagerValueId { get; set; }
    public string AcctManagerValue { get; set; } = string.Empty;
    public string Fax { get; set; } = string.Empty;
    public bool TaxExempt { get; set; }
    public string? TaxCertificate { get; set; }
    public decimal Discount { get; set; }
    public Guid? InvoicePaymentSchedulerValueId { get; set; }
    public string InvoicePaymentSchedulerValue { get; set; } = string.Empty;
    public Guid? ARStatementInvoiceTypeValueId { get; set; }
    public string ARStatementInvoiceTypeValue { get; set; } = string.Empty;
    public Guid? ReferredByValueId { get; set; }
    public string ReferredByValue { get; set; } = string.Empty;
    public CustomerAccountType CustomerAccountType { get; set; }
    public Guid? StoreId { get; set; }
    public string Store { get; set; } = string.Empty;
    public decimal DiscountOnWireout { get; set; }
    public Guid? TermValueId { get; set; }
    public string TermValue { get; set; } = string.Empty;
    public Guid? PriceSheetCodeValueId { get; set; }
    public string PriceSheetCodeValue { get; set; } = string.Empty;
    public string CustomerReference { get; set; } = string.Empty;
    public string Comment { get; set; } = string.Empty;
    public DateTime AccountOpenDateTime { get; set; }
    public DateTime? LastStatementDate { get; set; }
    public DateTime? LastPurchaseDate { get; set; }
    public DateTime? LastPaymentDate { get; set; }
    public decimal YTDPayments { get; set; }
    public decimal LYTDPayments { get; set; }
    public decimal LifetimePayments { get; set; }
    public decimal LifetimeCreditLimit { get; set; }
    public decimal YTDAmount { get; set; }
    public decimal LYTDsalesAmount { get; set; }
    public decimal LifetimeSalesAmount { get; set; }
    public bool HasDeliveryCharge { get; set; }
    public decimal DeliveryCharge { get; set; }
    public required string Phone1 { get; set; }
    public string? Phone2 { get; set; }
    public string? Email { get; set; }
    public decimal PreviousMonthBalance { get; set; }
    public decimal UnbilledCharges { get; set; }
    public decimal BilledCharges { get; set; }
    public decimal MTDPayments { get; set; }
    public decimal MTDCredits { get; set; }
    public decimal TotalDue { get; set; }
    public decimal Balance30Days { get; set; }
    public decimal Balance60Days { get; set; }
    public decimal Balance90Days { get; set; }
    public decimal Balance120Days { get; set; }
    public decimal BalanceOver120Days { get; set; }
    public decimal UnappliedAmount { get; set; }
    public bool IsValidated { get; set; } = false;
    public bool IsConsistent { get; set; } = true;
}
