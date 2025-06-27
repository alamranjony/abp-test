using Volo.Abp.Application.Services;

namespace MAS.FloraFire.ClientPortal.Logs;

public interface IErrorLogAppService
    : ICrudAppService<ErrorLogDto, int, FilterPagedAndSortedErrorLogResultRequestDto, CreateUpdateErrorLogDto>
{
}