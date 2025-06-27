using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace MAS.FloraFire.ClientPortal.SalesCommissions
{
    public interface ICommissionOnWireOrderAppService
        : ICrudAppService<
            CommissionOnWireOrderDto,
            Guid,
            PagedAndSortedResultRequestDto,
            CreateUpdateCommissionOnWireOrderDto
        >
    {
        Task<IList<CommissionOnWireOrderDto>> CreateListAsync(
            Guid commissionId,
            IList<CreateUpdateCommissionOnWireOrderDto> input
        );
        Task<IList<CommissionOnWireOrderDto>> UpdateListAsync(
            Guid commissionId,
            IList<CommissionOnWireOrderDto> input
        );
        Task<IList<CommissionOnWireOrderDto>> GetListByCommissionIdAsync(Guid commissionId);
    }
}
