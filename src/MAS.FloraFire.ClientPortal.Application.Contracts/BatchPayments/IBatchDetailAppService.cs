using System;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Discounts;
using MAS.FloraFire.ClientPortal.Shared;
using Volo.Abp.Application.Services;

namespace MAS.FloraFire.ClientPortal.BatchPayments;

public interface IBatchDetailAppService
    : ICrudAppService<
        BatchDetailDto,
        Guid,
        FilterPagedAndSortedResultRequestDto,
        CreateUpdateBatchDetailDto
    >
{
    public Task<BatchDetailDto> SyncBatchBalanceDetailsAsync(Guid batchDetailId, decimal totalAppliedAmount);
}
