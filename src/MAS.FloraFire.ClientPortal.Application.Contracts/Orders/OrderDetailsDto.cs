using System;
using System.Collections.Generic;
using MAS.FloraFire.ClientPortal.Products;

namespace MAS.FloraFire.ClientPortal.Orders;

public class OrderDetailsDto
{
    public required OrderDto Order { get; set; }
    public DateTime OrderedDate { get; set; }
    public required string EmployeeName { get; set; }
    public string? CustomerName { get; set; }
    public string? CustomerAddress { get; set; }
    public string? CustomerPhoneNumber { get; set; }
    public required List<SubOrderDto> SubOrders { get; set; }
    public required List<ProductDto> Products { get; set; }
    public int TotalItemsInCart { get; set; }
    public decimal SubTotal { get; set; }
    public decimal DeliveryFeeTotal { get; set; }
    public decimal DiscountTotal { get; set; }
    public decimal TaxTotal { get; set; }
    public decimal AmountPaid { get; set; }
    public decimal AmountDue { get; set; }
    public string? PaymentMethods { get; set; }
    public decimal CreditCardFee { get; set; }
    public decimal TipAmount { get; set; }
    public string? TipType { get; set; }
    public bool HasUsedCreditCard { get; set; }
    public string? DiscountType { get; set; }
}
