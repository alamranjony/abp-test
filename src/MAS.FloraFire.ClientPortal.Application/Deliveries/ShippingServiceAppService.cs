using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Permissions;
using MAS.FloraFire.ClientPortal.Shared;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace MAS.FloraFire.ClientPortal.Deliveries;

public class ShippingServiceAppService
    : CrudAppService<
        ShippingService,
        ShippingServiceDto,
        Guid,
        FilterPagedAndSortedResultRequestDto,
        CreateUpdateShippingServiceDto
    >,
        IShippingServiceAppService
{
    public ShippingServiceAppService(IRepository<ShippingService, Guid> repository)
        : base(repository)
    {
        GetPolicyName = ClientPortalPermissions.ShippingServices.Default;
        GetListPolicyName = ClientPortalPermissions.ShippingServices.Default;
        CreatePolicyName = ClientPortalPermissions.ShippingServices.Default;
        UpdatePolicyName = ClientPortalPermissions.ShippingServices.Default;
        DeletePolicyName = ClientPortalPermissions.ShippingServices.Default;
    }

    public override async Task<PagedResultDto<ShippingServiceDto>> GetListAsync(
        FilterPagedAndSortedResultRequestDto input
    )
    {
        await CheckGetListPolicyAsync();

        var query = await Repository.GetQueryableAsync();

        if (input.Filter is not null)
        {
            if (!string.IsNullOrEmpty(input.Filter))
            {
                query = query.Where(x => x.Name.Contains(input.Filter));
            }
        }

        var totalCount = await query.CountAsync();
        var items = await query
            .OrderBy(input.Sorting ?? nameof(ShippingService.Name))
            .PageBy(input.SkipCount, input.MaxResultCount)
            .ToListAsync();

        return new PagedResultDto<ShippingServiceDto>(
            totalCount,
            ObjectMapper.Map<List<ShippingService>, List<ShippingServiceDto>>(items)
        );
    }
}
