using System;

namespace MAS.FloraFire.ClientPortal.ShopProducts;

public class ShopProductDto
{
    public Guid Id { get; set; }
    public string? Code { get; set; }
    public string? Sku { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
    public decimal BasePrice { get; set; }
}
