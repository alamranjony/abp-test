using System;

namespace MAS.FloraFire.ClientPortal.Products;

public class AdjustProductStockDto
{
    public Guid ProductId { get; set; }
    public int Quantity { get; set; }
}
