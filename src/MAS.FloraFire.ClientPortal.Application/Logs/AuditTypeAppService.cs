using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Permissions;
using Microsoft.EntityFrameworkCore;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace MAS.FloraFire.ClientPortal.Logs;

public class AuditTypeAppService
    : CrudAppService<
        AuditType,
        AuditTypeDto,
        Guid,
        PagedAndSortedResultRequestDto,
        CreateUpdateAuditTypeDto
    >,
        IAuditTypeAppService
{
    public AuditTypeAppService(IRepository<AuditType, Guid> repository)
        : base(repository)
    {
        GetPolicyName = ClientPortalPermissions.Logs.Default;
        GetListPolicyName = ClientPortalPermissions.Logs.Default;
        CreatePolicyName = ClientPortalPermissions.Logs.Default;
        UpdatePolicyName = ClientPortalPermissions.Logs.Default;
        DeletePolicyName = ClientPortalPermissions.Logs.Default;
    }

    public async Task<ListResultDto<AuditTypeLookupDto>> GetAuditTypeLookupAsync()
    {
        var auditTypeQueryable = await Repository.GetQueryableAsync();
        var auditTypes = await AsyncExecuter.ToListAsync(
            auditTypeQueryable.AsNoTracking().OrderBy(c => c.Name)
        );

        return new ListResultDto<AuditTypeLookupDto>(
            ObjectMapper.Map<List<AuditType>, List<AuditTypeLookupDto>>(auditTypes.ToList())
        );
    }

    [RemoteService(isEnabled: false)]
    public async Task<AuditTypeDto?> GetBySystemKeyWordAsync(string systemKeyWord)
    {
        var query = await Repository.GetQueryableAsync();
        query = query.Where(e => e.SystemKeyWord == systemKeyWord);

        var auditType = await query.FirstOrDefaultAsync();
        if (auditType == null)
            return null;

        return await MapToGetOutputDtoAsync(auditType);
    }

    [RemoteService(isEnabled: false)]
    public override Task<AuditTypeDto> CreateAsync(CreateUpdateAuditTypeDto input)
    {
        return base.CreateAsync(input);
    }

    [RemoteService(isEnabled: false)]
    public override Task DeleteAsync(Guid id)
    {
        return base.DeleteAsync(id);
    }

    [RemoteService(isEnabled: false)]
    public override Task<AuditTypeDto> UpdateAsync(Guid id, CreateUpdateAuditTypeDto input)
    {
        return base.UpdateAsync(id, input);
    }
}
