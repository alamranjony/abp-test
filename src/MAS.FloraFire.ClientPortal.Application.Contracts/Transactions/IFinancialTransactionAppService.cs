using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Orders;
using MAS.FloraFire.ClientPortal.Shared;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace MAS.FloraFire.ClientPortal.Transactions;

public interface IFinancialTransactionAppService
    : ICrudAppService<
        FinancialTransactionDto,
        Guid,
        FilterPagedAndSortedResultRequestDto,
        CreateUpdateFinancialTransactionDto
    >
{
    Task CreateManyAsync(
        List<CreateUpdateFinancialTransactionDto> createUpdateFinancialTransactionDtos
    );
    Task<PagedResultDto<FinancialTransactionDto>> GetListByCustomerIdAsync(
        Guid customerId,
        FilterPagedAndSortedResultRequestDto input
    );
    Task<ICollection<FinancialTransactionDto>> GetCustomerUnInvoicedTransactionsAsync(
        Guid customerId,
        Guid? masterId
    );

    public Task<List<FinancialTransactionDto>> GetAllInvoicesByCustomerNoAsync(int customerNo);
    public Task<FinancialTransactionDto?> GetFinancialTransactionByOrderIdAsync(Guid orderId);
    public Task CreateFinancialTransactionForCROrderAsync(OrderDto orderDto);
    public Task UpdateFinancialTransactionPaidAmountByOrderIdAsync(
        Guid orderId,
        decimal paidAmount,
        bool isPaymentIncrease
    );
}
