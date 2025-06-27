using System;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace MAS.FloraFire.ClientPortal.SalesCommissions
{
    public interface ICommissionAppService
        : ICrudAppService<
            CommissionDto,
            Guid,
            PagedAndSortedResultRequestDto,
            CreateUpdateCommissionDto
        >
    {
        Task<CommissionDto?> GetCommissionByEmployeeIdAsync(CommissionFilter filter);
    }
}
