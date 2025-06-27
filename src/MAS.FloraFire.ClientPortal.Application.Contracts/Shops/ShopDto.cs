using System;
using System.Collections.Generic;
using MAS.FloraFire.ClientPortal.Common;
using MAS.FloraFire.ClientPortal.Products;
using MAS.FloraFire.ClientPortal.ShopDeliveryDetails;
using Volo.Abp.Application.Dtos;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.Shops;

public class ShopDto : AuditedEntityDto<Guid>, IMultiTenant
{
    public required string Name { get; set; }
    public required string ShopCode { get; set; }
    public required string ZipCode { get; set; }
    public string? Phone { get; set; }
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
    public bool IsDeleted { get; set; }
    public string? ZipCodes { get; set; }
    public bool IsShopInBloomNet { get; set; }
    public bool IsShopInFTD { get; set; }
    public bool IsShopInFSN { get; set; }
    public bool IsShopInMAS { get; set; }
    public bool IsShopInTeleFlora { get; set; }
    public decimal MinOrderAmount { get; set; }
    public List<ShopDeliveryDetailDto> ShopDeliveryDetails { get; set; } = [];
    public PagedResultDto<ProductDto>? ShopProductDtos { get; set; }
}
