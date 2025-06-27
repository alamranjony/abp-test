using System;
using System.Collections.Generic;
using MAS.FloraFire.ClientPortal.Common;
using MAS.FloraFire.ClientPortal.Deliveries;
using MAS.FloraFire.ClientPortal.OrderNotes;
using MAS.FloraFire.ClientPortal.Payment;
using MAS.FloraFire.ClientPortal.PaymentHistories;
using MAS.FloraFire.ClientPortal.ProductRecipes;
using MAS.FloraFire.ClientPortal.Products;
using MAS.FloraFire.ClientPortal.Recipients;
using MAS.FloraFire.ClientPortal.Reports;
using MAS.FloraFire.ClientPortal.StoreSpecificSettings.CardDesignSettings;
using MAS.FloraFire.ClientPortal.Transactions;

namespace MAS.FloraFire.ClientPortal.Orders;

public class SubOrderControlListDto
{
    public Guid OrderId { get; set; }
    public Guid SubOrderId { get; set; }
    public int OrderNumber { get; set; }
    public OrderType OrderType { get; set; }
    public string SalesRepresentative { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public string? Recipient { get; set; }
    public string? DeliveryAddress { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public Guid ProductId { get; set; }
    public decimal Amount { get; set; }
    public DateTime? DeliveryDate { get; set; }
    public OrderStatus OrderStatus { get; set; }
    public SubOrderDeliveryStatus SubOrderDeliveryStatus { get; set; }
    public OrderDeliveryStatus OrderDeliveryStatus { get; set; }
    public string? FulfillingStoreName { get; set; }
    public string? OriginalStoreName { get; set; }
    public string? OriginalStoreCode { get; set; }
    public OccasionCode OccasionCode { get; set; }
    public DeliveryCategory DeliveryCategory { get; set; }
    public DateTime OrderDate { get; set; }
    public string ProductCode { get; set; } = string.Empty;
    public string? ProductDescription { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal ExtendedPrice { get; set; }
    public int Quantity { get; set; }
    public int TotalQuantity { get; set; }
    public decimal TotalUnitPrice { get; set; }
    public decimal AvgUnitPrice { get; set; }
    public int? CustomerId { get; set; }
    public int TotalUnits { get; set; }
    public decimal RelayFee { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal DeliveryFee { get; set; }
    public Guid? OriginalStoreId { get; set; }
    public Guid ProductTypeValueId { get; set; }
    public Guid? DepartmentValueId { get; set; }
    public string ProductSku { get; set; } = string.Empty;
    public decimal TipAmount { get; set; }
    public DateTime? DeliveredDate { get; set; }
    public string ProductTypeValueName { get; set; } = string.Empty;
    public DateTime? CustomerCreationDate { get; set; }
    public string DepartmentValueName { get; set; } = string.Empty;
    public Guid? CancelReasonCode { get; set; }
    public string? CancelReasonDescription { get; set; }
    public DateTime? CancelDate { get; set; }
    public Guid? ReplaceReasonCode { get; set; }
    public bool IsCredit { get; set; }
    public string? EmployeeIdResponsibleCancellation { get; set; }
    public string? EmployeeNameResponsibleCancellation { get; set; }
    public string? AdditionalComment { get; set; }
    public decimal COGS { get; set; }
    public decimal GrossMargin { get; set; }
    public decimal Ptc { get; set; }
    public decimal UnitCost { get; set; }
    public string SalesRepresentativeId { get; set; } = string.Empty;
    public TransactionType? TransactionType { get; set; }
    public Guid EmployeeDepartmentValueId { get; set; }
    public string RecipientName { get; set; } = string.Empty;
    public string RecipientFullAddress { get; set; } = string.Empty;
    public string CustomerFullAddress { get; set; } = string.Empty;
    public string RecipientCity { get; set; } = string.Empty;
    public string CustomerCity { get; set; } = string.Empty;
    public string RecipientPhoneNo { get; set; } = string.Empty;
    public string CustomerPhoneNo { get; set; } = string.Empty;
    public PaymentMethod? PaymentMethod { get; set; }
    public DateTime? PostDate { get; set; }
    public Guid? AssignedUserId { get; set; }
    public bool IsSplitPayment { get; set; }
    public string? DeliveredDates { get; set; }
    public Guid? DiscountId { get; set; }
    public string DiscountCode { get; set; } = string.Empty;
    public string? DiscountDescription { get; set; }
    public decimal OrderTotal { get; set; }
    public ProductCategoryType? ProductCategoryType { get; set; }
    public List<SubOrderControlListDto> AddOns { get; set; } = [];
    public Guid? ReplacementReasonValueId { get; set; }
    public decimal SubTotal { get; set; }
    public PaymentStatus PaymentStatus { get; set; }
    public DeliveryType? DeliveryType { get; set; }
    public BusinessAnalysisReportCategory ReportCategory { get; set; }
    public string? RecipientCountryCode { get; set; }
    public string? RecipientPostalCode { get; set; }
    public string? RecipientStateCode { get; set; }
    public string? TransactionNumber { get; set; }
    public string? StoreAddress { get; set; }
    public List<PaymentHistoryDto> PaymentHistoriesDto { get; set; } = [];
    public string? DiscountType { get; set; }
    public string? TipType { get; set; }
    public Guid? TipTypeValueId { get; set; }
    public byte[]? Logo { get; set; }
    public string? InvoiceImage { get; set; }
    public Guid? CustomerPrimaryId { get; set; }
    public string? CardMessage { get; set; }
    public string? ReceiptInvoiceMessage { get; set; }
    public string? ReceiptTerms { get; set; }
    public string? CustomerPrimaryEmail { get; set; }
    public string? StorePhoneNumber { get; set; }
    public decimal ItemTax { get; set; }
    public decimal ItemDeliveryFee { get; set; }
    public decimal ItemDiscount { get; set; }
    public string? StoreEmail { get; set; }
    public decimal ChangeDueAmount { get; set; }
    public string? ReceiptMessage { get; set; }
    public Guid? ParentOrderId { get; set; }
    public string? StoreCity { get; set; }
    public string? StoreStateCode { get; set; }
    public string? StoreZipCode { get; set; }
    public string? StoreAddress1 { get; set; }
    public string? CustomerStateCode { get; set; }
    public string? CustomerZipCode { get; set; }
    public string? CustomerAddress1 { get; set; }
    public string? RecipientAddress1 { get; set; }
    public bool IsRecipeProduct { get; set; }
    public List<ProductRecipeDto> ProductRecipeDtoList { get; set; } = [];
    public List<OrderNoteDto> OrderNoteList { get; set; } = [];
    public int SubOrderNumber { get; set; }
    public DesignStatus DesignStatus { get; set; }
    public string? RecipientEmail { get; set; }
    public decimal LaborCost { get; set; }
    public CardDesignSettingDto? CardDesignSettingDto { get; set; }
    public bool IsPrintCardTemplateWithOrderCopy { get; set; }
    public string? DeliveryCategoryList { get; set; }
    public bool IsException { get; set; }
    public string? ExceptionReason { get; set; }
    public bool IsTaxExempt { get; set; }
    public decimal PaidAmount { get; set; }
    public string? ShopCode { get; set; }
    public string? ShopName { get; set; }
    public string? ShopPhone { get; set; }
    public WireService WireServiceType { get; set; }
}
