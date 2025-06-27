using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Orders;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace MAS.FloraFire.ClientPortal.PaymentHistories;

public interface IPaymentHistoryAppService
    : ICrudAppService<
        PaymentHistoryDto,
        Guid,
        PagedAndSortedResultRequestDto,
        CreatePaymentHistoryDto
    >
{
    Task<List<PaymentHistoryLookUpDto>> GetPaymentHistoriesByOrderIdAsync(Guid orderId);
    public Task<List<PaymentHistoryDto>> CreateManyAsync(
        List<CreatePaymentHistoryDto> CreatePaymentHistoryDtos
    );
    public Task UpdatePaymentRefundStatusAsync(RefundPaymentDto refundPaymentDto);
    public Task UpdatePaymentRefundStatusForCROrdersAsync(RefundPaymentDto refundPaymentDto);
}
