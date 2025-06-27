using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Services;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Domain.Repositories;

namespace MAS.FloraFire.ClientPortal.WireServices;

public class WireServiceOrderAdditionalDataAppService
    : CrudAppService<
        WireServiceOrderAdditionalData,
        WireServiceOrderAdditionalDataDto,
        Guid,
        PagedResultRequestDto,
        CreateUpdateWireServiceOrderAdditionalDataDto
    >,
        IWireServiceOrderAdditionalDataAppService
{
    private readonly IStoreContextService _storeContextService;

    public WireServiceOrderAdditionalDataAppService(
        IRepository<WireServiceOrderAdditionalData, Guid> repository,
        IStoreContextService storeContextService
    )
        : base(repository)
    {
        _storeContextService = storeContextService;
    }

    public override async Task<WireServiceOrderAdditionalDataDto> CreateAsync(
        CreateUpdateWireServiceOrderAdditionalDataDto input
    )
    {
        var currentStore = await _storeContextService.GetCurrentStoreAsync();

        List<WireServiceOrderAdditionalData> wireServiceOrderAdditionalData = [];
        if (input.SubOrderId.HasValue)
        {
            var additionalData = ObjectMapper.Map<
                CreateUpdateWireServiceOrderAdditionalDataDto,
                WireServiceOrderAdditionalData
            >(input);
            additionalData.StoreId = currentStore!.Id;
            wireServiceOrderAdditionalData.Add(additionalData);
        }
        else
        {
            input.SubOrderIds.ForEach(id =>
            {
                var additionalData = new WireServiceOrderAdditionalData
                {
                    OrderId = input.OrderId,
                    ReceiverShopId = input.ReceiverShopId,
                    StoreId = currentStore!.Id,
                    WireService = input.WireService,
                    WireServiceOrderStatus = input.WireServiceOrderStatus,
                    SubOrderId = id,
                };
                wireServiceOrderAdditionalData.Add(additionalData);
            });
        }

        await Repository.InsertManyAsync(wireServiceOrderAdditionalData, autoSave: true);

        return ObjectMapper.Map<
            CreateUpdateWireServiceOrderAdditionalDataDto,
            WireServiceOrderAdditionalDataDto
        >(input);
    }

    public override async Task<WireServiceOrderAdditionalDataDto> UpdateAsync(
        Guid id,
        CreateUpdateWireServiceOrderAdditionalDataDto input
    )
    {
        var currentStore = await _storeContextService.GetCurrentStoreAsync();

        var additionalData = await Repository.GetAsync(id);
        if (additionalData == null)
        {
            throw new EntityNotFoundException(typeof(WireServiceOrderAdditionalData), id);
        }

        ObjectMapper.Map(input, additionalData);
        additionalData.StoreId = currentStore!.Id;

        await Repository.UpdateAsync(additionalData);

        return ObjectMapper.Map<WireServiceOrderAdditionalData, WireServiceOrderAdditionalDataDto>(
            additionalData
        );
    }

    public async Task<WireServiceOrderAdditionalDataDto?> GetWireServiceAdditionalDataBySubOrderIdAsync(
        Guid id
    )
    {
        var query = await Repository.GetQueryableAsync();

        var additionalData = await query
            .Include(x => x.ReceiverShop)
            .Include(x => x.Store)
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.SubOrderId == id);

        return ObjectMapper.Map<
            WireServiceOrderAdditionalData?,
            WireServiceOrderAdditionalDataDto?
        >(additionalData);
    }
}
