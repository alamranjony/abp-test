using System;
using MAS.FloraFire.ClientPortal.Shared;
using Volo.Abp.Application.Services;

namespace MAS.FloraFire.ClientPortal.BatchPayments;

public interface IBatchInvoiceAppService
    : ICrudAppService<
        BatchInvoiceDto,
        Guid,
        FilterPagedAndSortedResultRequestDto,
        CreateUpdateBatchInvoiceDto
    > { }
