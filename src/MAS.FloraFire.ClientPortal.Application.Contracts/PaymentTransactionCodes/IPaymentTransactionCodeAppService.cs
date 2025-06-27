using System;
using MAS.FloraFire.ClientPortal.Shared;
using Volo.Abp.Application.Services;

namespace MAS.FloraFire.ClientPortal.PaymentTransactionCodes;

public interface IPaymentTransactionCodeAppService
    : ICrudAppService<
        PaymentTransactionCodeDto,
        Guid,
        FilterPagedAndSortedResultRequestDto,
        CreateUpdatePaymentTransactionCodeDto
    > { }
