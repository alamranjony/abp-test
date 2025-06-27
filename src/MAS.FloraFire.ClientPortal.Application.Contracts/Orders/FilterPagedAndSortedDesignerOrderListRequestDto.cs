using System;
using System.Collections.Generic;
using Volo.Abp.Application.Dtos;

namespace MAS.FloraFire.ClientPortal.Orders;

public class FilterPagedAndSortedDesignerOrderListRequestDto : PagedAndSortedResultRequestDto
{
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
    public OrderType? OrderType { get; set; }
    public OrderStatus? OrderStatus { get; set; }
    public DeliveryCategory? DeliveryCategory { get; set; }
    public SubOrderDeliveryStatus? DeliveryStatus { get; set; }
    public string? Keyword { get; set; }
    public List<Guid> ProductIds { get; set; } = [];
    public List<OrderType> OrderTypes { get; set; } = [];
    public DesignStatus? DesignStatus { get; set; }
    public List<string> AssignedEmployees { get; set; } = [];
}
