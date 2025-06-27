using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace MAS.FloraFire.ClientPortal.Logs;

public interface IErrorLogMailSender : IApplicationService
{
    Task SendCriticalLogMailAsync(string subject, string body);
    Task SendErrorLogsAsync(IList<ErrorLogDto> errorLogDtos);
}
