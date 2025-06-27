using System;
using MAS.FloraFire.ClientPortal.Orders;

namespace MAS.FloraFire.ClientPortal.GlobalSearches;

public class GlobalOrderSearchResultListItemDto
{
    public int SubOrderNumber { get; set; }
    public int OrderNumber { get; set; }
    public decimal OrderTotal { get; set; }

    public Guid OrderId { get; set; }
    public OrderType? OrderType { get; set; }

    public string? TransactionNumber { get; set; }

    public required string ProductName { get; set; }
    public string? ProductCode { get; set; }
    public string? Sku { get; set; }

    public string? RecipientName { get; set; }
    public string? RecipientAddress { get; set; }
    public string? RecipientCity { get; set; }
    public string? RecipientZipCode { get; set; }
    public string? RecipientPhoneNumber { get; set; }
    public string? RecipientEmail { get; set; }

    public string? CustomerName { get; set; }
    public string? CustomerAddress { get; set; }
    public string? CustomerCity { get; set; }
    public string? CustomerZip { get; set; }

    public string? DiscountCode { get; set; }

    public required string EmployeeName { get; set; }
}
