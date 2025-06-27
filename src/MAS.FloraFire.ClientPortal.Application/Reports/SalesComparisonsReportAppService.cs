using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Customers;
using MAS.FloraFire.ClientPortal.Employees;
using MAS.FloraFire.ClientPortal.Orders;
using MAS.FloraFire.ClientPortal.Permissions;
using MAS.FloraFire.ClientPortal.Products;
using MAS.FloraFire.ClientPortal.Stores;
using MAS.FloraFire.ClientPortal.Values;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace MAS.FloraFire.ClientPortal.Reports;

public class SalesComparisonsReportAppService
    : ApplicationService,
        ISalesComparisonsReportAppService
{
    private readonly IRepository<Order, Guid> _orderRepository;
    private readonly IRepository<SubOrder, Guid> _subOrderRepository;
    private readonly IRepository<Store, Guid> _storeRepository;
    private readonly IRepository<Value, Guid> _valueRepository;
    private readonly IRepository<Product, Guid> _productRepository;
    private readonly IRepository<Customer, Guid> _customerRepository;
    private readonly IRepository<Employee, Guid> _employeeRepository;

    public SalesComparisonsReportAppService(
        IRepository<Order, Guid> orderRepository,
        IRepository<SubOrder, Guid> subOrderRepository,
        IRepository<Store, Guid> storeRepository,
        IRepository<Value, Guid> valueRepository,
        IRepository<Product, Guid> productRepository,
        IRepository<Customer, Guid> customerRepository,
        IRepository<Employee, Guid> employeeRepository
    )
    {
        _orderRepository = orderRepository;
        _subOrderRepository = subOrderRepository;
        _storeRepository = storeRepository;
        _valueRepository = valueRepository;
        _productRepository = productRepository;
        _customerRepository = customerRepository;
        _employeeRepository = employeeRepository;
    }

    [Authorize(ClientPortalPermissions.Reports.ProductSalesAnalysisReport)]
    public async Task<List<SubOrderControlListDto>> GenerateProductSalesByDeliveryTypeReportAsync(
        FilterPagedAndSortedOrderControlListResultRequestDto input
    )
    {
        IQueryable<SubOrderControlListDto> query =
            await BuildProductSalesByDeliveryTypeReportQueryAsync(input);

        var orderItems = await query.AsNoTracking().ToListAsync();

        return orderItems
            .GroupBy(c => new
            {
                c.DeliveryCategory,
                c.OrderType,
                GroupingKey = input.ReportCategory == ReportCategory.Summary
                    ? c.DepartmentValueId.ToString()
                    : c.ProductCode,
            })
            .Select(c =>
            {
                var item = c.First();
                string? productCode =
                    input.ReportCategory == ReportCategory.Summary
                        ? string.Empty
                        : c.Key.GroupingKey;

                Guid? productDepartmentId =
                    input.ReportCategory == ReportCategory.Details
                        ? item.DepartmentValueId.HasValue
                            ? item.DepartmentValueId.Value
                            : null
                        : new Guid(c.Key.GroupingKey);

                decimal totalUnitPrice = Math.Round(c.Sum(d => d.Amount), 2);
                int totalUnits = c.Count();
                decimal avgUnitPrice =
                    totalUnits > 0 ? Math.Round(totalUnitPrice / totalUnits, 2) : 0;

                return new SubOrderControlListDto
                {
                    ProductCode = productCode ?? string.Empty,
                    ProductName = item.ProductName,
                    ProductDescription = item.ProductDescription,
                    ProductId = item.ProductId,
                    TotalUnitPrice = totalUnitPrice,
                    TotalUnits = totalUnits,
                    AvgUnitPrice = avgUnitPrice,
                    DeliveredDate = item.DeliveredDate,
                    OrderType = c.Key.OrderType,
                    DepartmentValueId = productDepartmentId,
                    DepartmentValueName = item.DepartmentValueName,
                    DeliveryCategory = c.Key.DeliveryCategory,
                };
            })
            .OrderBy(c =>
                input.ReportCategory == ReportCategory.Summary
                    ? c.DepartmentValueName
                    : c.ProductCode
            )
            .ToList();
    }

    private async Task<
        IQueryable<SubOrderControlListDto>
    > BuildProductSalesByDeliveryTypeReportQueryAsync(
        FilterPagedAndSortedOrderControlListResultRequestDto input
    )
    {
        var orderTypes = GetOrderTypesBySalesTypes(input.SalesTypes);
        var orderQueryable = await _orderRepository.GetQueryableAsync();
        var subOrderQueryable = await _subOrderRepository.GetQueryableAsync();
        var productQueryable = await _productRepository.GetQueryableAsync();
        var storesQueryable = await _storeRepository.GetQueryableAsync();
        var valueQueryable = await _valueRepository.GetQueryableAsync();

        return from order in orderQueryable
            join subOrder in subOrderQueryable on order.Id equals subOrder.OrderId
            join product in productQueryable on subOrder.ProductId equals product.Id
            join productDepartment in valueQueryable
                on product.DepartmentValueId equals productDepartment.Id
                into productDepartmentGroup
            from productDepartment in productDepartmentGroup.DefaultIfEmpty()
            join originalStore in storesQueryable
                on order.CurrentStoreId equals originalStore.Id
                into originalStoreGroup
            from originalStore in originalStoreGroup.DefaultIfEmpty()
            where
                (
                    !input.FromDate.HasValue
                    || (
                        subOrder.DeliveredDate.HasValue
                        && subOrder.DeliveredDate.Value.Date >= input.FromDate.Value.Date
                    )
                )
                && (
                    !input.ToDate.HasValue
                    || (
                        subOrder.DeliveredDate.HasValue
                        && subOrder.DeliveredDate.Value.Date <= input.ToDate.Value.Date
                    )
                )
                && (
                    input.Stores.Count <= 0
                    || (
                        order.CurrentStoreId.HasValue
                        && input.Stores.Contains(order.CurrentStoreId.Value)
                    )
                )
                && (
                    input.ProductDepartments.Count <= 0
                    || (
                        product.DepartmentValueId.HasValue
                        && input.ProductDepartments.Contains(product.DepartmentValueId.Value)
                    )
                )
                && (
                    input.ProductIds.Count <= 0
                    || (input.ProductIds.Contains(subOrder.ProductId.Value))
                )
                && (input.SalesTypes.Count <= 0 || orderTypes.Contains(order.OrderType))
            select new SubOrderControlListDto
            {
                OrderNumber = order.OrderNumber,
                ProductName = product.Name,
                ProductId = product.Id,
                ProductCode = product.ProductCode,
                ProductDescription = product.Description,
                Amount = subOrder.SubTotal,
                OrderDate = order.CreationTime,
                UnitPrice = subOrder.UnitPrice,
                Quantity = subOrder.Qty,
                DeliveredDate = subOrder.DeliveredDate,
                OrderType = order.OrderType,
                DepartmentValueId = product.DepartmentValueId,
                DepartmentValueName = productDepartment.Name,
                DeliveryCategory = subOrder.DeliveryCategory,
            };
    }

    public static List<OrderType> GetOrderTypesBySalesTypes(List<SalesType> salesTypes)
    {
        var salesTypeMapping = new Dictionary<SalesType, List<OrderType>>
        {
            {
                SalesType.LocalSales,
                new List<OrderType> { OrderType.SO, OrderType.SW }
            },
            {
                SalesType.OutgoingSales,
                Enum.GetValues<OrderType>()
                    .Except(new List<OrderType> { OrderType.SO, OrderType.SW })
                    .ToList()
            },
        };

        return salesTypes
            .SelectMany(salesType =>
                salesTypeMapping.GetValueOrDefault(salesType, new List<OrderType>())
            )
            .Distinct()
            .ToList();
    }

    [Authorize(ClientPortalPermissions.Reports.ProductSalesAnalysisReport)]
    public async Task<ProductSalesComparisonsByCustomerReportDto> GenerateProductSalesComparisonByCustomerReportAsync(
        FilterPagedAndSortedOrderControlListResultRequestDto filterParams
    )
    {
        IQueryable<SubOrderControlListDto> query =
            await BuildProductSalesComparisonByCustomerReportQueryAsync(filterParams);

        var orderItems = await query.AsNoTracking().ToListAsync();

        var newCustomerSales = orderItems
            .Where(c =>
                c.CustomerCreationDate.HasValue
                && c.CustomerCreationDate.Value.Date == c.OrderDate.Date
            )
            .ToList();

        var existingCustomerSales = orderItems
            .Where(c => !newCustomerSales.Select(d => d.OrderNumber).Contains(c.OrderNumber))
            .ToList();

        return new ProductSalesComparisonsByCustomerReportDto
        {
            Orders = GroupOrdersByCustomerAndDeliveryDate(orderItems, filterParams),
            NewCustomerSales = GroupOrdersByDeliveryDate(newCustomerSales),
            ExistingCustomerSales = GroupOrdersByDeliveryDate(existingCustomerSales),
        };
    }

    private static List<SubOrderControlListDto> GroupOrdersByCustomerAndDeliveryDate(
        List<SubOrderControlListDto> orderItems,
        FilterPagedAndSortedOrderControlListResultRequestDto filterParams
    )
    {
        return orderItems
            .GroupBy(c => new
            {
                c.DeliveredDate,
                c.CustomerId,
                ProductCode = filterParams.ReportCategory == ReportCategory.Details
                    ? c.ProductCode
                    : null,
            })
            .Select(c =>
            {
                var item = c.First();
                string? productCode =
                    filterParams.ReportCategory == ReportCategory.Details
                        ? c.Key.ProductCode
                        : string.Empty;

                int? customerId = item.CustomerId;

                decimal totalUnitPrice = Math.Round(c.Sum(d => d.Amount), 2);
                int totalUnits = c.Count();
                decimal avgUnitPrice = Math.Round(totalUnitPrice / totalUnits, 2);

                return new SubOrderControlListDto
                {
                    CustomerId = customerId,
                    CustomerName = item.CustomerName,
                    ProductCode = productCode ?? string.Empty,
                    ProductName = item.ProductName,
                    ProductDescription = item.ProductDescription,
                    TotalUnitPrice = totalUnitPrice,
                    TotalUnits = totalUnits,
                    AvgUnitPrice = avgUnitPrice,
                    DeliveredDate = c.Key.DeliveredDate,
                    CustomerCreationDate = item.CustomerCreationDate,
                };
            })
            .OrderByDescending(c => c.DeliveredDate)
            .ThenBy(c => c.CustomerId)
            .ToList();
    }

    private static List<SubOrderControlListDto> GroupOrdersByDeliveryDate(
        List<SubOrderControlListDto> orderItems
    )
    {
        return orderItems
            .GroupBy(c => new { c.DeliveredDate })
            .Select(c =>
            {
                var item = c.First();
                decimal totalUnitPrice = Math.Round(c.Sum(d => d.Amount), 2);
                int totalUnits = c.Count();
                decimal avgUnitPrice = Math.Round(totalUnitPrice / totalUnits, 2);

                return new SubOrderControlListDto
                {
                    TotalUnitPrice = totalUnitPrice,
                    TotalUnits = totalUnits,
                    AvgUnitPrice = avgUnitPrice,
                    DeliveredDate = c.Key.DeliveredDate,
                };
            })
            .ToList();
    }

    private async Task<
        IQueryable<SubOrderControlListDto>
    > BuildProductSalesComparisonByCustomerReportQueryAsync(
        FilterPagedAndSortedOrderControlListResultRequestDto filterParams
    )
    {
        var orderQueryable = await _orderRepository.GetQueryableAsync();
        var subOrderQueryable = await _subOrderRepository.GetQueryableAsync();
        var customerQueryable = await _customerRepository.GetQueryableAsync();
        var productQueryable = await _productRepository.GetQueryableAsync();
        var storesQueryable = await _storeRepository.GetQueryableAsync();

        orderQueryable = orderQueryable.ApplyStoreFilters(filterParams);
        subOrderQueryable = subOrderQueryable
            .ApplySubOrderDeliveredDateFilters(filterParams)
            .ApplyProductFilters(filterParams);
        productQueryable = productQueryable
            .ApplyProductTypeFilters(filterParams)
            .ApplyProductDepartmentFilters(filterParams);

        return from order in orderQueryable.AsNoTracking()
            join subOrder in subOrderQueryable on order.Id equals subOrder.OrderId
            join product in productQueryable on subOrder.ProductId equals product.Id
            join customer in customerQueryable
                on order.CustomerId equals customer.Id
                into customerGroup
            from customer in customerGroup.DefaultIfEmpty()
            join originalStore in storesQueryable
                on order.CurrentStoreId equals originalStore.Id
                into originalStoreGroup
            from originalStore in originalStoreGroup.DefaultIfEmpty()
            where
                (
                    filterParams.CustomerClassList.Count <= 0
                    || (filterParams.CustomerClassList.Contains(customer.AcctClassValueId))
                )
            select new SubOrderControlListDto
            {
                OrderNumber = order.OrderNumber,
                Amount = subOrder.SubTotal,
                OrderDate = order.CreationTime,
                UnitPrice = subOrder.UnitPrice,
                Quantity = subOrder.Qty,
                DeliveredDate = subOrder.DeliveredDate,
                CustomerId = customer.CustomerId,
                CustomerName = customer.Name,
                CustomerCreationDate = customer.CreationTime,
                ProductCode = product.ProductCode,
                ProductName = product.Name,
                ProductDescription = product.Description,
            };
    }

    [Authorize(ClientPortalPermissions.Reports.ProductSalesAnalysisReport)]
    public async Task<
        List<SubOrderControlListDto>
    > GenerateProductSalesComparisonsByOccasionReportAsync(
        FilterPagedAndSortedOrderControlListResultRequestDto filterParams
    )
    {
        var query = await BuildProductSalesComparisonsByOccasionReportQueryAsync(filterParams);
        var orderItems = await query.AsNoTracking().ToListAsync();

        return orderItems
            .GroupBy(c => new
            {
                c.DeliveredDate,
                c.OccasionCode,
                ProductCode = filterParams.ReportCategory == ReportCategory.Details
                    ? c.ProductCode
                    : null,
            })
            .Select(c =>
            {
                var item = c.First();
                string? productCode =
                    filterParams.ReportCategory == ReportCategory.Details
                        ? c.Key.ProductCode
                        : string.Empty;

                decimal totalUnitPrice = Math.Round(c.Sum(d => d.Amount), 2);
                int totalUnits = c.Count();
                decimal avgUnitPrice = Math.Round(totalUnitPrice / totalUnits, 2);

                return new SubOrderControlListDto
                {
                    DeliveredDate = c.Key.DeliveredDate,
                    OccasionCode = c.Key.OccasionCode,
                    TotalUnitPrice = totalUnitPrice,
                    TotalUnits = totalUnits,
                    AvgUnitPrice = avgUnitPrice,
                    ProductCode = productCode ?? string.Empty,
                    ProductName = item.ProductName,
                    ProductDescription = item.ProductDescription,
                };
            })
            .OrderByDescending(c => c.DeliveredDate)
            .ThenBy(c => c.SalesRepresentative)
            .ToList();
    }

    private async Task<
        IQueryable<SubOrderControlListDto>
    > BuildProductSalesComparisonsByOccasionReportQueryAsync(
        FilterPagedAndSortedOrderControlListResultRequestDto filterParams
    )
    {
        var orderQueryable = await _orderRepository.GetQueryableAsync();
        var subOrderQueryable = await _subOrderRepository.GetQueryableAsync();
        var productQueryable = await _productRepository.GetQueryableAsync();
        var storesQueryable = await _storeRepository.GetQueryableAsync();

        orderQueryable = orderQueryable.ApplyStoreFilters(filterParams);
        subOrderQueryable = subOrderQueryable
            .ApplySubOrderDeliveredDateFilters(filterParams)
            .ApplyProductFilters(filterParams);
        productQueryable = productQueryable
            .ApplyProductTypeFilters(filterParams)
            .ApplyProductDepartmentFilters(filterParams);

        return from order in orderQueryable.AsNoTracking()
            join subOrder in subOrderQueryable on order.Id equals subOrder.OrderId
            join product in productQueryable on subOrder.ProductId equals product.Id
            join originalStore in storesQueryable
                on order.CurrentStoreId equals originalStore.Id
                into originalStoreGroup
            from originalStore in originalStoreGroup.DefaultIfEmpty()
            select new SubOrderControlListDto
            {
                OrderNumber = order.OrderNumber,
                Amount = subOrder.SubTotal,
                OrderDate = order.CreationTime,
                UnitPrice = subOrder.UnitPrice,
                Quantity = subOrder.Qty,
                DeliveredDate = subOrder.DeliveredDate,
                ProductCode = product.ProductCode,
                ProductName = product.Name,
                ProductDescription = product.Description,
                OccasionCode = subOrder.OccasionCode,
            };
    }

    [Authorize(ClientPortalPermissions.Reports.ProductSalesAnalysisReport)]
    public async Task<
        List<SubOrderControlListDto>
    > GenerateProductSalesComparisonsBySalesPersonReportAsync(
        FilterPagedAndSortedOrderControlListResultRequestDto filterParams
    )
    {
        var query = await BuildProductSalesComparisonsBySalesPersonReportQueryAsync(filterParams);
        var orderItems = await query.AsNoTracking().ToListAsync();

        return orderItems
            .GroupBy(c => new
            {
                c.DeliveredDate,
                c.SalesRepresentativeId,
                ProductCode = filterParams.ReportCategory == ReportCategory.Details
                    ? c.ProductCode
                    : null,
            })
            .Select(c =>
            {
                var item = c.First();
                string? productCode =
                    filterParams.ReportCategory == ReportCategory.Details
                        ? c.Key.ProductCode
                        : string.Empty;

                decimal totalUnitPrice = Math.Round(c.Sum(d => d.Amount), 2);
                int totalUnits = c.Count();
                decimal avgUnitPrice = Math.Round(totalUnitPrice / totalUnits, 2);

                return new SubOrderControlListDto
                {
                    DeliveredDate = c.Key.DeliveredDate,
                    SalesRepresentativeId = c.Key.SalesRepresentativeId,
                    SalesRepresentative = item.SalesRepresentative,
                    TotalUnitPrice = totalUnitPrice,
                    TotalUnits = totalUnits,
                    AvgUnitPrice = avgUnitPrice,
                    ProductCode = productCode ?? string.Empty,
                    ProductName = item.ProductName,
                    ProductDescription = item.ProductDescription,
                };
            })
            .OrderByDescending(c => c.DeliveredDate)
            .ThenBy(c => c.SalesRepresentative)
            .ToList();
    }

    private async Task<
        IQueryable<SubOrderControlListDto>
    > BuildProductSalesComparisonsBySalesPersonReportQueryAsync(
        FilterPagedAndSortedOrderControlListResultRequestDto filterParams
    )
    {
        var orderQueryable = await _orderRepository.GetQueryableAsync();
        var subOrderQueryable = await _subOrderRepository.GetQueryableAsync();
        var employeeQueryable = await _employeeRepository.GetQueryableAsync();
        var productQueryable = await _productRepository.GetQueryableAsync();
        var storesQueryable = await _storeRepository.GetQueryableAsync();

        orderQueryable = orderQueryable.ApplyStoreFilters(filterParams);
        subOrderQueryable = subOrderQueryable
            .ApplySubOrderDeliveredDateFilters(filterParams)
            .ApplyProductFilters(filterParams);
        productQueryable = productQueryable
            .ApplyProductTypeFilters(filterParams)
            .ApplyProductDepartmentFilters(filterParams);
        employeeQueryable = employeeQueryable.ApplyEmployeeClassFilters(filterParams);

        return from order in orderQueryable.AsNoTracking()
            join subOrder in subOrderQueryable on order.Id equals subOrder.OrderId
            join product in productQueryable on subOrder.ProductId equals product.Id
            join employee in employeeQueryable on order.EmployeeId equals employee.EmployeeId
            join originalStore in storesQueryable
                on order.CurrentStoreId equals originalStore.Id
                into originalStoreGroup
            from originalStore in originalStoreGroup.DefaultIfEmpty()
            select new SubOrderControlListDto
            {
                OrderNumber = order.OrderNumber,
                Amount = subOrder.SubTotal,
                OrderDate = order.CreationTime,
                UnitPrice = subOrder.UnitPrice,
                Quantity = subOrder.Qty,
                DeliveredDate = subOrder.DeliveredDate,
                SalesRepresentative = employee.DisplayName,
                SalesRepresentativeId = order.EmployeeId,
                ProductCode = product.ProductCode,
                ProductName = product.Name,
                ProductDescription = product.Description,
            };
    }
}
