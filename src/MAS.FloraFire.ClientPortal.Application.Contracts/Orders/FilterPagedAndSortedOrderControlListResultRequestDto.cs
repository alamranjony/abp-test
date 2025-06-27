using System;
using System.Collections.Generic;
using MAS.FloraFire.ClientPortal.Payment;
using MAS.FloraFire.ClientPortal.Reports;
using MAS.FloraFire.ClientPortal.WireServices.MasDirect;
using Volo.Abp.Application.Dtos;
using OccasionCode = MAS.FloraFire.ClientPortal.Recipients.OccasionCode;

namespace MAS.FloraFire.ClientPortal.Orders;

public class FilterPagedAndSortedOrderControlListResultRequestDto : PagedAndSortedResultRequestDto
{
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public OrderType? OrderType { get; set; }
    public OrderStatus? OrderStatus { get; set; }
    public DeliveryCategory? DeliveryCategory { get; set; }
    public SubOrderDeliveryStatus? DeliveryStatus { get; set; }
    public FilterDateTypeForCredit? FilterDateTypeForCredit { get; set; }
    public FilterDateTypeForCancel? FilterDateTypeForCancel { get; set; }
    public Guid? StoreId { get; set; }
    public string? Keyword { get; set; }
    public List<Guid> Stores { get; set; } = [];
    public List<Guid> ProductTypes { get; set; } = [];
    public List<Guid> ProductDepartments { get; set; } = [];
    public List<Guid> Customers { get; set; } = [];
    public List<Guid> CustomerClassList { get; set; } = [];
    public ReportCategory ReportCategory { get; set; }
    public List<SalesType> SalesTypes { get; set; } = [];
    public List<Guid> ProductIds { get; set; } = [];
    public List<string> SalesPersonIds { get; set; } = [];
    public List<OrderType> OrderTypes { get; set; } = [];
    public List<string>? SelectedDepartmentNames { get; set; } = [];
    public List<string>? SelectedStoreNames { get; set; } = [];
    public List<string>? SelectedProductNames { get; set; } = [];
    public int? MinGMPercentageRange { get; set; }
    public int? MaxGMPercentageRange { get; set; }
    public int? NumberToRank { get; set; }
    public List<Guid> EmployeeClassList { get; set; } = [];
    public FilterDateCategory? FilterDateCategory { get; set; }
    public decimal? MaxPriceRange { get; set; }
    public decimal? MinPriceRange { get; set; }
    public PaymentMethod? PaymentMethod { get; set; }
    public PaymentStatus? PaymentStatus { get; set; }
    public OccasionCode? OccasionCode { get; set; }
    public ResidenceType? ResidenceType { get; set; }
    public List<Guid> CancellationReasonIds { get; set; } = [];
    public List<Guid> ReplacementReasonIds { get; set; } = [];
}
