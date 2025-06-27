using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Orders;
using Volo.Abp.Application.Services;

namespace MAS.FloraFire.ClientPortal.OrderNotes;

public interface IOrderNoteAppService
    : ICrudAppService<
        OrderNoteDto,
        Guid,
        FilterPagedAndSortedOrderNoteResultRequestDto,
        CreateUpdateOrderNoteDto
    >
{
    Task CreateSubOrderNoteAsync(SubOrderDto subOrder);
    Task CreateOrderNoteAsync(OrderDto order);
    Task InsertManySubOrderNoteAsync(List<SubOrderDto> subOrders);
    Task InsertOrderNoteForPaymentAsync(Guid orderId, int orderNumber);
    Task InsertOrderNoteForRefundAsync(RefundPaymentDto refundPaymentDto);
}
