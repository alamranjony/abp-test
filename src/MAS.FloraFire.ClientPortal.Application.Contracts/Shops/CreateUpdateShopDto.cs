using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using MAS.FloraFire.ClientPortal.Common;
using MAS.FloraFire.ClientPortal.ShopDeliveryDetails;
using MAS.FloraFire.ClientPortal.ShopProducts;

namespace MAS.FloraFire.ClientPortal.Shops;

public class CreateUpdateShopDto
{
    [StringLength(500)]
    public required string Name { get; set; }

    [StringLength(50)]
    public required string ShopCode { get; set; }

    [StringLength(50)]
    public required string ZipCode { get; set; }

    [StringLength(20)]
    public string? Phone { get; set; }

    [StringLength(500)]
    public string? Email { get; set; }
    public bool IsFFC { get; set; }
    public bool OpenSunday { get; set; }
    public int OrderSent { get; set; }
    public int OrderReceived { get; set; }
    public int OrderRejected { get; set; }
    public required WireService WireServiceId { get; set; }
    public bool IsPreferred { get; set; }
    public bool IsActive { get; set; }
    public bool IsBlocked { get; set; }
    public Guid? TenantId { get; set; }
    public string? ZipCodes { get; set; }
    public bool IsShopInBloomNet { get; set; }
    public bool IsShopInFTD { get; set; }
    public bool IsShopInFSN { get; set; }
    public bool IsShopInMAS { get; set; }
    public bool IsShopInTeleFlora { get; set; }
    public decimal MinOrderAmount { get; set; }
    public List<CreateUpdateShopDeliveryDetailDto> CreateUpdateShopDeliveryDetails { get; set; } =
        [];
    public List<CreateUpdateShopProductDto> CreateUpdateShopProducts { get; set; } = [];
}
