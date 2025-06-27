using System;
using System.Linq;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Permissions;
using Microsoft.AspNetCore.Authorization;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace MAS.FloraFire.ClientPortal.Logs;

[Authorize(ClientPortalPermissions.Host)]
public class ErrorLogAppService
    : CrudAppService<
        ErrorLog,
        ErrorLogDto,
        int,
        FilterPagedAndSortedErrorLogResultRequestDto,
        CreateUpdateErrorLogDto
    >,
        IErrorLogAppService
{
    #region Ctor

    public ErrorLogAppService(IRepository<ErrorLog, int> repository)
        : base(repository) { }

    #endregion

    #region Methods

    public override async Task<PagedResultDto<ErrorLogDto>> GetListAsync(
        FilterPagedAndSortedErrorLogResultRequestDto input
    )
    {
        var query = await Repository.GetQueryableAsync();

        if (input.LogLevelId != 0)
            query = query.Where(e => e.Level == ((LogLevel)input.LogLevelId).ToString());

        if (input.StartDate.HasValue || input.EndDate.HasValue)
        {
            var start = input.StartDate ?? DateTime.MinValue;
            var end = input.EndDate ?? DateTime.MaxValue;
            query = query.Where(e =>
                e.TimeStamp.Date >= start.Date && e.TimeStamp.Date <= end.Date
            );
        }

        var totalCount = await AsyncExecuter.CountAsync(query);

        query = ApplySorting(query, input);
        query = ApplyPaging(query, input);

        var errorLogs = await AsyncExecuter.ToListAsync(query);
        var error = await MapToGetListOutputDtosAsync(errorLogs);

        return new PagedResultDto<ErrorLogDto>(totalCount, error);
    }

    [RemoteService(false)]
    public override Task<ErrorLogDto> UpdateAsync(int id, CreateUpdateErrorLogDto input)
    {
        return base.UpdateAsync(id, input);
    }

    [RemoteService(false)]
    public override Task<ErrorLogDto> CreateAsync(CreateUpdateErrorLogDto input)
    {
        return base.CreateAsync(input);
    }

    #endregion
}
