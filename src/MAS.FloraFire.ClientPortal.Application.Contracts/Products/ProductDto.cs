using System;
using System.Collections.Generic;
using MAS.FloraFire.ClientPortal.Common;
using MAS.FloraFire.ClientPortal.Stores;
using MAS.FloraFire.ClientPortal.Values;
using Volo.Abp.Application.Dtos;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.Products;

public class ProductDto : AuditedEntityDto<Guid>, IMultiTenant
{
    public string ProductCode { get; set; } = string.Empty;
    public Guid? ProductTypeValueId { get; set; }
    public string ProductType { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public Guid? StoreId { get; set; }
    public string StoreName { get; set; } = string.Empty;
    public ProductStatus? Status { get; set; }
    public string StatusName { get; set; } = string.Empty;
    public Guid? DepartmentValueId { get; set; }
    public string Department { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public Guid? CareCodeValueId { get; set; }
    public string? BinLocation { get; set; }
    public string Description { get; set; } = string.Empty;
    public UnitOfMeasure? PurchasedUnitOfMeasure { get; set; }
    public int PurchasedUnitOfMeasureValue { get; set; }
    public UnitOfMeasure? SellingUnitOfMeasure { get; set; }
    public int SellingUnitOfMeasureValue { get; set; }
    public bool IsForceWireServiceEnabled { get; set; }
    public WireService? WireServiceId { get; set; }
    public bool IsCommisionable { get; set; }
    public bool IsNonTaxable { get; set; }
    public decimal BasePrice { get; set; }
    public decimal MidPrice { get; set; }
    public decimal HighPrice { get; set; }
    public decimal WireOut { get; set; }
    public decimal UnitCost { get; set; }
    public decimal AverageCost { get; set; }
    public bool IsBasePriceOverriden { get; set; }
    public decimal LaborCost { get; set; }
    public bool IsTrackingInventoryEnabled { get; set; }
    public int OnHandQuantity { get; set; }
    public int OnOrderQuantity { get; set; }
    public int LowStockQuantiy { get; set; }
    public string? CommitQuantityLeadTime { get; set; }
    public string? Committed { get; set; }
    public bool IsOutOfStockSalesEnabled { get; set; }
    public string? ReOrderLevel { get; set; }
    public bool IsSeasonal { get; set; }
    public bool IsSeasonalAvailabilityEnabled { get; set; }
    public bool IsSeasonalPricingEnabled { get; set; }
    public DateTime? SeasonalAvailabilityStartDate { get; set; }
    public DateTime? SeasonalAvailabilityEndDate { get; set; }
    public decimal SeasonalPrice { get; set; }
    public string? Comment { get; set; }
    public byte[]? BinaryData { get; set; }
    public string? ImageSrc { get; set; }
    public Guid? TenantId { get; set; }
    public bool IsDeleted { get; set; }
    public bool? HasRecipes { get; set; }
    public bool? CorporateLevel { get; set; }
    public IList<ValueDto> AvailableProductTypes { get; set; } = new List<ValueDto>();
    public IList<ValueDto> AvailableDepartments { get; set; } = new List<ValueDto>();
    public IList<ValueDto> AvailableCareCodes { get; set; } = new List<ValueDto>();
    public IList<StoreLookupDto> AvailableStores { get; set; } = new List<StoreLookupDto>();
    public bool IsAllowPartialStockSale { get; set; }
    public ProductCategoryType? ProductCategoryType { get; set; }
    public List<Guid> StoreIds { get; set; } = [];
}
