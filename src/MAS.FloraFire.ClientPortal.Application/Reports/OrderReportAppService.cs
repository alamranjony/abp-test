using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Common;
using MAS.FloraFire.ClientPortal.Countries;
using MAS.FloraFire.ClientPortal.Customers;
using MAS.FloraFire.ClientPortal.Employees;
using MAS.FloraFire.ClientPortal.Orders;
using MAS.FloraFire.ClientPortal.PaymentHistories;
using MAS.FloraFire.ClientPortal.Permissions;
using MAS.FloraFire.ClientPortal.PhoneDirectories;
using MAS.FloraFire.ClientPortal.Products;
using MAS.FloraFire.ClientPortal.Recipients;
using MAS.FloraFire.ClientPortal.StateProvinces;
using MAS.FloraFire.ClientPortal.Stores;
using MAS.FloraFire.ClientPortal.Transactions;
using MAS.FloraFire.ClientPortal.Values;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace MAS.FloraFire.ClientPortal.Reports;

public class OrderReportAppService : ApplicationService, IOrderReportAppService
{
    private readonly IRepository<Order, Guid> _orderRepository;
    private readonly IRepository<SubOrder, Guid> _subOrderRepository;
    private readonly IRepository<Store, Guid> _storeRepository;
    private readonly IRepository<Product, Guid> _productRepository;
    private readonly IRepository<Customer, Guid> _customerRepository;
    private readonly IRepository<Employee, Guid> _employeeRepository;
    private readonly IRepository<Recipient, Guid> _recipientRepository;
    private readonly IRepository<DeliveryDetail, Guid> _deliveryDetailRepository;
    private readonly IRepository<PaymentHistory, Guid> _paymentHistoryRepository;
    private readonly IRepository<FinancialTransaction, Guid> _financialTransactionRepository;
    private readonly IRepository<Country, Guid> _countryRepository;
    private readonly IRepository<StateProvince, Guid> _stateProvinceRepository;
    private readonly IRepository<PhoneDirectory, Guid> _phoneDirectoryRepository;
    private readonly IRepository<Value, Guid> _valueRepository;

    public OrderReportAppService(
        IRepository<Order, Guid> orderRepository,
        IRepository<SubOrder, Guid> subOrderRepository,
        IRepository<Store, Guid> storeRepository,
        IRepository<Product, Guid> productRepository,
        IRepository<Customer, Guid> customerRepository,
        IRepository<Employee, Guid> employeeRepository,
        IRepository<Recipient, Guid> recipientRepository,
        IRepository<DeliveryDetail, Guid> deliveryDetailRepository,
        IRepository<PaymentHistory, Guid> paymentHistoryRepository,
        IRepository<FinancialTransaction, Guid> financialTransactionRepository,
        IRepository<Country, Guid> countryRepository,
        IRepository<StateProvince, Guid> stateProvinceRepository,
        IRepository<PhoneDirectory, Guid> phoneDirectoryRepository,
        IRepository<Value, Guid> valueRepository
    )
    {
        _orderRepository = orderRepository;
        _subOrderRepository = subOrderRepository;
        _storeRepository = storeRepository;
        _productRepository = productRepository;
        _customerRepository = customerRepository;
        _employeeRepository = employeeRepository;
        _recipientRepository = recipientRepository;
        _deliveryDetailRepository = deliveryDetailRepository;
        _paymentHistoryRepository = paymentHistoryRepository;
        _financialTransactionRepository = financialTransactionRepository;
        _countryRepository = countryRepository;
        _stateProvinceRepository = stateProvinceRepository;
        _phoneDirectoryRepository = phoneDirectoryRepository;
        _valueRepository = valueRepository;
    }

