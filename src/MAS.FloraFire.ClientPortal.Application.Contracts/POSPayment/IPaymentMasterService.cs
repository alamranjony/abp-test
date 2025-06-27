using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace MAS.FloraFire.ClientPortal.POSPayment;

public interface IPaymentMasterService
    : ICrudAppService<
        PaymentMasterWithDetailsDto,
        Guid,
        GetPaymentMasterListDto,
        CreateUpdatePaymentMasterDto
    >
{
    Task<List<PaymentDetailsDto>> GetSinglePaymentDetailsByMasterIdAsync(Guid masterId);
}
