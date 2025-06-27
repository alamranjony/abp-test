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

public class SalesAnalysisReportAppService : ApplicationService
{
    private readonly IRepository<Order, Guid> _orderRepository;
    private readonly IRepository<SubOrder, Guid> _subOrderRepository;
    private readonly IRepository<Value, Guid> _valueRepository;
    private readonly IRepository<Product, Guid> _productRepository;
    private readonly IRepository<Customer, Guid> _customerRepository;
    private readonly IRepository<Employee, Guid> _employeeRepository;
    private readonly IRepository<Store, Guid> _storeRepository;

    public SalesAnalysisReportAppService(
        IRepository<Order, Guid> orderRepository,
        IRepository<SubOrder, Guid> subOrderRepository,
        IRepository<Value, Guid> valueRepository,
        IRepository<Product, Guid> productRepository,
        IRepository<Customer, Guid> customerRepository,
        IRepository<Employee, Guid> employeeRepository,
        IRepository<Store, Guid> storeRepository
    )
    {
        _orderRepository = orderRepository;
        _subOrderRepository = subOrderRepository;
        _valueRepository = valueRepository;
        _productRepository = productRepository;
        _customerRepository = customerRepository;
        _employeeRepository = employeeRepository;
        _storeRepository = storeRepository;
    }

    [Authorize(ClientPortalPermissions.Reports.ProductSalesAnalysisReport)]
    public async Task<List<SubOrderControlListDto>> GenerateSalesmanGrossMarginAnalysisReportAsync(
        FilterPagedAndSortedOrderControlListResultRequestDto filterParams
    )
    {
        IQueryable<SubOrderControlListDto> query =
            await BuildSalesmanGrossMarginAnalysisReportQueryAsync(filterParams);

        var orderItems = await query.AsNoTracking().ToListAsync();

        return orderItems
            .GroupBy(c => new { c.SalesRepresentativeId, c.ProductCode })
            .Select(c =>
            {
                var item = c.First();
                decimal totalSalesAmt = Math.Round(c.Sum(d => d.Amount), 2);
                int totalQuantity = c.Sum(d => d.Quantity);
                decimal cogs = Math.Round(totalQuantity * item.UnitCost, 2);
                decimal gm = totalSalesAmt - cogs;
                decimal ptc = Math.Round(gm / totalSalesAmt * 100, 1);

                return new SubOrderControlListDto
                {
                    OrderNumber = item.OrderNumber,
                    ProductId = item.ProductId,
                    ProductCode = c.Key.ProductCode ?? string.Empty,
                    ProductName = item.ProductName,
                    ProductDescription = item.ProductDescription,
                    ProductTypeValueId = item.ProductTypeValueId,
                    ProductTypeValueName = item.ProductTypeValueName,
                    SalesRepresentativeId = c.Key.SalesRepresentativeId,
                    SalesRepresentative = item.SalesRepresentative,
                    TotalUnitPrice = totalSalesAmt,
                    TotalQuantity = totalQuantity,
                    UnitPrice = item.UnitPrice,
                    UnitCost = item.UnitCost,
                    COGS = cogs,
                    GrossMargin = gm,
                    Ptc = ptc,
                };
            })
            .Where(c =>
                (
                    filterParams.MinGMPercentageRange == null
                    || c.GrossMargin >= filterParams.MinGMPercentageRange
                )
                && (
                    filterParams.MaxGMPercentageRange == null
                    || c.GrossMargin <= filterParams.MaxGMPercentageRange
                )
            )
            .OrderBy(c => c.SalesRepresentative)
            .ToList();
    }