    [Authorize(ClientPortalPermissions.Reports.OrderMasterListReport)]
    public async Task<List<SubOrderControlListDto>> GenerateOrderMasterListReportAsync(
        FilterPagedAndSortedOrderControlListResultRequestDto filterParams
    )
    {
        var query = await BuildOrderMasterListReportQueryAsync(filterParams);
        var orderItems = await query.AsNoTracking().ToListAsync();

        return orderItems
            .GroupBy(c => c.OrderNumber)
            .Select(c =>
            {
                var item = c.First();

                bool isSplitPayment =
                    c.Where(c => c.PaymentMethod.HasValue)
                        .Select(c => c.PaymentMethod)
                        .Distinct()
                        .Count() > 1;
                var deliveredDates = c.Where(c => c.DeliveredDate.HasValue)
                    .Select(c => c.DeliveredDate!.Value.ToString("MM/dd/yyyy"))
                    .Distinct()
                    .ToList();

                var uniqueSubOrders = c.GroupBy(x => x.SubOrderId).Select(g => g.First()).ToList();
                decimal merchandiseAmount = Math.Round(uniqueSubOrders.Sum(d => d.Amount), 2);
                decimal relayFee = Math.Round(uniqueSubOrders.Sum(d => d.RelayFee), 2);

                decimal totalAmount =
                    merchandiseAmount
                    + relayFee
                    + item.DeliveryFee
                    + item.TaxAmount
                    - item.DiscountAmount;

                return new SubOrderControlListDto
                {
                    OrderId = item.OrderId,
                    OrderNumber = c.Key,
                    OrderType = item.OrderType,
                    OrderStatus = item.OrderStatus,
                    TransactionType = item.TransactionType,
                    DeliveryCategory = item.DeliveryCategory,
                    OriginalStoreId = item.OriginalStoreId,
                    OriginalStoreCode = item.OriginalStoreCode,
                    OriginalStoreName = item.OriginalStoreName,
                    PaymentMethod = item.PaymentMethod,
                    SalesRepresentative = item.SalesRepresentative,
                    SalesRepresentativeId = item.SalesRepresentativeId,
                    RecipientName = item.RecipientName,
                    CustomerName = item.CustomerName,
                    OrderDate = item.OrderDate,
                    PostDate = item.PostDate,
                    Amount = merchandiseAmount,
                    DiscountAmount = item.DiscountAmount,
                    DeliveryFee = item.DeliveryFee,
                    TaxAmount = item.TaxAmount,
                    TotalAmount = totalAmount,
                    IsSplitPayment = isSplitPayment,
                    DeliveredDates =
                        deliveredDates.Count > 0 ? string.Join(", ", deliveredDates) : string.Empty,
                };
            })
            .Where(c =>
                (filterParams.MinPriceRange is null || c.Amount >= filterParams.MinPriceRange)
                && (filterParams.MaxPriceRange is null || c.Amount <= filterParams.MaxPriceRange)
            )
            .OrderBy(c => c.OrderNumber)
            .ToList();
    }

