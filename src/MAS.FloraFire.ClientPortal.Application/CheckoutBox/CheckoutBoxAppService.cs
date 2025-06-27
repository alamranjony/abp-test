using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Deliveries;
using MAS.FloraFire.ClientPortal.Employees;
using MAS.FloraFire.ClientPortal.IRepositories;
using MAS.FloraFire.ClientPortal.Orders;
using MAS.FloraFire.ClientPortal.Permissions;
using MAS.FloraFire.ClientPortal.Products;
using MAS.FloraFire.ClientPortal.Recipients;
using MAS.FloraFire.ClientPortal.StateProvinces;
using MAS.FloraFire.ClientPortal.Stores;
using MAS.FloraFire.ClientPortal.UnapprovedCreditCardOrders;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace MAS.FloraFire.ClientPortal.CheckoutBox;

public class CheckoutBoxAppService(
    ICheckoutBoxRepository reportRepository,
    IRepository<Order, Guid> orderRepository,
    IRepository<Product, Guid> productRepository,
    IRepository<SubOrder, Guid> subOrderRepository,
    IRepository<Recipient, Guid> recipientRepository,
    IRepository<StateProvince, Guid> stateProvinceRepository,
    IRepository<DeliveryDetail, Guid> deliveryDetailRepository,
    IRepository<Store, Guid> storeRepository,
    IRepository<Employee, Guid> employeeRepository,
    IRepository<UnapprovedCreditCardOrder, Guid> unapprovedCreditCardRepository
) : ApplicationService
{
    [Authorize(ClientPortalPermissions.CheckoutBox.Default)]
    public async Task<List<CheckoutBoxDto>> GetCheckOutBoxListAsync(List<Guid> storeIds)
    {
        var queryResult = await reportRepository.GetCheckOutBoxListAsync(storeIds);
        var checkoutBoxDetails = queryResult
            .Select(ToCheckoutBoxDto)
            .OrderBy(x => (int)x.CategoryType)
            .ToList();

        return checkoutBoxDetails;
    }

    [Authorize(ClientPortalPermissions.CheckoutBox.Default)]
    public async Task<List<CheckoutBoxDetailsDto>> GetCheckoutBoxDetailsListAsync(
        CategoryType categoryType,
        List<Guid> storeIds
    )
    {
        var query = await BuildCheckoutBoxDetailsQueryAsync(categoryType, storeIds);
        return await query.AsNoTracking().ToListAsync();
    }

    [Authorize(ClientPortalPermissions.CheckoutBox.Default)]
    public async Task<PagedResultDto<CheckoutBoxDetailsDto>> GetCheckoutBoxDetailsListExportAsync(
        CategoryType categoryType,
        List<Guid> storeIds
    )
    {
        var query = await BuildCheckoutBoxDetailsQueryAsync(categoryType, storeIds);
        var totalCount = await query.CountAsync();
        var items = await query.AsNoTracking().ToListAsync();

        return new PagedResultDto<CheckoutBoxDetailsDto>(totalCount, items);
    }

    private async Task<IQueryable<CheckoutBoxDetailsDto>> BuildCheckoutBoxDetailsQueryAsync(
        CategoryType categoryType,
        List<Guid> storeIds
    )
    {
        var orderQuery = await orderRepository.GetQueryableAsync();
        var subOrderQuery = await subOrderRepository.GetQueryableAsync();
        var storeQuery = await storeRepository.GetQueryableAsync();
        var creditCardQuery = await unapprovedCreditCardRepository.GetQueryableAsync();
        var deliveryDetailQuery = await deliveryDetailRepository.GetQueryableAsync();
        var productQuery = await productRepository.GetQueryableAsync();
        var recipientQuery = await recipientRepository.GetQueryableAsync();
        var stateProvinceQuery = await stateProvinceRepository.GetQueryableAsync();
        var employeeQuery = await employeeRepository.GetQueryableAsync();

        var baseQuery =
            from order in orderQuery
            join store in storeQuery on order.CurrentStoreId equals store.Id
            join subOrder in subOrderQuery on order.Id equals subOrder.OrderId
            select new
            {
                order,
                store,
                subOrder,
            };

        baseQuery = categoryType switch
        {
            CategoryType.PendingWireOuts => from b in baseQuery
            where b.subOrder.DeliveryDetail != null
            join dd in deliveryDetailQuery on b.subOrder!.DeliveryDetail!.Id equals dd.Id
            where dd.DeliveryType == DeliveryType.WireOut && b.order.OrderType == OrderType.WO
            select b,

            CategoryType.PendingPhoneOut => from b in baseQuery
            where b.subOrder.DeliveryDetail != null
            join dd in deliveryDetailQuery on b.subOrder!.DeliveryDetail!.Id equals dd.Id
            where
                dd.DeliveryType == DeliveryType.PhoneOut && b.order.OrderStatus == OrderStatus.Hold
            select b,

            CategoryType.RejectsAndProblemWireOut => from b in baseQuery
            where b.subOrder.DeliveryDetail != null
            join dd in deliveryDetailQuery on b.subOrder!.DeliveryDetail!.Id equals dd.Id
            where
                dd.DeliveryType == DeliveryType.WireOut && b.order.OrderStatus == OrderStatus.Reject
            select b,

            CategoryType.OrdersToBeCleaned => baseQuery.Where(x =>
                x.order.OrderStatus == OrderStatus.InProgress
            ),

            CategoryType.InternetOrdersToBeCleaned => baseQuery.Where(x =>
                x.order.OrderStatus != OrderStatus.Complete && x.order.OrderType == OrderType.WI
            ),

            CategoryType.HospitalOrdersForRoomVerification => baseQuery.Where(x =>
                x.order.OrderStatus == OrderStatus.Review
                && x.order.ReviewStatus == ReviewStatus.Pending
                && x.subOrder.OccasionCode == OccasionCode.Hospital
            ),

            CategoryType.FuneralTimeVerification => baseQuery.Where(x =>
                x.order.OrderStatus == OrderStatus.Review
                && x.order.ReviewStatus == ReviewStatus.Pending
                && x.subOrder.OccasionCode == OccasionCode.Funeral
            ),

            CategoryType.EmployeeOrdersReview => from b in baseQuery
            join employee in employeeQuery on b.order.EmployeeId equals employee.EmployeeId
            where
                b.order.OrderStatus == OrderStatus.Review
                && b.order.ReviewStatus == ReviewStatus.Pending
                && !string.IsNullOrEmpty(b.order.EmployeeId)
            select b,

            CategoryType.OnHoldOrders => baseQuery.Where(x =>
                x.order.OrderStatus == OrderStatus.Hold
            ),

            CategoryType.UnapprovedCreditCards => from b in baseQuery
            join cc in creditCardQuery on b.order.Id equals cc.OrderId
            where b.order.OrderStatus != OrderStatus.Complete
            select b,

            CategoryType.FringeOrders => from b in baseQuery
            where b.subOrder.DeliveryDetail != null
            join dd in deliveryDetailQuery on b.subOrder!.DeliveryDetail!.Id equals dd.Id
            where
                dd.DeliveryType == DeliveryType.Fringe
                && b.order.OrderStatus == OrderStatus.Review
                && b.order.ReviewStatus == ReviewStatus.Pending
            select b,

            CategoryType.SpecialHandlingOrders => baseQuery.Where(x =>
                x.order.OrderStatus == OrderStatus.Review
                && x.order.ReviewType == ReviewType.SpecialHandling
                && x.order.ReviewStatus == ReviewStatus.Pending
            ),

            CategoryType.FraudCheck => baseQuery.Where(x =>
                x.order.OrderStatus == OrderStatus.Review
                && x.order.ReviewType == ReviewType.FraudCheck
                && x.order.ReviewStatus == ReviewStatus.Pending
            ),

            CategoryType.DeliveryProblems => baseQuery.Where(x =>
                x.order.OrderStatus == OrderStatus.Cancelled
                && x.subOrder.DeliveryStatus == SubOrderDeliveryStatus.Failed
            ),

            CategoryType.CustomerServiceProblem => baseQuery.Where(x =>
                x.order.OrderStatus == OrderStatus.Cancelled
                && x.order.ReplacementReasonValueId != null
            ),

            _ => baseQuery,
        };

        if (storeIds.Count > 0)
        {
            baseQuery = baseQuery.Where(x =>
                x.order.CurrentStoreId.HasValue && storeIds.Contains(x.order.CurrentStoreId.Value)
            );
        }

        baseQuery = baseQuery.Where(x =>
            x.subOrder.DeliveredDate.HasValue
            && x.subOrder.DeliveredDate.Value.Date == DateTime.UtcNow.Date
        );

        var finalQuery =
            from baseItem in baseQuery
            join product in productQuery on baseItem.subOrder.ProductId equals product.Id into pg
            from product in pg.DefaultIfEmpty()
            join recipient in recipientQuery
                on baseItem.subOrder.RecipientId equals recipient.Id
                into rg
            from recipient in rg.DefaultIfEmpty()
            join employee in employeeQuery
                on baseItem.order.EmployeeId equals employee.EmployeeId
                into employeGroup
            from employee in employeGroup.DefaultIfEmpty()
            join state in stateProvinceQuery on recipient.StateProvinceId equals state.Id into sg
            from state in sg.DefaultIfEmpty()
            select new CheckoutBoxDetailsDto
            {
                OrderId = baseItem.order.Id,
                OrderNumber = baseItem.order.OrderNumber,
                AssignedUserId = baseItem.order.AssignedUserId,
                OccasionCode = baseItem.subOrder != null ? baseItem.subOrder.OccasionCode : 0,
                DeliveryDate = baseItem.subOrder != null ? baseItem.subOrder.DeliveredDate : null,
                City = recipient != null ? recipient.City : "-",
                State = state != null ? state.Name : "-",
                RecipientName =
                    recipient != null ? recipient.FirstName + " " + recipient.LastName : "-",
                ProductDescription = product != null ? product.Description : "-",
                OrderAmount = baseItem.order.OrderTotal,
                WireService = baseItem.order.WireServiceType,
                OrderStatus = baseItem.order.OrderStatus,
                EmployeeName =
                    employee != null ? $"{employee.FirstName} {employee.LastName}" : string.Empty,
            };

        return finalQuery;
    }

    private static CheckoutBoxDto ToCheckoutBoxDto(Dictionary<string, object> row)
    {
        return new CheckoutBoxDto
        {
            CategoryType = GetEnum<CategoryType>(row, nameof(CheckoutBoxDto.CategoryType)),
            PastOrders = GetInt(row, nameof(CheckoutBoxDto.PastOrders)),
            TodaysOrders = GetInt(row, nameof(CheckoutBoxDto.TodaysOrders)),
            FutureOrders = GetInt(row, nameof(CheckoutBoxDto.FutureOrders)),
            TotalOrders = GetInt(row, nameof(CheckoutBoxDto.TotalOrders)),
        };
    }

    private static int GetInt(Dictionary<string, object> row, string key) =>
        row.TryGetValue(key, out var value) && value != null ? Convert.ToInt32(value) : 0;

    private static TEnum GetEnum<TEnum>(Dictionary<string, object> row, string key)
        where TEnum : struct
    {
        return
            row.TryGetValue(key, out var value)
            && value is string stringValue
            && Enum.TryParse<TEnum>(stringValue, ignoreCase: true, out var result)
            ? result
            : default;
    }
}
