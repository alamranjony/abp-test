using System;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Shared;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace MAS.FloraFire.ClientPortal.Employees
{
    public interface IEmployeeAppService
        : ICrudAppService<
            EmployeeDto,
            Guid,
            FilterPagedAndSortedResultRequestDto,
            CreateUpdateEmployeeDto
        >
    {
        Task<bool> EmployeeIdExistsAsync(Guid id, string employeeId);
        Task<bool> EmailExistsAsync(Guid id, string email);
        Task<bool> UserNameExistsAsync(Guid id, string userName);
        Task<EmployeeValueTypeListDto> GetEmployeeValueTypeListAsync();
        Task<ListResultDto<EmployeeLookupDto>> GetEmployeeLookupAsync();
        Task<EmployeeDto?> GetCurrentEmployeeAsync();
        Task<bool> UserEligibilityForOpeningBalanceAsync(string employeeId, string pin);
        Task<bool> IsGenericUserAsync();
        Task<EmployeeDto?> GetEmployeeByEmployeeIdAsync(string employeeId);
    }
}
