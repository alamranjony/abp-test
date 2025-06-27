using System;
using System.Linq;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Permissions;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace MAS.FloraFire.ClientPortal.WireServiceShops
{
    public class WireServiceShopAppService
        : CrudAppService<
            WireServiceShop,
            WireServiceShopDto,
            Guid,
            GetWireShopListDto,
            CreateUpdateWireServiceShopDto
        >,
            IWireServiceShopAppService
    {
        public WireServiceShopAppService(IRepository<WireServiceShop, Guid> repository)
            : base(repository)
        {
            GetPolicyName = ClientPortalPermissions.WireServiceShops.Default;
            GetListPolicyName = ClientPortalPermissions.WireServiceShops.Default;
            CreatePolicyName = ClientPortalPermissions.WireServiceShops.CreateAndEdit;
            UpdatePolicyName = ClientPortalPermissions.WireServiceShops.CreateAndEdit;
            DeletePolicyName = ClientPortalPermissions.WireServiceShops.Delete;
        }

        public override async Task<PagedResultDto<WireServiceShopDto>> GetListAsync(
            GetWireShopListDto input
        )
        {
            await CheckGetListPolicyAsync();

            var query = await Repository.GetQueryableAsync();
            if (input.WireServiceId > 0)
            {
                query = query.Where(c => (int)c.WireServiceId == input.WireServiceId);
            }
            var totalCount = await query.CountAsync(); // get total count before applying pagination
            query = query
                .OrderByIf<WireServiceShop, IQueryable<WireServiceShop>>(
                    !input.Sorting.IsNullOrWhiteSpace(),
                    input.Sorting
                )
                .PageBy(input.SkipCount, input.MaxResultCount);
            var queryResult = await AsyncExecuter.ToListAsync(query);

            var wireServiceShopDtos = queryResult
                .Select(x =>
                {
                    var wireServiceShopDto = ObjectMapper.Map<WireServiceShop, WireServiceShopDto>(
                        x
                    );
                    return wireServiceShopDto;
                })
                .ToList();

            return new PagedResultDto<WireServiceShopDto>(totalCount, wireServiceShopDtos);
        }
    }
}