    private async Task<IQueryable<SubOrderControlListDto>> BuildOrderMasterListReportQueryAsync(
        FilterPagedAndSortedOrderControlListResultRequestDto filterParams
    )
    {
        var ordersQueryable = await _orderRepository.GetQueryableAsync();
        var subOrdersQueryable = await _subOrderRepository.GetQueryableAsync();
        var employeesQueryable = await _employeeRepository.GetQueryableAsync();
        var productsQueryable = await _productRepository.GetQueryableAsync();
        var storesQueryable = await _storeRepository.GetQueryableAsync();
        var deliveryDetailsQueryable = await _deliveryDetailRepository.GetQueryableAsync();
        var paymentHistoriesQueryable = await _paymentHistoryRepository.GetQueryableAsync();
        var financialTransactionsQueryable =
            await _financialTransactionRepository.GetQueryableAsync();
        var recipientsQueryable = await _recipientRepository.GetQueryableAsync();
        var customerQueryable = await _customerRepository.GetQueryableAsync();
        var countryQueryable = await _countryRepository.GetQueryableAsync();
        var stateProvinceQueryable = await _stateProvinceRepository.GetQueryableAsync();
        var phoneDirectoryQueryable = await _phoneDirectoryRepository.GetQueryableAsync();

        if (filterParams.FilterDateCategory == FilterDateCategory.OrderDate)
        {
            ordersQueryable = ordersQueryable.ApplyCreatedDateFilters(filterParams);
        }
        if (filterParams.FilterDateCategory == FilterDateCategory.DeliveryDate)
        {
            subOrdersQueryable = subOrdersQueryable.ApplySubOrderDeliveredDateFilters(filterParams);
        }

        ordersQueryable = ordersQueryable
            .ApplyOrderStatusFilter(filterParams)
            .ApplyOrderTypeFilter(filterParams)
            .ApplyPaymentStatusFilter(filterParams)
            .ApplyStoreFilters(filterParams);
        subOrdersQueryable = subOrdersQueryable
            .ApplyOccasionFilters(filterParams)
            .ApplyDeliveryCategoryFilters(filterParams);
        productsQueryable = productsQueryable
            .ApplyProductTypeFilters(filterParams)
            .ApplyProductDepartmentFilters(filterParams);
        employeesQueryable = employeesQueryable.ApplyEmployeeClassFilters(filterParams);

        var query =
            from order in ordersQueryable
            join subOrder in subOrdersQueryable on order.Id equals subOrder.OrderId
            join employee in employeesQueryable on order.EmployeeId equals employee.EmployeeId
            join product in productsQueryable on subOrder.ProductId equals product.Id
            join originalStore in storesQueryable
                on order.CurrentStoreId equals originalStore.Id
                into originalStoreGroup
            from originalStore in originalStoreGroup.DefaultIfEmpty()
            join deliveryDetail in deliveryDetailsQueryable
                on subOrder.DeliveryDetailId equals deliveryDetail.Id
                into deliveryDetailsGroup
            from deliveryDetail in deliveryDetailsGroup.DefaultIfEmpty()
            join paymenthistory in paymentHistoriesQueryable
                on order.Id equals paymenthistory.OrderId
                into paymenthistoryGroup
            from paymenthistory in paymenthistoryGroup.DefaultIfEmpty()
            join financialTransaction in financialTransactionsQueryable
                on order.Id equals financialTransaction.OrderId
                into financialTransactionGroup
            from financialTransaction in financialTransactionGroup.DefaultIfEmpty()
            join recipient in recipientsQueryable
                on subOrder.RecipientId equals recipient.Id
                into recipientGroup
            from recipient in recipientGroup.DefaultIfEmpty()
            join recipientCountry in countryQueryable
                on recipient.CountryId equals recipientCountry.Id
                into recipientCountryGroup
            from recipientCountry in recipientCountryGroup.DefaultIfEmpty()
            join recipientState in stateProvinceQueryable
                on recipient.StateProvinceId equals recipientState.Id
                into recipientStateGroup
            from recipientState in recipientStateGroup.DefaultIfEmpty()
            join customer in customerQueryable
                on order.CustomerId equals customer.Id
                into customerGroup
            from customer in customerGroup.DefaultIfEmpty()
            join customerCountry in countryQueryable
                on customer.CountryId equals customerCountry.Id
                into customerCountryGroup
            from customerCountry in customerCountryGroup.DefaultIfEmpty()
            join customerState in stateProvinceQueryable
                on customer.StateProvinceId equals customerState.Id
                into customerStateGroup
            from customerState in customerStateGroup.DefaultIfEmpty()
            join customerPhoneDirectories in phoneDirectoryQueryable
                on customer.Id equals customerPhoneDirectories.EntityId
                into customerPhoneDirectoriesGroup
            from customerPhoneDirectories in customerPhoneDirectoriesGroup.DefaultIfEmpty()
            where
                (
                    !filterParams.PaymentMethod.HasValue
                    || (paymenthistory.PaymentMethod == filterParams.PaymentMethod)
                )
                && (
                    string.IsNullOrEmpty(filterParams.Keyword)
                    || (
                        recipient != null
                        && (recipient.FirstName + " " + recipient.LastName).Contains(
                            filterParams.Keyword
                        )
                    )
                    || (customer != null && customer.Name.Contains(filterParams.Keyword))
                    || (
                        customer != null
                        && customerState != null
                        && customerCountry != null
                        && (
                            customer.Address1
                            + " "
                            + customer.Address2
                            + " "
                            + customer.City
                            + " "
                            + customerState.Name
                            + " "
                            + customerCountry.Name
                            + " "
                            + customer.Zip
                        ).Contains(filterParams.Keyword)
                    )
                    || (
                        recipient != null
                        && recipientState != null
                        && recipientCountry != null
                        && (
                            recipient.Address1
                            + " "
                            + recipient.Address2
                            + " "
                            + recipient.City
                            + " "
                            + recipientState.Name
                            + " "
                            + recipientCountry.Name
                            + " "
                            + recipient.ZipCode
                        ).Contains(filterParams.Keyword)
                    )
                    || (customer != null && customer.City.Contains(filterParams.Keyword))
                    || (recipient != null && recipient.City.Contains(filterParams.Keyword))
                    || (
                        customerPhoneDirectories != null
                        && customerPhoneDirectories.PhoneNumber.Contains(filterParams.Keyword)
                    )
                    || (
                        recipient != null
                        && (
                            !string.IsNullOrEmpty(recipient.PhoneNumber)
                            && recipient.PhoneNumber.Contains(filterParams.Keyword)
                        )
                    )
                    || (product != null && product.Name.Contains(filterParams.Keyword))
                    || (product != null && product.ProductCode.Contains(filterParams.Keyword))
                    || (product != null && product.Description.Contains(filterParams.Keyword))
                )
            select new SubOrderControlListDto
            {
                OrderId = order.Id,
                SubOrderId = subOrder.Id,
                OrderNumber = order.OrderNumber,
                OrderType = order.OrderType,
                OrderStatus = order.OrderStatus,
                CustomerId = customer.CustomerId,
                CustomerName = customer.Name,
                CustomerFullAddress = CommonHelper.GetFullAddress(
                    customer.Address1,
                    customer.Address2,
                    customer.City,
                    customerState.Name,
                    customerCountry.Name,
                    customer.Zip
                ),
                CustomerCity = customer.City,
                CustomerPhoneNo = customerPhoneDirectories.PhoneNumber,
                SalesRepresentative = employee.DisplayName,
                EmployeeDepartmentValueId = employee.DepartmentValueId,
                ProductName = product.Name,
                ProductId = product.Id,
                ProductCode = product.ProductCode,
                ProductDescription = product.Description,
                ProductTypeValueId = product.ProductTypeValueId,
                DepartmentValueId = product.DepartmentValueId,
                SubOrderDeliveryStatus = subOrder.DeliveryStatus,
                DeliveryDate = deliveryDetail.DeliveryToDate,
                DeliveryCategory = subOrder.DeliveryCategory,
                OriginalStoreId = order.CurrentStoreId,
                OriginalStoreName = originalStore.StoreName,
                OriginalStoreCode = originalStore.StoreCode,
                OrderDate = order.CreationTime,
                DeliveredDate = subOrder.DeliveredDate,
                TransactionType =
                    financialTransaction != null ? financialTransaction.TransactionType : null,
                PostDate = financialTransaction != null ? financialTransaction.PostDate : null,
                Recipient = recipient != null ? recipient.Id.ToString() : string.Empty,
                RecipientName =
                    recipient != null
                        ? $"{recipient.FirstName} {recipient.LastName}"
                        : string.Empty,
                RecipientFullAddress =
                    recipient != null
                        ? CommonHelper.GetFullAddress(
                            recipient.Address1,
                            recipient.Address2,
                            recipient.City,
                            recipientState.Name,
                            recipientCountry.Name,
                            recipient.ZipCode
                        )
                        : string.Empty,
                RecipientCity = recipient != null ? recipient.City : string.Empty,
                RecipientPhoneNo = recipient.PhoneNumber ?? string.Empty,
                PaymentMethod = paymenthistory != null ? paymenthistory.PaymentMethod : null,
                Amount = subOrder.SubTotal,
                UnitPrice = product.UnitCost,
                Quantity = subOrder.Qty,
                DiscountAmount = order.OrderDiscount,
                DeliveryFee = order.DeliveryTotal,
                RelayFee = subOrder.RelayFee,
                TaxAmount = order.TaxAmount,
                TipAmount = order.TipAmount,
            };

        return query;
    }

