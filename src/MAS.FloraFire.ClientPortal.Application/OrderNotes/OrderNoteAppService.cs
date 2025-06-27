using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Localization;
using MAS.FloraFire.ClientPortal.Orders;
using MAS.FloraFire.ClientPortal.PaymentHistories;
using MAS.FloraFire.ClientPortal.Permissions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Identity;
using Product = MAS.FloraFire.ClientPortal.Products.Product;

namespace MAS.FloraFire.ClientPortal.OrderNotes;

public class OrderNoteAppService
    : CrudAppService<
        OrderNote,
        OrderNoteDto,
        Guid,
        FilterPagedAndSortedOrderNoteResultRequestDto,
        CreateUpdateOrderNoteDto
    >,
        IOrderNoteAppService
{
    #region Fields

    private readonly IRepository<Product> _productRepository;
    private readonly IRepository<Order> _orderRepository;
    private readonly IStringLocalizer<ClientPortalResource> _stringLocalizer;
    private readonly IRepository<OrderNote> _orderNoteRepository;
    private readonly IRepository<PaymentHistory> _paymentHistoryRepository;
    private readonly IIdentityUserRepository _identityUserRepository;
    #endregion


    #region Ctor

    public OrderNoteAppService(
        IRepository<OrderNote, Guid> repository,
        IStringLocalizer<ClientPortalResource> stringLocalizer,
        IRepository<Order> orderRepository,
        IRepository<Product> productRepository,
        IRepository<OrderNote> orderNoteRepository,
        IRepository<PaymentHistory> paymentHistoryRepository,
        IIdentityUserRepository identityUserRepository
    )
        : base(repository)
    {
        _stringLocalizer = stringLocalizer;
        _orderRepository = orderRepository;
        _productRepository = productRepository;
        _orderNoteRepository = orderNoteRepository;
        _paymentHistoryRepository = paymentHistoryRepository;
        _identityUserRepository = identityUserRepository;
    }

    #endregion

    #region Methods

    [Authorize(ClientPortalPermissions.Orders.ViewNotepad)]
    public override async Task<PagedResultDto<OrderNoteDto>> GetListAsync(
        FilterPagedAndSortedOrderNoteResultRequestDto input
    )
    {
        var query = await Repository.GetQueryableAsync();

        if (!string.IsNullOrEmpty(input.KeyWord))
        {
            query = query.Where(x => x.Note.Contains(input.KeyWord));
        }

        if (input.OrderNoteType.HasValue)
        {
            query = query.Where(x => (int)x.OrderNoteType == input.OrderNoteType.Value);
        }

        var totalCount = await query.CountAsync();
        var items = await query
            .OrderBy(input.Sorting ?? $"{nameof(OrderNote.OrderNumber)} desc")
            .PageBy(input.SkipCount, input.MaxResultCount)
            .ToListAsync();

        var userIds = items
            .Where(e => e.CreatorId != null)
            .Select(e => e.CreatorId!.Value)
            .Distinct()
            .ToList();
        var userLookup = (
            await _identityUserRepository.GetListByIdsAsync(userIds)
        ).ToImmutableDictionary(e => e.Id, e => e.UserName);

        var orderNoteDtos = ObjectMapper.Map<List<OrderNote>, List<OrderNoteDto>>(items);

        orderNoteDtos.ForEach(e =>
        {
            if (e.CreatorId.HasValue && userLookup.TryGetValue(e.CreatorId.Value, out var userName))
                e.UserName = userName;
        });

        return new PagedResultDto<OrderNoteDto>(totalCount, orderNoteDtos);
    }

    [Authorize(ClientPortalPermissions.Orders.CreateAndEdit)]
    public async Task CreateOrderNoteAsync(OrderDto order)
    {
        var orderNote = new CreateUpdateOrderNoteDto
        {
            Note = $"{_stringLocalizer["Pos:NotepadOrderCreated"]}",
            OrderNoteType = OrderNoteType.OrderEntry,
            OrderNumber = order.OrderNumber,
        };

        var product = await _productRepository.GetAsync(x =>
            x.Id == order.SubOrderDtos[0].ProductId
        );

        var orderNoteForSubOrder = new CreateUpdateOrderNoteDto
        {
            Note = $"{_stringLocalizer["Pos:NotepadOrderItemCreated"]} {product.Name}",
            OrderNoteType = OrderNoteType.OrderItem,
            OrderNumber = order.OrderNumber,
        };

        await CreateAsync(orderNote);

        await CreateAsync(orderNoteForSubOrder);
    }

    public async Task CreateSubOrderNoteAsync(SubOrderDto subOrder)
    {
        var order = await _orderRepository.GetAsync(x => x.Id == subOrder.OrderId);

        var product = await _productRepository.GetAsync(x => x.Id == subOrder.ProductId);

        var orderNoteForSubOrder = new CreateUpdateOrderNoteDto
        {
            Note = $"{_stringLocalizer["Pos:NotepadOrderItemCreated"]} {product.Name}",
            OrderNoteType = OrderNoteType.OrderItem,
            OrderNumber = order.OrderNumber,
        };

        await CreateAsync(orderNoteForSubOrder);
    }

    public async Task InsertManySubOrderNoteAsync(List<SubOrderDto> subOrders)
    {
        var productIds = subOrders.Select(suborder => suborder.ProductId).Distinct().ToList();

        var orderNotelist = new List<OrderNote>();

        var order = await _orderRepository.GetAsync(order => order.Id == subOrders[0].OrderId);
        var products = await _productRepository.GetListAsync(product =>
            productIds.Contains(product.Id)
        );

        foreach (var item in subOrders)
        {
            var product = products.FirstOrDefault(x => x.Id == item.ProductId);
            if (product is not null)
            {
                var orderNoteForSubOrder = new OrderNote
                {
                    Note = $"{_stringLocalizer["Pos:NotepadOrderItemCreated"]} {product.Name}",
                    OrderNoteType = OrderNoteType.OrderItem,
                    OrderNumber = order.OrderNumber,
                };
                orderNotelist.Add(orderNoteForSubOrder);
            }
        }

        await _orderNoteRepository.InsertManyAsync(orderNotelist);
    }

    public async Task InsertOrderNoteForPaymentAsync(Guid orderId, int orderNumber)
    {
        var orderPaymentHistories = await _paymentHistoryRepository.GetListAsync(x =>
            x.OrderId == orderId
        );

        if (!orderPaymentHistories.Any())
            return;

        var paymentMethodNames = string.Join(
            ", ",
            orderPaymentHistories
                .Select(x => x.PaymentMethod)
                .Distinct()
                .Select(x => Enum.GetName(x))
        );

        var orderNoteForPayment = new CreateUpdateOrderNoteDto
        {
            Note = $"{_stringLocalizer["Pos:NotepadPayment"]} {paymentMethodNames}",
            OrderNoteType = OrderNoteType.Payment,
            OrderNumber = orderNumber,
        };

        await CreateAsync(orderNoteForPayment);
    }

    [Authorize(ClientPortalPermissions.Orders.CreateAndEdit)]
    public async Task InsertOrderNoteForRefundAsync(RefundPaymentDto refundPaymentDto)
    {
        var order = await _orderRepository.FindAsync(x => x.Id == refundPaymentDto.OrderId);
        if (order is null)
            throw new UserFriendlyException(_stringLocalizer["Order:NotFoundException"]);

        var orderNoteForPayment = new CreateUpdateOrderNoteDto
        {
            Note =
                $"${Math.Abs(refundPaymentDto.PaidAmount)} is refunded in {Enum.GetName(refundPaymentDto.PaymentMethod)}",
            OrderNoteType = OrderNoteType.Payment,
            OrderNumber = order.OrderNumber,
        };

        await CreateAsync(orderNoteForPayment);
    }

    #endregion
}
