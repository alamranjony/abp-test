using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using MAS.FloraFire.ClientPortal.Common;

namespace MAS.FloraFire.ClientPortal.Products
{
    public class CreateUpdateProductDto
    {
        [Required]
        [StringLength(500)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string ProductCode { get; set; } = string.Empty;

        [Required]
        public Guid ProductTypeValueId { get; set; }

        [StringLength(50)]
        public string Sku { get; set; } = string.Empty;

        public List<Guid> StoreIds { get; set; } = [];

        [Required]
        public ProductStatus Status { get; set; }

        public Guid? DepartmentValueId { get; set; }

        public Guid? CareCodeValueId { get; set; }

        [StringLength(200)]
        public string? BinLocation { get; set; }

        [Required]
        public string Description { get; set; } = string.Empty;

        public UnitOfMeasure? PurchasedUnitOfMeasure { get; set; }

        public int? PurchasedUnitOfMeasureValue { get; set; }

        public UnitOfMeasure? SellingUnitOfMeasure { get; set; }

        public int? SellingUnitOfMeasureValue { get; set; }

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

        [StringLength(200)]
        public string? CommitQuantityLeadTime { get; set; }

        [StringLength(200)]
        public string? Committed { get; set; }

        public bool IsOutOfStockSalesEnabled { get; set; }

        [StringLength(200)]
        public string? ReOrderLevel { get; set; }

        public bool IsSeasonal { get; set; }

        public bool IsSeasonalAvailabilityEnabled { get; set; }

        public bool IsSeasonalPricingEnabled { get; set; }

        public DateTime? SeasonalAvailabilityStartDate { get; set; }

        public DateTime? SeasonalAvailabilityEndDate { get; set; }

        public decimal SeasonalPrice { get; set; }

        public string? Comment { get; set; }

        public bool HasImage { get; set; }

        public string? ImageUrl { get; set; }

        public Guid? TenantId { get; set; }

        public bool IsDeleted { get; set; }

        public bool? HasRecipes { get; set; }
        public bool? CorporateLevel { get; set; }
        public bool IsAllowPartialStockSale { get; set; }
        public ProductCategoryType? ProductCategoryType { get; set; }
    }
}
