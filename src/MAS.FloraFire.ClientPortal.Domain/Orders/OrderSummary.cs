using System;

namespace MAS.FloraFire.ClientPortal.Orders;

public class OrderSummary
{
    public int SubOrderNumber { get; set; }
    public int OrderNumber { get; set; }
    public decimal OrderTotal { get; set; }

    // Order
    public Guid OrderId { get; set; }
    public OrderType? OrderType { get; set; }

    // Financial Transaction
    public string? TransactionNumber { get; set; }

    // Product
    public required string ProductName { get; set; }
    public string? ProductCode { get; set; }
    public string? Sku { get; set; }

    // Recipient
    public string? RecipientName { get; set; }
    public string? RecipientAddress { get; set; }
    public string? RecipientCity { get; set; }
    public string? RecipientZipCode { get; set; }
    public string? RecipientPhoneNumber { get; set; }
    public string? RecipientEmail { get; set; }

    // Customer
    public string? CustomerName { get; set; }
    public string? CustomerAddress { get; set; }
    public string? CustomerCity { get; set; }
    public string? CustomerZip { get; set; }

    // Discount
    public string? DiscountCode { get; set; }

    //Employee
    public required string EmployeeName { get; set; }
}
