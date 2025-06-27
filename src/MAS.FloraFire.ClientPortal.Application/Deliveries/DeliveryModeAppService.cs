using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Localization;
using MAS.FloraFire.ClientPortal.Logs;
using MAS.FloraFire.ClientPortal.Permissions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace MAS.FloraFire.ClientPortal.Deliveries;

public class DeliveryModeAppService
    : CrudAppService<
        DeliveryMode,
        DeliveryModeDto,
        Guid,
        PagedAndSortedResultRequestDto,
        CreateUpdateDeliveryModeDto
    >,
        IDeliveryModeAppService
{
    #region Fields

    private readonly IRepository<DeliverySlotModeMap> _deliverySlotModeMapRepository;
    private readonly IRepository<DeliveryModeDateMap> _deliveryModeDateMapRepository;
    private readonly IRepository<DeliverySlot> _deliverySlotRepository;
    private readonly IAuditLogAppService _auditLogAppService;
    private readonly IStringLocalizer<ClientPortalResource> _stringLocalizer;

    #endregion

    #region Ctor

    public DeliveryModeAppService(
        IRepository<DeliveryMode, Guid> repository,
        IRepository<DeliverySlotModeMap> deliverySlotModeMapRepository,
        IAuditLogAppService auditLogAppService,
        IStringLocalizer<ClientPortalResource> stringLocalizer,
        IRepository<DeliverySlot> deliverySlotRepository,
        IRepository<DeliveryModeDateMap> deliveryModeDateMapRepository
    )
        : base(repository)
    {
        _deliverySlotModeMapRepository = deliverySlotModeMapRepository;

        GetPolicyName = ClientPortalPermissions.DeliveryModes.Default;
        GetListPolicyName = ClientPortalPermissions.DeliveryModes.Default;
        CreatePolicyName = ClientPortalPermissions.DeliveryModes.Default;
        UpdatePolicyName = ClientPortalPermissions.DeliveryModes.Default;
        DeletePolicyName = ClientPortalPermissions.DeliveryModes.Default;
        _auditLogAppService = auditLogAppService;
        _stringLocalizer = stringLocalizer;
        _deliverySlotRepository = deliverySlotRepository;
        _deliveryModeDateMapRepository = deliveryModeDateMapRepository;
    }

    #endregion

    #region Methods

    public override async Task<DeliveryModeDto> UpdateAsync(
        Guid id,
        CreateUpdateDeliveryModeDto input
    )
    {
        await CheckUpdatePolicyAsync();

        var deliveryMode = await Repository.GetAsync(id);
        deliveryMode.Name = input.Name;

        await Repository.UpdateAsync(deliveryMode);

        var existingSlotMaps = await _deliverySlotModeMapRepository.GetListAsync(x =>
            x.DeliveryModeId == id
        );
        foreach (var slotMap in existingSlotMaps)
        {
            await _deliverySlotModeMapRepository.DeleteAsync(slotMap);
        }

        if (input.DeliverySlotModeMaps != null)
        {
            foreach (var slotMapDto in input.DeliverySlotModeMaps)
            {
                var newSlotMap = new DeliverySlotModeMap
                {
                    DeliveryModeId = id,
                    DeliverySlotId = slotMapDto.DeliverySlotId,
                    TenantId = slotMapDto.TenantId,
                };

                await _deliverySlotModeMapRepository.InsertAsync(newSlotMap);
            }
        }

        await _auditLogAppService.InsertAuditLogAsync(
            LogTypes.AuditLogType.Delivery,
            "Delivery Mode Updated",
            "Delivery",
            deliveryMode.Id
        );

        return ObjectMapper.Map<DeliveryMode, DeliveryModeDto>(deliveryMode);
    }

    public override async Task<DeliveryModeDto> CreateAsync(CreateUpdateDeliveryModeDto input)
    {
        var deliveryModeDto = await base.CreateAsync(input);
        await MapDefaultSlots(deliveryModeDto.Id);
        await _auditLogAppService.InsertAuditLogAsync(
            LogTypes.AuditLogType.Delivery,
            "Delivery Mode Created",
            "Delivery",
            deliveryModeDto.Id
        );

        return deliveryModeDto;
    }

    public override async Task DeleteAsync(Guid id)
    {
        await CheckDeletePolicyAsync();

        var deliveryMode = await Repository.FirstOrDefaultAsync(e => e.Id == id);

        if (deliveryMode is null)
        {
            throw new UserFriendlyException(
                _stringLocalizer["DeliveryMode:DeliveryModeNotFoundException"]
            );
        }

        await base.DeleteAsync(id);

        await _auditLogAppService.InsertAuditLogAsync(
            LogTypes.AuditLogType.Delivery,
            "Delivery Mode Deleted",
            "Delivery",
            deliveryMode.Id
        );
    }

    public async Task<DeliveryModeDto?> GetDeliveryModeWithSlotsByDeliveryDateAsync(
        DateTime deliveryDate
    )
    {
        var deliveryModeQuery = await Repository.GetQueryableAsync();
        var deliveryModeDateMapQuery = await _deliveryModeDateMapRepository.GetQueryableAsync();
        var deliverySlotQuery = await _deliverySlotRepository.GetQueryableAsync();

        DateTime dateOnly = DateTime.SpecifyKind(deliveryDate.Date, DateTimeKind.Unspecified);
        var query =
            from deliveryMode in deliveryModeQuery
            join deliveryModeDateMap in deliveryModeDateMapQuery
                on deliveryMode.Id equals deliveryModeDateMap.DeliveryModeId
            where deliveryModeDateMap.DeliveryDate == dateOnly
            select new DeliveryModeDto
            {
                Id = deliveryMode.Id,
                Name = deliveryMode.Name,
                DeliverySlots = (
                    from deliverySlot in deliverySlotQuery
                    where deliverySlot.DeliveryModeId == deliveryMode.Id
                    select new DeliverySlotDto { Id = deliverySlot.Id, Name = deliverySlot.Name }
                ).ToList(),
            };

        var deliveryModeDto = await query.AsNoTracking().FirstOrDefaultAsync();

        return deliveryModeDto;
    }

    private async Task MapDefaultSlots(Guid deliveryModeId)
    {
        List<string> defaultDeliverySlotNames =
        [
            DeliveriesConsts.UncodedSlotName,
            DeliveriesConsts.PoolSlotName,
        ];

        List<DeliverySlot> deliverySlots = [];
        foreach (var slotName in defaultDeliverySlotNames)
        {
            var deliverySlot = new DeliverySlot
            {
                DeliveryModeId = deliveryModeId,
                Name = slotName,
                TenantId = CurrentTenant.Id,
            };
            deliverySlots.Add(deliverySlot);
        }

        if (deliverySlots.Any())
            await _deliverySlotRepository.InsertManyAsync(deliverySlots);
    }

    #endregion
}
