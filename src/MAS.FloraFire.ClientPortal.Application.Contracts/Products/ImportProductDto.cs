using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MAS.FloraFire.ClientPortal.Products
{
    public class ImportProductDto
    {
        [Required]
        [StringLength(200)]
        public string ProductCode { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string? Name { get; set; }
        public string? Description { get; set; }

        [Required]
        public string ProductType { get; set; } = string.Empty;

        public string? Department { get; set; }

        public decimal BasePrice { get; set; }
        public decimal MidPrice { get; set; }
        public decimal HighPrice { get; set; }
        public bool IsBasePriceOverriden { get; set; }
        public bool IsNonTaxable { get; set; }

        [StringLength(100)]
        public string Sku { get; set; } = string.Empty;
        public int OnHandQuantity { get; set; }
        public bool IsTrackingInventoryEnabled { get; set; }
        public string? ImageUrl { get; set; }
        public bool IsOutOfStockSalesEnabled { get; set; }
        public bool IsSeasonal { get; set; }
        public bool IsSeasonalAvailabilityEnabled { get; set; }
        public bool IsSeasonalPricingEnabled { get; set; }
        public DateTime? SeasonalAvailabilityStartDate { get; set; }
        public DateTime? SeasonalAvailabilityEndDate { get; set; }
        public decimal SeasonalPrice { get; set; }
        public bool IsCommisionable { get; set; }
        public bool CorporateLevel { get; set; }
        public string Status { get; set; } = string.Empty;
        public string? Store { get; set; }
        public bool IsValidated { get; set; }
        public bool IsConsistent { get; set; }
        public List<string> ErrorMessages { get; set; } = new List<string>();
    }
}
