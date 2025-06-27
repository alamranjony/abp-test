using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.DeliveryManagement;
using MAS.FloraFire.ClientPortal.Logs;
using MAS.FloraFire.ClientPortal.Permissions;
using Microsoft.EntityFrameworkCore;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace MAS.FloraFire.ClientPortal.Deliveries;

public class DeliverySlotAppService
    : CrudAppService<
        DeliverySlot,
        DeliverySlotDto,
        Guid,
        PagedAndSortedResultRequestDto,
        CreateUpdateDeliverySlotDto
    >,
        IDeliverySlotAppService
{
    #region Fields

    private readonly IRepository<DeliverySlotCutOff, Guid> _cutOffRepository;
    private readonly IRepository<DeliverySlotSubOrderMap, Guid> _deliverySlotSubOrderMapRepository;
    private readonly IRepository<DeliverySlotZoneMap, Guid> _deliverySlotZoneMapRepository;
    private readonly IRepository<DeliveryZone, Guid> _deliveryZoneRepository;
    private readonly IRepository<DeliverySlotModeMap, Guid> _deliverySlotModeMapRepository;
    private readonly IRepository<DeliveryModeDateMap, Guid> _deliveryModeDateMapRepository;
    private readonly IRepository<DeliverySlot, Guid> _deliverySlotRepository;
    private readonly IAuditLogAppService _auditLogAppService;

    #endregion

    #region Ctor

    public DeliverySlotAppService(
        IRepository<DeliverySlot, Guid> repository,
        IRepository<DeliverySlotCutOff, Guid> cutOffRepository,
        IRepository<DeliverySlotZoneMap, Guid> deliverySlotZoneMapRepository,
        IAuditLogAppService auditLogAppService,
        IRepository<DeliverySlotSubOrderMap, Guid> deliverySlotSubOrderMapRepository,
        IRepository<DeliveryZone, Guid> deliveryZoneRepository,
        IRepository<DeliverySlotModeMap, Guid> deliverySlotModeMapRepository,
        IRepository<DeliveryModeDateMap, Guid> deliveryModeDateMapRepository,
        IRepository<DeliverySlot, Guid> deliverySlotRepository
    )
        : base(repository)
    {
        _cutOffRepository = cutOffRepository;
        _deliverySlotZoneMapRepository = deliverySlotZoneMapRepository;

        GetPolicyName = ClientPortalPermissions.DeliverySlots.Default;
        GetListPolicyName = ClientPortalPermissions.DeliverySlots.Default;
        CreatePolicyName = ClientPortalPermissions.DeliverySlots.Default;
        UpdatePolicyName = ClientPortalPermissions.DeliverySlots.Default;
        DeletePolicyName = ClientPortalPermissions.DeliverySlots.Default;
        _auditLogAppService = auditLogAppService;
        _deliverySlotSubOrderMapRepository = deliverySlotSubOrderMapRepository;
        _deliveryZoneRepository = deliveryZoneRepository;
        _deliverySlotModeMapRepository = deliverySlotModeMapRepository;
        _deliveryModeDateMapRepository = deliveryModeDateMapRepository;
        _deliverySlotRepository = deliverySlotRepository;
    }

    #endregion

    #region Methods

    public async Task<DeliverySlotDto> GetDeliverySlotAsync(Guid deliverySlotId)
    {
        var query = await Repository.GetQueryableAsync();
        var deliverySlotDto = await query
            .AsNoTracking()
            .Where(x => x.Id == deliverySlotId)
            .Select(x => ObjectMapper.Map<DeliverySlot, DeliverySlotDto>(x))
            .FirstOrDefaultAsync();

        if (deliverySlotDto is null)
            throw new UserFriendlyException("Delivery Slot not found");

        return deliverySlotDto;
    }

    public async Task<List<DeliverySlotDto>> GetDeliverySlotsAsync(Guid deliveryModeId)
    {
        var deliverySlotQuery = await Repository.GetQueryableAsync();
        var deliverySlotZoneQuery = await _deliverySlotZoneMapRepository.GetQueryableAsync();
        var deliveryZoneQuery = await _deliveryZoneRepository.GetQueryableAsync();

        var query =
            from deliverySlot in deliverySlotQuery
            join deliverySlotZone in deliverySlotZoneQuery
                on deliverySlot.Id equals deliverySlotZone.SlotId
                into deliverySlotZoneGroup
            from deliverySlotZone in deliverySlotZoneGroup.DefaultIfEmpty()
            join deliveryZone in deliveryZoneQuery
                on deliverySlotZone.ZoneId equals deliveryZone.Id
                into deliveryZoneGroup
            from deliveryZone in deliveryZoneGroup.DefaultIfEmpty()
            where deliverySlot.DeliveryModeId == deliveryModeId
            group deliveryZone by new
            {
                deliverySlot.Id,
                deliverySlot.Name,
                deliverySlot.DeliveryModeId,
            } into deliveryZoneGroup
            select new DeliverySlotDto
            {
                Id = deliveryZoneGroup.Key.Id,
                Name = deliveryZoneGroup.Key.Name,
                DeliveryModeId = deliveryZoneGroup.Key.DeliveryModeId,
                ZoneNames = deliveryZoneGroup
                    .Where(zone => zone != null)
                    .Select(zone => zone.Name)
                    .ToList(),
            };

        var deliverySlotDtos = await query.AsNoTracking().ToListAsync();

        return deliverySlotDtos;
    }

    public async Task<IList<DeliverySlotCutOffDto>> GetDeliverySlotCutOffListAsync(
        Guid deliverySlotId
    )
    {
        var cutOffs = await _cutOffRepository.GetListAsync(cutOff =>
            cutOff.DeliverySlotId == deliverySlotId
        );
        return ObjectMapper.Map<List<DeliverySlotCutOff>, List<DeliverySlotCutOffDto>>(cutOffs);
    }

    public async Task<IList<DeliverySlotDto>> GetAllDeliverySlotListAsync()
    {
        var deliverySlots = await Repository.GetListAsync();
        return ObjectMapper.Map<List<DeliverySlot>, List<DeliverySlotDto>>(deliverySlots);
    }

    public override async Task<DeliverySlotDto> CreateAsync(CreateUpdateDeliverySlotDto input)
    {
        var deliverySlotDto = await base.CreateAsync(input);

        await _auditLogAppService.InsertAuditLogAsync(
            LogTypes.AuditLogType.Delivery,
            "Delivery Slot Created",
            "Delivery",
            deliverySlotDto.Id
        );

        return deliverySlotDto;
    }

    public async Task<DeliverySlotDto> SetDeliveryCutOffAsync(
        Guid deliverySlotId,
        CreateUpdateDeliverySlotDto createUpdateDeliverySlotDto
    )
    {
        var deliverySlot = await Repository.GetAsync(deliverySlotId);
        ObjectMapper.Map(createUpdateDeliverySlotDto, deliverySlot);

        await Repository.UpdateAsync(deliverySlot);

        foreach (var cutOffDto in createUpdateDeliverySlotDto.CutOffTimes)
        {
            var existingCutOff = await _cutOffRepository.FirstOrDefaultAsync(x =>
                x.DeliverySlotId == deliverySlot.Id
                && x.Time == cutOffDto.Time
                && x.Period == cutOffDto.Period
            );

            if (existingCutOff == null)
            {
                var newCutOff = new DeliverySlotCutOff
                {
                    DeliverySlotId = deliverySlot.Id,
                    Time = cutOffDto.Time,
                    Period = cutOffDto.Period,
                    TenantId = cutOffDto.TenantId,
                };
                await _cutOffRepository.InsertAsync(newCutOff);
            }
            else
            {
                existingCutOff.Time = cutOffDto.Time;
                existingCutOff.Period = cutOffDto.Period;
                await _cutOffRepository.UpdateAsync(existingCutOff);
            }
        }

        var existingZones = await _deliverySlotZoneMapRepository.GetListAsync(x =>
            x.SlotId == deliverySlot.Id
        );

        foreach (var existingZone in existingZones)
        {
            if (
                existingZone.ZoneId.HasValue
                && !createUpdateDeliverySlotDto.ZoneIds.Contains(existingZone.ZoneId.Value)
            )
            {
                await _deliverySlotZoneMapRepository.DeleteAsync(existingZone.Id);
            }
        }

        foreach (var zoneId in createUpdateDeliverySlotDto.ZoneIds)
        {
            if (!existingZones.Exists(x => x.ZoneId == zoneId))
            {
                var newZone = new DeliverySlotZoneMap
                {
                    SlotId = deliverySlot.Id,
                    ZoneId = zoneId,
                    TenantId = CurrentTenant.Id,
                };
                await _deliverySlotZoneMapRepository.InsertAsync(newZone);
            }
        }

        await _auditLogAppService.InsertAuditLogAsync(
            LogTypes.AuditLogType.Delivery,
            "Delivery Slot Updated",
            "Delivery",
            deliverySlot.Id
        );

        return ObjectMapper.Map<DeliverySlot, DeliverySlotDto>(deliverySlot);
    }

    public override async Task DeleteAsync(Guid id)
    {
        await CheckDeletePolicyAsync();

        var associatedCutOffs = await _cutOffRepository.GetListAsync(x => x.DeliverySlotId == id);
        await _cutOffRepository.DeleteManyAsync(associatedCutOffs);

        var associatedZones = await _deliverySlotZoneMapRepository.GetListAsync(x =>
            x.SlotId == id
        );
        await _deliverySlotZoneMapRepository.DeleteManyAsync(associatedZones);

        await base.DeleteAsync(id);

        await _auditLogAppService.InsertAuditLogAsync(
            LogTypes.AuditLogType.Delivery,
            "Delivery Slot Deleted",
            "Delivery",
            id
        );
    }

    public async Task DeleteDeliverySlotCutOffAsync(Guid cutoffId)
    {
        await _cutOffRepository.DeleteAsync(cutoffId);
    }

    public async Task<Guid?> GetDeliverySlotIdByDeliveryDateAndZoneIdAsync(
        DateTime deliveryDate,
        Guid? zoneId
    )
    {
        var deliverySlotZoneQuery = await _deliverySlotZoneMapRepository.GetQueryableAsync();
        var deliverySlotQuery = await _deliverySlotRepository.GetQueryableAsync();
        var deliveryModeDateMapQuery = await _deliveryModeDateMapRepository.GetQueryableAsync();
        var query =
            from deliverySlot in deliverySlotQuery
            join deliveryModeDateMap in deliveryModeDateMapQuery
                on deliverySlot.DeliveryModeId equals deliveryModeDateMap.DeliveryModeId
            join deliverySlotZoneMap in deliverySlotZoneQuery
                on deliverySlot.Id equals deliverySlotZoneMap.SlotId
            where
                deliveryModeDateMap.DeliveryDate == deliveryDate
                && deliverySlotZoneMap.ZoneId == zoneId
            select deliverySlotZoneMap;

        var slotId = await query.AsNoTracking().Select(map => map.SlotId).FirstOrDefaultAsync();

        return slotId;
    }

    private async Task<Guid?> GetDeliverySlotIdByDeliveryDateAndSlotNameAsync(
        DateTime deliveryDate,
        string sloteName
    )
    {
        var deliverySlotQuery = await _deliverySlotRepository.GetQueryableAsync();
        var deliveryModeDateMapQuery = await _deliveryModeDateMapRepository.GetQueryableAsync();
        var query =
            from deliverySlot in deliverySlotQuery
            join deliveryModeDateMap in deliveryModeDateMapQuery
                on deliverySlot.DeliveryModeId equals deliveryModeDateMap.DeliveryModeId
            where deliveryModeDateMap.DeliveryDate == deliveryDate && deliverySlot.Name == sloteName
            select deliverySlot;

        return await query.AsNoTracking().Select(slot => slot.Id).FirstOrDefaultAsync();
    }

    public async Task MapDeliverySlotToSubOrderAsync(
        Guid slotId,
        Guid subOrderId,
        DateTime deliveryDate
    )
    {
        var deliverySlotSubOrderMap = await _deliverySlotSubOrderMapRepository.FindAsync(x =>
            x.SubOrderId == subOrderId
        );
        var slot = await Repository.GetAsync(x => x.Id == slotId);

        if (deliverySlotSubOrderMap is null)
        {
            deliverySlotSubOrderMap = new DeliverySlotSubOrderMap
            {
                SubOrderId = subOrderId,
                DeliveryDate = deliveryDate,
                SlotId = slotId,
                SlotName = slot.Name,
                TenantId = CurrentTenant.Id,
            };

            await _deliverySlotSubOrderMapRepository.InsertAsync(deliverySlotSubOrderMap);
        }
        else
        {
            deliverySlotSubOrderMap.SlotId = slotId;
            deliverySlotSubOrderMap.DeliveryDate = deliveryDate;
            deliverySlotSubOrderMap.SlotName = slot.Name;
            await _deliverySlotSubOrderMapRepository.UpdateAsync(deliverySlotSubOrderMap);
        }
    }

    public async Task<Guid> FindDeliverySlotByZoneIdAndModeIdAsync(
        DateTime deliveryDate,
        Guid? zoneId,
        DeliveryType deliveryType
    )
    {
        string slotName;
        Guid? slotId;

        if (deliveryType == DeliveryType.Pool)
        {
            slotName = DeliveriesConsts.PoolSlotName;
        }
        else if (zoneId is null)
        {
            slotName = DeliveriesConsts.UncodedSlotName;
        }
        else
        {
            slotId = await GetDeliverySlotIdByDeliveryDateAndZoneIdAsync(
                deliveryDate,
                zoneId.Value
            );
            if (slotId is not null)
                return slotId.Value;

            slotName = DeliveriesConsts.UncodedSlotName;
        }

        slotId = await GetDeliverySlotIdByDeliveryDateAndSlotNameAsync(deliveryDate, slotName);

        if (slotId is null)
            throw new UserFriendlyException($"{slotName} not found");

        return slotId.Value;
    }

    #endregion
}