    private async Task<
        IQueryable<SubOrderControlListDto>
    > BuildSalesmanGrossMarginAnalysisReportQueryAsync(
        FilterPagedAndSortedOrderControlListResultRequestDto filterParams
    )
    {
        var orderQueryable = await _orderRepository.GetQueryableAsync();
        var subOrderQueryable = await _subOrderRepository.GetQueryableAsync();
        var productQueryable = await _productRepository.GetQueryableAsync();
        var customerQueryable = await _customerRepository.GetQueryableAsync();
        var employeesQueryable = await _employeeRepository.GetQueryableAsync();
        var valueQueryable = await _valueRepository.GetQueryableAsync();
        orderQueryable = orderQueryable
            .ApplyCreatedDateFilters(filterParams)
            .ApplyCustomerFilters(filterParams)
            .ApplySalesPersonFilters(filterParams);

        productQueryable = productQueryable
            .ApplyProductTypeFilters(filterParams)
            .ApplyProductDepartmentFilters(filterParams);

        return from order in orderQueryable
            join subOrder in subOrderQueryable on order.Id equals subOrder.OrderId
            join employee in employeesQueryable on order.EmployeeId equals employee.EmployeeId
            join product in productQueryable on subOrder.ProductId equals product.Id
            join productType in valueQueryable
                on product.ProductTypeValueId equals productType.Id
                into productTypeGroup
            from productType in productTypeGroup.DefaultIfEmpty()
            join customer in customerQueryable
                on order.CustomerId equals customer.Id
                into customerGroup
            from customer in customerGroup.DefaultIfEmpty()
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
                UnitCost = product.UnitCost,
                Quantity = subOrder.Qty,
                DeliveredDate = subOrder.DeliveredDate,
                OrderType = order.OrderType,
                ProductTypeValueId = productType.Id,
                ProductTypeValueName = productType.Name,
                SalesRepresentativeId = order.EmployeeId,
                SalesRepresentative = $"{employee.FirstName} {employee.LastName}",
            };
    }

    [Authorize(ClientPortalPermissions.Reports.ProductSalesAnalysisReport)]
    public async Task<List<SubOrderControlListDto>> GenerateSalesAnalysisBySalesRepsReportAsync(
        FilterPagedAndSortedOrderControlListResultRequestDto filterParams
    )
    {
        IQueryable<SubOrderControlListDto> query = await BuildSalesAnalysisBySalesRepsQueryAsync(
            filterParams
        );

        var orderItems = await query.AsNoTracking().ToListAsync();
        if (orderItems.Count == 0)
            return [];

        List<SubOrderControlListDto> orderWithAddOns = GetOrderItemAddOns(orderItems);
        var groupedOrders = GroupSalesOrderItems(
            orderItems
                .Where(c =>
                    c.ProductCategoryType is null
                    || c.ProductCategoryType == ProductCategoryType.Flower
                )
                .ToList()
        );

        List<SubOrderControlListDto> orders = [];
        foreach (var order in groupedOrders)
        {
            var addOns = orderWithAddOns
                .Where(o =>
                    o.OrderType == order.OrderType
                    && o.SalesRepresentativeId == order.SalesRepresentativeId
                    && o.ProductCode == order.ProductCode
                )
                .SelectMany(o => o.AddOns)
                .ToList();

            orders.Add(order);
            if (addOns.Count > 0)
            {
                var groupedAddOns = GroupSalesOrderItems(addOns, order.ProductCode);
                orders.AddRange(groupedAddOns);
            }
        }

        return orders;
    }

    private static List<SubOrderControlListDto> GroupSalesOrderItems(
        List<SubOrderControlListDto> orderItems,
        string? linkedProductCode = null
    )
    {
        return orderItems
            .GroupBy(c => new
            {
                c.OrderType,
                c.SalesRepresentativeId,
                c.ProductCode,
            })
            .Select(c =>
            {
                var item = c.First();
                string productCode = c.Key.ProductCode;

                decimal totalUnitPrice = Math.Round(c.Sum(d => d.Amount), 2);
                int totalUnits = c.Count();
                decimal avgUnitPrice =
                    totalUnits > 0 ? Math.Round(totalUnitPrice / totalUnits, 2) : 0;

                return new SubOrderControlListDto
                {
                    ProductCode = linkedProductCode.IsNullOrEmpty()
                        ? productCode
                        : $"{linkedProductCode}=>{productCode}",
                    ProductName = item.ProductName,
                    ProductDescription = item.ProductDescription,
                    ProductId = item.ProductId,
                    SalesRepresentative = item.SalesRepresentative,
                    SalesRepresentativeId = c.Key.SalesRepresentativeId,
                    TotalUnitPrice = totalUnitPrice,
                    TotalUnits = totalUnits,
                    AvgUnitPrice = avgUnitPrice,
                    DeliveredDate = item.DeliveredDate,
                    OrderType = c.Key.OrderType,
                    ProductCategoryType = item.ProductCategoryType,
                };
            })
            .OrderBy(c => c.ProductCode)
            .ToList();
    }

    private static List<SubOrderControlListDto> GetOrderItemAddOns(
        List<SubOrderControlListDto> orderItems
    )
    {
        List<SubOrderControlListDto> productWithAddOns = [];
        SubOrderControlListDto? currentFlower = null;
        var groupedOrders = orderItems.GroupBy(c => c.OrderNumber).ToList();

        groupedOrders.ForEach(orders =>
        {
            orders
                .ToList()
                .ForEach(orderItem =>
                {
                    if (orderItem.ProductCategoryType == ProductCategoryType.Flower)
                    {
                        currentFlower = orderItem;
                        productWithAddOns.Add(orderItem);
                    }
                    else if (
                        currentFlower != null
                        && orderItem.ProductCategoryType == ProductCategoryType.AddOn
                    )
                    {
                        var order = productWithAddOns.FirstOrDefault(x =>
                            x.OrderNumber == orderItem.OrderNumber
                            && x.ProductCode == currentFlower.ProductCode
                        );
                        if (order != null)
                        {
                            order.AddOns.Add(orderItem);
                        }
                    }
                });
        });

        return productWithAddOns;
    }

    private async Task<IQueryable<SubOrderControlListDto>> BuildSalesAnalysisBySalesRepsQueryAsync(
        FilterPagedAndSortedOrderControlListResultRequestDto filterParams
    )
    {
        var orderTypes = new List<OrderType>() { OrderType.SW, OrderType.SO };
        var orderQueryable = await _orderRepository.GetQueryableAsync();
        var subOrderQueryable = await _subOrderRepository.GetQueryableAsync();
        var productQueryable = await _productRepository.GetQueryableAsync();
        var employeesQueryable = await _employeeRepository.GetQueryableAsync();

        orderQueryable = orderQueryable
            .ApplySalesPersonFilters(filterParams)
            .Where(c => orderTypes.Contains(c.OrderType));
        subOrderQueryable = subOrderQueryable
            .ApplySubOrderDeliveredDateFilters(filterParams)
            .ApplyProductFilters(filterParams);

        return from order in orderQueryable
            join subOrder in subOrderQueryable on order.Id equals subOrder.OrderId
            join product in productQueryable on subOrder.ProductId equals product.Id
            join employee in employeesQueryable on order.EmployeeId equals employee.EmployeeId
            orderby order.OrderNumber
            select new SubOrderControlListDto
            {
                OrderNumber = order.OrderNumber,
                OrderDate = order.CreationTime,
                DeliveredDate = subOrder.DeliveredDate,
                OrderType = order.OrderType,
                ProductName = product.Name,
                ProductId = product.Id,
                ProductCode = product.ProductCode,
                ProductDescription = product.Description,
                SalesRepresentativeId = order.EmployeeId,
                SalesRepresentative = $"{employee.FirstName} {employee.LastName}",
                Amount = subOrder.SubTotal,
                UnitPrice = subOrder.UnitPrice,
                Quantity = subOrder.Qty,
                ProductCategoryType = product.ProductCategoryType,
            };
    }
}
