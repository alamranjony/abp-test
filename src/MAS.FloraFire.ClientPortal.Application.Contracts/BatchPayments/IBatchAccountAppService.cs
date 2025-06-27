using System;
using MAS.FloraFire.ClientPortal.Shared;
using Volo.Abp.Application.Services;

namespace MAS.FloraFire.ClientPortal.BatchPayments;

public interface IBatchAccountAppService
    : ICrudAppService<
        BatchAccountDto,
        Guid,
        FilterPagedAndSortedResultRequestDto,
        CreateUpdateBatchAccountDto
    > { }
