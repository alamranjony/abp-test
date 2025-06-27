using System;
using Volo.Abp.Application.Dtos;

namespace MAS.FloraFire.ClientPortal.Shops;

public class ShopLookupDto : EntityDto<Guid>
{
    public required string ShopCode { get; set; }
    public required string Name { get; set; }
}
