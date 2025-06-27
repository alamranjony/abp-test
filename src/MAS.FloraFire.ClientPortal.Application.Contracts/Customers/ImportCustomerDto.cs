using System;
using System.Collections.Generic;

namespace MAS.FloraFire.ClientPortal.Customers;

public class ImportCustomerDto
{
    public required string CustomerId { get; set; }
    public required string Name { get; set; }
    public required string Address1 { get; set; }
    public string? Address2 { get; set; }
    public required string Country { get; set; }
    public required string City { get; set; }
    public required string StateProvince { get; set; }
    public required string Zip { get; set; }
    public string? Fax { get; set; }
    public bool Wholesale { get; set; }
    public required string Phone1 { get; set; }
    public string? Phone2 { get; set; }
    public string? Email { get; set; }
    public required string StatusValue { get; set; }
    public required string AcctType { get; set; }
    public required string AcctClassValue { get; set; }
    public required string StoreId { get; set; }
    public string? TermValueId { get; set; }
    public bool TaxExempt { get; set; }
    public string? TaxCertificate { get; set; }
    public bool HasDeliveryCharge { get; set; }
    public decimal DeliveryCharge { get; set; }
    public decimal Discount { get; set; }
    public decimal LifetimeCreditLimit { get; set; }
    public DateTime AccountOpenDateTime { get; set; }
    public DateTime? LastStatementDate { get; set; }
    public DateTime? LastPurchaseDate { get; set; }
    public DateTime? LastPaymentDate { get; set; }
    public decimal YTDSalesAmount { get; set; }
    public decimal LYTDsalesAmount { get; set; }
    public decimal YTDPayments { get; set; }
    public decimal LYTDPayments { get; set; }
    public decimal LifetimeSalesAmount { get; set; }
    public decimal LifetimePayments { get; set; }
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
    public required string InvoicePaymentSchedulerValue { get; set; }
    public List<string> ErrorMessages { get; set; } = new();
}
