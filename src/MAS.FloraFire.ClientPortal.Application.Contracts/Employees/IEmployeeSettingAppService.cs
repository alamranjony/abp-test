using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace MAS.FloraFire.ClientPortal.Employees;

public interface IEmployeeSettingAppService : IApplicationService
{
    Task<EmployeeSettingDto> GetEmployeeSettingAsync();
    Task SaveEmployeeSettingAsync(EmployeeSettingDto input);
}
