using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Defaults;
using MAS.FloraFire.ClientPortal.Permissions;
using MAS.FloraFire.ClientPortal.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Identity;

namespace MAS.FloraFire.ClientPortal.Logs;

public class AuditLogAppService
    : CrudAppService<
        AuditLog,
        AuditLogDto,
        Guid,
        FilterPagedAndSortedAuditLogResultRequestDto,
        CreateUpdateAuditLogDto
    >,
        IAuditLogAppService
{
    private readonly IAuditTypeAppService _auditTypeAppService;
    private readonly HttpContext? _httpContext;
    private readonly IRepository<AuditType, Guid> _auditTypeRepository;
    private readonly IStoreContextService _storeContextService;
    private readonly IIdentityUserRepository _identityUserRepository;

    public AuditLogAppService(
        IRepository<AuditLog, Guid> repository,
        IAuditTypeAppService auditTypeAppService,
        IHttpContextAccessor httpContextAccessor,
        IRepository<AuditType, Guid> auditTypeRepository,
        IStoreContextService storeContextService,
        IIdentityUserRepository identityUserRepository
    )
        : base(repository)
    {
        GetPolicyName = ClientPortalPermissions.Logs.Default;
        GetListPolicyName = ClientPortalPermissions.Logs.Default;
        CreatePolicyName = ClientPortalPermissions.Logs.Default;
        UpdatePolicyName = ClientPortalPermissions.Logs.Default;
        DeletePolicyName = ClientPortalPermissions.Logs.Default;

        _auditTypeAppService = auditTypeAppService;
        _httpContext = httpContextAccessor.HttpContext;
        _auditTypeRepository = auditTypeRepository;
        _storeContextService = storeContextService;
        _identityUserRepository = identityUserRepository;
    }

    [CustomAuthorize(ClientPortalPermissions.Logs.Default, ClientPortalPermissions.Logs.View)]
    public override async Task<PagedResultDto<AuditLogDto>> GetListAsync(
        FilterPagedAndSortedAuditLogResultRequestDto input
    )
    {
        AuditTypeDto? auditType;
        var query = await Repository.WithDetailsAsync(e => e.AuditType!, e => e.Store!);

        if (input.SystemKeyWord is not null)
        {
            auditType = await _auditTypeAppService.GetBySystemKeyWordAsync(input.SystemKeyWord);

            if (auditType is null)
                return new PagedResultDto<AuditLogDto>();

            query = query.Where(e => e.AuditTypeId == auditType.Id);
        }

        if (input.StartDate.HasValue || input.EndDate.HasValue)
        {
            var start = input.StartDate ?? DateTime.MinValue;
            var end = input.EndDate ?? DateTime.MaxValue;
            query = query.Where(e => e.CreationTime.Date >= start && e.CreationTime.Date <= end);
        }

        var totalCount = await AsyncExecuter.CountAsync(query);
        List<AuditLogDto> auditLogDtos = [];
        if (totalCount > 0)
        {
            query = input.Sorting switch
            {
                "auditTye" => query.OrderBy(e => e.AuditType!.Name),
                "auditTye desc" => query.OrderByDescending(e => e.AuditType!.Name),
                _ => ApplySorting(query, input),
            };
            query = ApplyPaging(query, input);

            var auditLogs = await AsyncExecuter.ToListAsync(query);

            var userIds = auditLogs
                .Where(e => e.CreatorId != null)
                .Select(e => e.CreatorId!.Value)
                .Distinct()
                .ToList();

            var userLookup = (
                await _identityUserRepository.GetListByIdsAsync(userIds)
            ).ToImmutableDictionary(e => e.Id, e => e.UserName);

            auditLogDtos = await MapToGetListOutputDtosAsync(auditLogs);
            auditLogDtos.ForEach(e =>
            {
                if (
                    e.CreatorId.HasValue && userLookup.TryGetValue(e.CreatorId.Value, out var value)
                )
                    e.UserName = value;
            });
        }

        return new PagedResultDto<AuditLogDto>(totalCount, auditLogDtos);
    }

    [RemoteService(isEnabled: false)]
    public override Task<AuditLogDto> CreateAsync(CreateUpdateAuditLogDto input)
    {
        return base.CreateAsync(input);
    }

    [RemoteService(isEnabled: false)]
    public override Task<AuditLogDto> UpdateAsync(Guid id, CreateUpdateAuditLogDto input)
    {
        return base.UpdateAsync(id, input);
    }

    [RemoteService(isEnabled: false)]
    public async Task InsertAuditLogAsync(
        string systemKeyword,
        string comment,
        string? entityName = null,
        Guid? entityId = null
    )
    {
        var currentStore = await _storeContextService.GetCurrentStoreAsync();
        var auditType = await _auditTypeAppService.GetBySystemKeyWordAsync(systemKeyword);

        var auditLog = new CreateUpdateAuditLogDto
        {
            Comment = comment,
            EntityName = entityName,
            EntityId = entityId,
            IpAddress = _httpContext?.Connection.RemoteIpAddress?.ToString() ?? string.Empty,
            AuditTypeId = auditType?.Id ?? Guid.Empty,
            StoreId = currentStore?.Id,
        };

        await CreateAsync(auditLog);
    }

    [RemoteService(isEnabled: false)]
    public async Task<List<AuditLogWorkerDto>> GetLastSevenDaysAuditLogs()
    {
        var days = DateTime.UtcNow.AddDays(AuditLogEmailDefaults.AuditLogsRetentionPeriod * (-1));

        var auditLogsDto = await AsyncExecuter.ToListAsync(
            (await Repository.GetQueryableAsync())
                .Where(al => al.CreationTime >= days)
                .Join(
                    await _auditTypeRepository.GetQueryableAsync(),
                    al => al.AuditTypeId,
                    at => at.Id,
                    (al, at) =>
                        new
                        {
                            at.Name,
                            al.Comment,
                            al.IpAddress,
                            al.CreationTime,
                        }
                )
                .OrderByDescending(a => a.CreationTime)
                .Select(a => new AuditLogWorkerDto
                {
                    AuditType = a.Name,
                    Comment = a.Comment,
                    IpAddress = a.IpAddress,
                    CreationTime = a.CreationTime,
                })
        );

        return auditLogsDto;
    }
}
