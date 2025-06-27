using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace MAS.FloraFire.ClientPortal.SalesCommissions
{
    public interface ICommissionOnLocalOrderAppService
        : ICrudAppService<
            CommissionOnLocalOrderDto,
            Guid,
            PagedAndSortedResultRequestDto,
            CreateUpdateCommissionOnLocalOrderDto
        >
    {
        Task<IList<CommissionOnLocalOrderDto>> CreateListAsync(
            Guid commissionId,
            IList<CreateUpdateCommissionOnLocalOrderDto> input
        );
        Task<IList<CommissionOnLocalOrderDto>> UpdateListAsync(
            Guid commissionId,
            IList<CommissionOnLocalOrderDto> input
        );
        Task<IList<CommissionOnLocalOrderDto>> GetListByCommissionIdAsync(Guid commissionId);
    }
}
