using System;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Content;

namespace MAS.FloraFire.ClientPortal.Shops
{
    public interface IShopAppService
        : ICrudAppService<ShopDto, Guid, GetShopListDto, CreateUpdateShopDto>
    {
        Task LiveShopSyncForBloomNetAsync(
            DateTime availableDate,
            string zipCode,
            string city = "",
            string state = ""
        );
        Task ShopSyncForMasDirectAsync();
        Task ShopSyncForBloomNetAsync();
        Task ShopSyncForFSNAsync();
        Task ShopSyncForFTDAsync(IRemoteStreamContent file);
        Task ShopSyncForTelefloraAsync(IRemoteStreamContent file);

        Task<PagedResultDto<ShopLookupDto>> GetShopsByWireServiceAsync(GetShopListDto input);
    }
}
