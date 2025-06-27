using System;
using Volo.Abp.Application.Services;

namespace MAS.FloraFire.ClientPortal.WireServiceShops
{
    public interface IWireServiceShopAppService
        : ICrudAppService<
            WireServiceShopDto,
            Guid,
            GetWireShopListDto,
            CreateUpdateWireServiceShopDto
        > { }
}
