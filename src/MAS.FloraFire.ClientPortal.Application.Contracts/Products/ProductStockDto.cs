using System;

namespace MAS.FloraFire.ClientPortal.Products;

public class ProductStockDto
{
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }
    public int OnHandQuantity { get; set; }
    public int OnOrderQuantity { get; set; }
    public Guid StoreId { get; set; }
    public bool IsOutOfStockSalesEnabled { get; set; }
    public string StoreName { get; set; } = string.Empty;
}