    [Authorize(ClientPortalPermissions.Reports.CancellationCreditAndReplacementsReport)]
    public async Task<List<SubOrderControlListDto>> GenerateCreditAndReplacementOrdersReportAsync(
        FilterPagedAndSortedOrderControlListResultRequestDto filter
    )
    {
        var query = await BuildCreditAndReplacementOrdersReportQueryAsync(filter);
        return await query.AsNoTracking().ToListAsync();
    }

    private async Task<
        IQueryable<SubOrderControlListDto>
    > BuildCreditAndReplacementOrdersReportQueryAsync(
        FilterPagedAndSortedOrderControlListResultRequestDto filter
    )
    {
        var orderQueryable = await _orderRepository.GetQueryableAsync();
        var subOrderQueryable = await _subOrderRepository.GetQueryableAsync();
        var valueQueryable = await _valueRepository.GetQueryableAsync();

        if (filter.FilterDateCategory == FilterDateCategory.DeliveryDate)
        {
            if (filter.FromDate.HasValue)
            {
                subOrderQueryable = subOrderQueryable.Where(s =>
                    s.DeliveredDate != null
                    && s.DeliveredDate.Value.Date >= filter.FromDate.Value.Date
                );
            }
            if (filter.ToDate.HasValue)
            {
                subOrderQueryable = subOrderQueryable.Where(s =>
                    s.DeliveredDate != null
                    && s.DeliveredDate.Value.Date <= filter.ToDate.Value.Date
                );
            }
        }
        else if (filter.FilterDateCategory == FilterDateCategory.OrderDate)
        {
            if (filter.FromDate.HasValue)
            {
                subOrderQueryable = subOrderQueryable.Where(s =>
                    s.CreationTime.Date >= filter.FromDate.Value.Date
                );
            }
            if (filter.ToDate.HasValue)
            {
                subOrderQueryable = subOrderQueryable.Where(s =>
                    s.CreationTime.Date <= filter.ToDate.Value.Date
                );
            }
        }

        if (filter.Stores.Count > 0)
        {
            orderQueryable = orderQueryable.Where(o =>
                o.CurrentStoreId != null && filter.Stores.Contains(o.CurrentStoreId.Value)
            );
        }

        if (filter.ProductIds.Count > 0)
        {
            subOrderQueryable = subOrderQueryable.Where(s =>
                s.Product != null && filter.ProductIds.Contains(s.Product.Id)
            );
        }

        if (filter.ProductDepartments.Count > 0)
        {
            subOrderQueryable = subOrderQueryable.Where(s =>
                s.Product != null
                && s.Product.DepartmentValueId != null
                && filter.ProductDepartments.Contains(s.Product.DepartmentValueId.Value)
            );
        }

        if (filter.CancellationReasonIds.Count > 0)
        {
            orderQueryable = orderQueryable.Where(o =>
                o.CancelSaleReasonValueId.HasValue
                && filter.CancellationReasonIds.Contains(o.CancelSaleReasonValueId.Value)
            );
        }

        if (filter.ReplacementReasonIds.Count > 0)
        {
            orderQueryable = orderQueryable.Where(o =>
                o.ReplacementReasonValueId.HasValue
                && filter.ReplacementReasonIds.Contains(o.ReplacementReasonValueId.Value)
            );
        }

        var query =
            from subOrder in subOrderQueryable.Include(x => x.Product)
            join order in orderQueryable on subOrder.OrderId equals order.Id
            join cancelReason in valueQueryable
                on order.CancelSaleReasonValueId equals cancelReason.Id
                into cancelReasonGroup
            from cancelReason in cancelReasonGroup.DefaultIfEmpty()
            join parentOrder in orderQueryable
                on order.ParentOrderId equals parentOrder.Id
                into parentOrderGroup
            from parentOrder in parentOrderGroup.DefaultIfEmpty()
            join replaceReason in valueQueryable
                on parentOrder.ReplacementReasonValueId equals replaceReason.Id
                into replaceReasonGroup
            from replaceReason in replaceReasonGroup.DefaultIfEmpty()
            orderby order.OrderNumber
            select new SubOrderControlListDto
            {
                OrderId = order.Id,
                SubOrderId = subOrder.Id,
                OrderNumber = order.OrderNumber,
                OrderType = order.OrderType,
                SalesRepresentative = order.EmployeeId,
                DeliveryDate = subOrder.DeliveryFrom,
                OrderStatus = order.OrderStatus,
                UnitPrice = subOrder.UnitPrice,
                Quantity = subOrder.Qty,
                TotalQuantity = subOrder.Qty,
                TotalUnitPrice = subOrder.UnitPrice,
                AvgUnitPrice = subOrder.UnitPrice,
                TotalUnits = subOrder.Qty,
                RelayFee = subOrder.RelayFee,
                TaxAmount = order.TaxAmount,
                DiscountAmount = subOrder.DiscountAmount,
                TotalAmount = order.OrderTotal,
                DeliveryFee = subOrder.DeliveryFee,
                TipAmount = order.TipAmount,
                DeliveredDate = subOrder.DeliveredDate,
                CancelReasonCode =
                    order.OrderType == OrderType.IVCR
                        ? order.CancelSaleReasonValueId
                        : parentOrder.ReplacementReasonValueId,
                ProductDescription = subOrder.OrderDetails,
                ProductCode = subOrder.Product != null ? subOrder.Product.ProductCode : "",
                CancelReasonDescription =
                    order.OrderType == OrderType.IVCR ? cancelReason.Name : replaceReason.Name,
                OrderDate = order.CreationTime,
            };

        query =
            filter.OrderTypes.Count > 0
                ? query.Where(o => filter.OrderTypes.Contains(o.OrderType))
                : query.Where(o => o.OrderType == OrderType.IVCR || o.OrderType == OrderType.RP);

        return query;
    }

