using System;

namespace MAS.FloraFire.ClientPortal.Products;

public class UpdateProductStockDto
{
    public Guid ProductId { get; set; }
    public int OnHandQuantity { get; set; }
    public int OnOrderQuantity { get; set; }
}
