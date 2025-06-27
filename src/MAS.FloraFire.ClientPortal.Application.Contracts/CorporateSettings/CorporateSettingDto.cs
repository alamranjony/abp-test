using System;
using System.Collections.Generic;
using Volo.Abp.Application.Dtos;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.CorporateSettings;

public class CorporateSettingDto : AuditedEntityDto<Guid>, IMultiTenant
{
    public Guid? TenantId { get; }
    public int WireOutOrderHoldTime { get; set; }
    public bool PrintRawCommMessage { get; set; }
    public GeoCodingPreferenceType GeocodingPreferenceType { get; set; }
    public int UpdateQuantityCommittedDays { get; set; }
    public int PasswordResetDays { get; set; }
    public int ReturnWindowDays { get; set; }
    public bool AllowCod { get; set; }
    public bool AllowCashOrderEdits { get; set; }
    public long StartingCustomerId { get; set; }
    public long StartingOrderId { get; set; }
    public PrintNoteCardType PrintNoteCardType { get; set; }
    public decimal ReturnedCheckFee { get; set; }
    public int CreditStatusNotAllowedToCharge { get; set; }
    public Guid FulfillingStoreId { get; set; }
    public InventoryTrackingType InventoryTrackingType { get; set; }
    public bool ApplyCreditCardSetupToAllStores { get; set; }
    public decimal RelayFee { get; set; }
    public decimal OverseasRelayFee { get; set; }
    public decimal WireOutDeliveryFee { get; set; }
    public bool TaxOnDelivery { get; set; }
    public bool TaxOnRelay { get; set; }
    public decimal SalesTaxPercentage { get; set; }
    public bool FuneralRequired { get; set; }
    public bool HospitalRequired { get; set; }
    public bool PrintFuneralReviewCopy { get; set; }
    public bool PrintHospitalReviewCopy { get; set; }
    public bool EnableDiscountOnOrderItemSubtotal { get; set; }
    public CustomerAccountInfoUpdateType CustomerAccountInfoUpdateType { get; set; }
    public string? AuditLogEmails { get; set; }
    public decimal CreditCardFee { get; set; }
    public bool EnabledCreditCardFeeOnPosOrder { get; set; }
    public bool AllowPartialPayment { get; set; }
    public RecipeInventoryManageType RecipeInventoryManageType { get; set; }
    public string? EmailForErrorLog { get; set; }
    public bool EnableCarryForwardNormalGiftCardBalance { get; set; }
    public List<Guid>? CorporateCustomers { get; set; }
    public int MaxIdleTimeBeforeSessionTimeout { get; set; }
    public Guid? CountryId { get; set; }
    public bool TaxOnBusinessLocation { get; set; }
    public bool TaxOnMerchandise { get; set; }
    public decimal MinOrderAmount { get; set; }
    public string? PrintNodeApiKey { get; set; }
    public string? TermsAndConditions { get; set; }
    public string? PrintReceiptMessage { get; set; }
    public string? PrintInvoiceMessage { get; set; }
    public int CutOffTime { get; set; }
    public int HotOrderThresholdInHour { get; set; }
}