    [Authorize(ClientPortalPermissions.Reports.CancellationCreditAndReplacementsReport)]
    public async Task<List<SubOrderControlListDto>> GenerateCancelledOrdersReportAsync(
        FilterPagedAndSortedOrderControlListResultRequestDto filterParams
    )
    {
        var query = await BuildCancelledOrdersReportQueryAsync(filterParams);
        var orderItems = await query.AsNoTracking().ToListAsync();
        if (orderItems.Count == 0)
            return [];

        return orderItems
            .GroupBy(c => c.OrderNumber)
            .Select(c =>
            {
                var item = c.First();

                return new SubOrderControlListDto
                {
                    OrderId = item.OrderId,
                    OrderNumber = c.Key,
                    OrderType = item.OrderType,
                    OrderStatus = item.OrderStatus,
                    SalesRepresentative = item.SalesRepresentative,
                    SalesRepresentativeId = item.SalesRepresentativeId,
                    OrderDate = item.OrderDate,
                    TotalAmount = item.TotalAmount,
                    Quantity = c.Count(),
                    CancelDate = item.CancelDate,
                    CancelReasonCode = item.CancelReasonCode,
                    CancelReasonDescription = item.CancelReasonDescription,
                    AdditionalComment = item.AdditionalComment,
                    DeliveredDate = item.DeliveredDate,
                };
            })
            .ToList();
    }

