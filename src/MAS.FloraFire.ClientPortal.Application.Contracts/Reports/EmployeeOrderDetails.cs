using System;
using MAS.FloraFire.ClientPortal.Orders;
using MAS.FloraFire.ClientPortal.Payment;

namespace MAS.FloraFire.ClientPortal.Reports;

public class EmployeeOrderDetails
{
    public Guid SubOrderId { get; set; }
    public int SubOrderNumber { get; set; }
    public OrderType OrderType { get; set; }
    public DeliveryCategory DeliveryCategory { get; set; }
    public PaymentMethod PaymentMethod { get; set; }
    public required string StoreCode { get; set; }
    public required string EmployeeId { get; set; }
    public required string EmployeeName { get; set; }
    public string? SoldPhoneNumber { get; set; }
    public string? RecipientName { get; set; }
    public DateTime OrderDate { get; set; }
    public DateTime? DeliveryDate { get; set; }
    public DateTime? PostDate { get; set; }
    public decimal SubTotal { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal DeliveryFee { get; set; }
    public decimal RelayFee { get; set; }
    public decimal SalesTax { get; set; }
    public decimal TotalAmount { get; set; }
}
