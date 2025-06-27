using System;
using MAS.FloraFire.ClientPortal.Permissions;
using MAS.FloraFire.ClientPortal.Shared;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace MAS.FloraFire.ClientPortal.BatchPayments;

public class BatchInvoiceAppService
    : CrudAppService<
        BatchInvoice,
        BatchInvoiceDto,
        Guid,
        FilterPagedAndSortedResultRequestDto,
        CreateUpdateBatchInvoiceDto
    >,
        IBatchInvoiceAppService
{
    public BatchInvoiceAppService(IRepository<BatchInvoice, Guid> repository)
        : base(repository)
    {
        GetPolicyName = ClientPortalPermissions.BatchDetails.Default;
        GetListPolicyName = ClientPortalPermissions.BatchDetails.Default;
        CreatePolicyName = ClientPortalPermissions.BatchDetails.CreateAndEdit;
        UpdatePolicyName = ClientPortalPermissions.BatchDetails.CreateAndEdit;
        DeletePolicyName = ClientPortalPermissions.BatchDetails.Delete;
    }
}
