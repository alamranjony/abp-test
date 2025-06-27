using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Localization;
using MAS.FloraFire.ClientPortal.Orders;
using MAS.FloraFire.ClientPortal.Payment;
using MAS.FloraFire.ClientPortal.Permissions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace MAS.FloraFire.ClientPortal.PaymentHistories;

public class PaymentHistoryAppService
    : CrudAppService<
        PaymentHistory,
        PaymentHistoryDto,
        Guid,
        PagedAndSortedResultRequestDto,
        CreatePaymentHistoryDto
    >,
        IPaymentHistoryAppService
{
    private readonly IStringLocalizer<ClientPortalResource> _stringLocalizer;

    public PaymentHistoryAppService(
        IRepository<PaymentHistory, Guid> repository,
        IStringLocalizer<ClientPortalResource> stringLocalizer
    )
        : base(repository)
    {
        _stringLocalizer = stringLocalizer;
    }

    [Authorize(ClientPortalPermissions.Orders.CreateAndEdit)]
    public async Task<List<PaymentHistoryLookUpDto>> GetPaymentHistoriesByOrderIdAsync(Guid orderId)
    {
        var paymentHistoryQuery = await Repository.GetQueryableAsync();
        return await paymentHistoryQuery
            .AsNoTracking()
            .Where(x => x.OrderId == orderId && x.AmountCharged > 0)
            .Select(x => ObjectMapper.Map<PaymentHistory, PaymentHistoryLookUpDto>(x))
            .ToListAsync();
    }

    [Authorize(ClientPortalPermissions.Orders.CreateAndEdit)]
    public async Task<List<PaymentHistoryLookUpDto>> GetOrderRefundHistoriesByOrderIdAsync(
        Guid orderId
    )
    {
        var paymentHistoryQuery = await Repository.GetQueryableAsync();
        return await paymentHistoryQuery
            .AsNoTracking()
            .Where(x => x.OrderId == orderId && x.AmountCharged < 0)
            .Select(x => ObjectMapper.Map<PaymentHistory, PaymentHistoryLookUpDto>(x))
            .ToListAsync();
    }

    [Authorize(ClientPortalPermissions.Orders.CreateAndEdit)]
    public async Task<List<PaymentHistoryDto>> CreateManyAsync(
        List<CreatePaymentHistoryDto> CreatePaymentHistoryDtos
    )
    {
        var paymentHistories = ObjectMapper.Map<
            List<CreatePaymentHistoryDto>,
            List<PaymentHistory>
        >(CreatePaymentHistoryDtos);
        await Repository.InsertManyAsync(paymentHistories);
        return ObjectMapper.Map<List<PaymentHistory>, List<PaymentHistoryDto>>(paymentHistories);
    }

    [RemoteService(IsEnabled = false)]
    public async Task UpdatePaymentRefundStatusAsync(RefundPaymentDto refundPaymentDto)
    {
        var paymentHistoriesToBeUpdated = new List<PaymentHistory>();

        if (
            refundPaymentDto.PaymentMethod == PaymentMethod.Cash
            || refundPaymentDto.PaymentMethod == PaymentMethod.Check
        )
        {
            paymentHistoriesToBeUpdated = await Repository.GetListAsync(x =>
                x.OrderId == refundPaymentDto.OrderId
                && x.AmountCharged > 0
                && (x.PaymentMethod == PaymentMethod.Cash || x.PaymentMethod == PaymentMethod.Check)
            );
        }
        else
        {
            var paymentHistory = await Repository.FindAsync(x =>
                x.Id == refundPaymentDto.PaymentHistoryId
            );
            if (paymentHistory == null)
                throw new UserFriendlyException(
                    _stringLocalizer["PaymentHistory:PaymentHistoryNotFound"]
                );
            paymentHistoriesToBeUpdated.Add(paymentHistory);
        }

        paymentHistoriesToBeUpdated.ForEach(x => x.IsRefunded = true);

        await Repository.UpdateManyAsync(paymentHistoriesToBeUpdated);
    }

    public async Task UpdatePaymentRefundStatusForCROrdersAsync(RefundPaymentDto refundPaymentDto)
    {
        var paymentHistoriesToBeUpdated = await Repository.GetListAsync(x =>
            x.OrderId == refundPaymentDto.ParentOrderId && x.AmountCharged > 0
        );
        paymentHistoriesToBeUpdated.ForEach(x => x.IsRefunded = true);

        await Repository.UpdateManyAsync(paymentHistoriesToBeUpdated);
    }
}