    private async Task<IQueryable<SubOrderControlListDto>> BuildCancelledOrdersReportQueryAsync(
        FilterPagedAndSortedOrderControlListResultRequestDto filterParams
    )
    {
        var orderQueryable = await _orderRepository.GetQueryableAsync();
        var subOrderQueryable = await _subOrderRepository.GetQueryableAsync();
        var valueQueryable = await _valueRepository.GetQueryableAsync();

        orderQueryable = orderQueryable.Where(o => o.OrderStatus == OrderStatus.Cancelled);

        if (filterParams.FilterDateCategory == FilterDateCategory.DeliveryDate)
        {
            if (filterParams.FromDate.HasValue)
            {
                subOrderQueryable = subOrderQueryable.Where(s =>
                    s.DeliveredDate != null
                    && s.DeliveredDate.Value.Date >= filterParams.FromDate.Value.Date
                );
            }
            if (filterParams.ToDate.HasValue)
            {
                subOrderQueryable = subOrderQueryable.Where(s =>
                    s.DeliveredDate != null
                    && s.DeliveredDate.Value.Date <= filterParams.ToDate.Value.Date
                );
            }
        }
        else if (filterParams.FilterDateCategory == FilterDateCategory.OrderDate)
        {
            if (filterParams.FromDate.HasValue)
            {
                subOrderQueryable = subOrderQueryable.Where(s =>
                    s.CreationTime.Date >= filterParams.FromDate.Value.Date
                );
            }
            if (filterParams.ToDate.HasValue)
            {
                subOrderQueryable = subOrderQueryable.Where(s =>
                    s.CreationTime.Date <= filterParams.ToDate.Value.Date
                );
            }
        }

        if (filterParams.OrderTypes.Count > 0)
        {
            orderQueryable = orderQueryable.Where(o =>
                filterParams.OrderTypes.Contains(o.OrderType)
            );
        }

        if (filterParams.Stores.Count > 0)
        {
            orderQueryable = orderQueryable.Where(o =>
                o.CurrentStoreId != null && filterParams.Stores.Contains(o.CurrentStoreId.Value)
            );
        }

        if (filterParams.CancellationReasonIds.Count > 0)
        {
            orderQueryable = orderQueryable.Where(o =>
                o.CancelSaleReasonValueId.HasValue
                && filterParams.CancellationReasonIds.Contains(o.CancelSaleReasonValueId.Value)
            );
        }

        return from subOrder in subOrderQueryable
            join order in orderQueryable on subOrder.OrderId equals order.Id
            join cancelReason in valueQueryable
                on order.CancelSaleReasonValueId equals cancelReason.Id
                into cancelReasonGroup
            from cancelReason in cancelReasonGroup.DefaultIfEmpty()
            select new SubOrderControlListDto
            {
                OrderId = order.Id,
                SubOrderId = subOrder.Id,
                OrderNumber = order.OrderNumber,
                OrderType = order.OrderType,
                SalesRepresentative = order.EmployeeId,
                OrderStatus = order.OrderStatus,
                UnitPrice = subOrder.UnitPrice,
                Quantity = subOrder.Qty,
                TotalQuantity = subOrder.Qty,
                TotalUnitPrice = subOrder.UnitPrice,
                AvgUnitPrice = subOrder.UnitPrice,
                TotalUnits = subOrder.Qty,
                RelayFee = subOrder.RelayFee,
                TaxAmount = order.TaxAmount,
                DiscountAmount = subOrder.DiscountAmount,
                TotalAmount = order.OrderTotal,
                DeliveryFee = subOrder.DeliveryFee,
                TipAmount = order.TipAmount,
                DeliveredDate = subOrder.DeliveredDate,
                CancelReasonCode = order.CancelSaleReasonValueId,
                AdditionalComment = order.AdditionalComment,
                CancelReasonDescription = cancelReason.Name,
                OrderDate = order.CreationTime,
                CancelDate = order.CanceledDateTime,
            };
    }
}
