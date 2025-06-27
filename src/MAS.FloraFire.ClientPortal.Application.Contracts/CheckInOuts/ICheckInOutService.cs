using MAS.FloraFire.ClientPortal.Stores;
using MAS.FloraFire.ClientPortal.Values;
using MAS.FloraFire.ClientPortal.ValueTypeSettings.Employees;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace MAS.FloraFire.ClientPortal.CheckInOuts;
public interface ICheckInOutService : IApplicationService
{
    Task<bool> CreateUpdateCheckInOutAsync(CreateUpdateCheckInOutDto input, string employeeId, string pin);
    Task<CheckInOutDto> GetVerifiedCheckInOutAsync(string employeeId, string pin);
    Task<EmployeeSettingsDto> GetEmployeeValueTypeSettingAsync();
    Task<List<ValueDto>> GetAllDepartmentAsync(string department);
    Task<ListResultDto<StoreLookupDto>> GetStoreLookupAsync();
    Task AutoCheckoutEmployee();
}
