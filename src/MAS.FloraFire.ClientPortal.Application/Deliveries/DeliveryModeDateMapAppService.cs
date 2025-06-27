using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Permissions;
using MAS.FloraFire.ClientPortal.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace MAS.FloraFire.ClientPortal.Deliveries;

public class DeliveryModeDateMapAppService
    : CrudAppService<
        DeliveryModeDateMap,
        DeliveryModeDateMapDto,
        Guid,
        FilterPagedAndSortedResultRequestDto,
        CreateUpdateDeliveryModeDateDto
    >,
        IDeliveryModeDateMapAppService
{
    private readonly IRepository<DeliveryModeDateMap, Guid> _repository;

    public DeliveryModeDateMapAppService(IRepository<DeliveryModeDateMap, Guid> repository)
        : base(repository)
    {
        _repository = repository;

        GetPolicyName = ClientPortalPermissions.DeliveryModeDateMap.Default;
        GetListPolicyName = ClientPortalPermissions.DeliveryModeDateMap.Default;
        CreatePolicyName = ClientPortalPermissions.DeliveryModeDateMap.Edit;
        UpdatePolicyName = ClientPortalPermissions.DeliveryModeDateMap.Edit;
        DeletePolicyName = ClientPortalPermissions.DeliveryModeDateMap.Edit;
    }

    [Authorize(ClientPortalPermissions.DeliveryModeDateMap.Default)]
    public async Task<List<DeliveryModeDateMapDto>> GetAllDeliveryModeDeliveryDateList()
    {
        var query = await _repository.GetQueryableAsync();
        var deliveryModeDateMapDtoList = await query
            .Include(x => x.DeliveryMode)
            .Select(x => new DeliveryModeDateMapDto
            {
                Id = x.Id,
                DeliveryModeId = x.DeliveryModeId,
                Name = x.DeliveryMode.Name,
                DeliveryDate = x.DeliveryDate,
            })
            .ToListAsync();

        return deliveryModeDateMapDtoList;
    }

    [Authorize(ClientPortalPermissions.DeliveryModeDateMap.Edit)]
    public async Task CreateOrUpdateAsync(CreateUpdateDeliveryModeDateDto input)
    {
        if (
            input.DeliveryDateRangeTo.HasValue
            && input.DeliveryDate > input.DeliveryDateRangeTo.Value
        )
        {
            var temp = input.DeliveryDate;
            input.DeliveryDate = input.DeliveryDateRangeTo.Value;
            input.DeliveryDateRangeTo = temp;
        }

        var deliveryModeDateMaps = new List<DeliveryModeDateMap>();

        var deliveryModeDateMap = ObjectMapper.Map<
            CreateUpdateDeliveryModeDateDto,
            DeliveryModeDateMap
        >(input);
        if (input.DeliveryDateRangeTo is null)
            input.DeliveryDateRangeTo = input.DeliveryDate;

        var currentDate = input.DeliveryDate;
        while (currentDate <= input.DeliveryDateRangeTo.Value)
        {
            deliveryModeDateMap = ObjectMapper.Map<
                CreateUpdateDeliveryModeDateDto,
                DeliveryModeDateMap
            >(input);
            deliveryModeDateMap.DeliveryDate = currentDate;
            deliveryModeDateMaps.Add(deliveryModeDateMap);
            currentDate = currentDate.AddDays(1);
        }

        foreach (var item in deliveryModeDateMaps)
        {
            deliveryModeDateMap = await _repository.FirstOrDefaultAsync(x =>
                x.DeliveryDate == item.DeliveryDate
            );
            if (deliveryModeDateMap is not null)
            {
                deliveryModeDateMap.DeliveryModeId = item.DeliveryModeId;
                await _repository.UpdateAsync(deliveryModeDateMap, true);
            }
            else
                await _repository.InsertAsync(item, true);
        }
    }

    public async Task<DeliveryModeDateMapDto> GetDeliveryModeDateMapByDeliveryDateAsync(
        DateTime deliveryDate
    )
    {
        var deliveryModeDateMap = await Repository.FindAsync(x =>
            x.DeliveryDate.Year == deliveryDate.Year
            && x.DeliveryDate.Month == deliveryDate.Month
            && x.DeliveryDate.Day == deliveryDate.Day
        );

        var deliveryModeDateMapDto = ObjectMapper.Map<DeliveryModeDateMap, DeliveryModeDateMapDto>(
            deliveryModeDateMap!
        );
        return deliveryModeDateMapDto;
    }
}
