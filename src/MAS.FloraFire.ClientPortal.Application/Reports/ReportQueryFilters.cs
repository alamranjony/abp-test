using System.Linq;
using MAS.FloraFire.ClientPortal.Employees;
using MAS.FloraFire.ClientPortal.Orders;
using MAS.FloraFire.ClientPortal.Products;

namespace MAS.FloraFire.ClientPortal.Reports;

public static class ReportQueryFilters
{
    public static IQueryable<Order> ApplyCreatedDateFilters(
        this IQueryable<Order> query,
        FilterPagedAndSortedOrderControlListResultRequestDto filterParams
    )
    {
        if (filterParams.FromDate.HasValue)
        {
            query = query.Where(o => o.CreationTime.Date >= filterParams.FromDate.Value.Date);
        }

        if (filterParams.ToDate.HasValue)
        {
            query = query.Where(o => o.CreationTime.Date <= filterParams.ToDate.Value.Date);
        }

        return query;
    }

    public static IQueryable<Order> ApplyCustomerFilters(
        this IQueryable<Order> query,
        FilterPagedAndSortedOrderControlListResultRequestDto filterParams
    )
    {
        if (filterParams.Customers?.Count > 0)
        {
            query = query.Where(o =>
                o.CustomerId.HasValue && filterParams.Customers.Contains(o.CustomerId.Value)
            );
        }

        return query;
    }

    public static IQueryable<Order> ApplySalesPersonFilters(
        this IQueryable<Order> query,
        FilterPagedAndSortedOrderControlListResultRequestDto filterParams
    )
    {
        if (filterParams.SalesPersonIds?.Count > 0)
        {
            query = query.Where(o => filterParams.SalesPersonIds.Contains(o.EmployeeId));
        }

        return query;
    }

    public static IQueryable<Product> ApplyProductTypeFilters(
        this IQueryable<Product> query,
        FilterPagedAndSortedOrderControlListResultRequestDto filterParams
    )
    {
        if (filterParams.ProductTypes?.Count > 0)
        {
            query = query.Where(p => filterParams.ProductTypes.Contains(p.ProductTypeValueId));
        }

        return query;
    }

    public static IQueryable<Product> ApplyProductDepartmentFilters(
        this IQueryable<Product> query,
        FilterPagedAndSortedOrderControlListResultRequestDto filterParams
    )
    {
        if (filterParams.ProductDepartments?.Count > 0)
        {
            query = query.Where(p =>
                p.DepartmentValueId.HasValue
                && filterParams.ProductDepartments.Contains(p.DepartmentValueId.Value)
            );
        }

        return query;
    }

    public static IQueryable<SubOrder> ApplySubOrderDeliveredDateFilters(
        this IQueryable<SubOrder> subOrderQuery,
        FilterPagedAndSortedOrderControlListResultRequestDto filterParams
    )
    {
        if (filterParams.FromDate.HasValue)
        {
            subOrderQuery = subOrderQuery.Where(o =>
                o.DeliveredDate.HasValue
                && o.DeliveredDate.Value.Date >= filterParams.FromDate.Value.Date
            );
        }

        if (filterParams.ToDate.HasValue)
        {
            subOrderQuery = subOrderQuery.Where(o =>
                o.DeliveredDate.HasValue
                && o.DeliveredDate.Value.Date <= filterParams.ToDate.Value.Date
            );
        }

        return subOrderQuery;
    }

    public static IQueryable<Order> ApplyStoreFilters(
        this IQueryable<Order> orderQueryable,
        FilterPagedAndSortedOrderControlListResultRequestDto filterParams
    )
    {
        if (filterParams.Stores.Count > 0)
        {
            orderQueryable = orderQueryable.Where(p =>
                filterParams.Stores.Contains(p.CurrentStoreId.Value)
            );
        }

        return orderQueryable;
    }

    public static IQueryable<SubOrder> ApplyProductFilters(
        this IQueryable<SubOrder> subOrderQueryable,
        FilterPagedAndSortedOrderControlListResultRequestDto filterParams
    )
    {
        if (filterParams.ProductIds.Count > 0)
        {
            subOrderQueryable = subOrderQueryable.Where(p =>
                filterParams.ProductIds.Contains(p.ProductId.Value)
            );
        }

        return subOrderQueryable;
    }

    public static IQueryable<Employee> ApplyEmployeeClassFilters(
        this IQueryable<Employee> employeeQueryable,
        FilterPagedAndSortedOrderControlListResultRequestDto filterParams
    )
    {
        if (filterParams.EmployeeClassList.Count > 0)
        {
            employeeQueryable = employeeQueryable.Where(p =>
                filterParams.EmployeeClassList.Contains(p.DepartmentValueId)
            );
        }

        return employeeQueryable;
    }

    public static IQueryable<Order> ApplyOrderStatusFilter(
        this IQueryable<Order> orderQueryable,
        FilterPagedAndSortedOrderControlListResultRequestDto filterParams
    )
    {
        if (filterParams.OrderStatus.HasValue)
        {
            orderQueryable = orderQueryable.Where(o => o.OrderStatus == filterParams.OrderStatus);
        }

        return orderQueryable;
    }

    public static IQueryable<Order> ApplyOrderTypeFilter(
        this IQueryable<Order> orderQueryable,
        FilterPagedAndSortedOrderControlListResultRequestDto filterParams
    )
    {
        if (filterParams.OrderTypes.Count > 0)
        {
            orderQueryable = orderQueryable.Where(o =>
                filterParams.OrderTypes.Contains(o.OrderType)
            );
        }

        return orderQueryable;
    }

    public static IQueryable<Order> ApplyPaymentStatusFilter(
        this IQueryable<Order> orderQueryable,
        FilterPagedAndSortedOrderControlListResultRequestDto filterParams
    )
    {
        if (filterParams.PaymentStatus.HasValue)
        {
            orderQueryable = orderQueryable.Where(o =>
                o.PaymentStatus == filterParams.PaymentStatus
            );
        }

        return orderQueryable;
    }

    public static IQueryable<SubOrder> ApplyOccasionFilters(
        this IQueryable<SubOrder> subOrderQuery,
        FilterPagedAndSortedOrderControlListResultRequestDto filterParams
    )
    {
        if (filterParams.OccasionCode.HasValue)
        {
            subOrderQuery = subOrderQuery.Where(o => o.OccasionCode == filterParams.OccasionCode);
        }

        return subOrderQuery;
    }

    public static IQueryable<SubOrder> ApplyDeliveryCategoryFilters(
        this IQueryable<SubOrder> subOrderQuery,
        FilterPagedAndSortedOrderControlListResultRequestDto filterParams
    )
    {
        if (filterParams.DeliveryCategory.HasValue)
        {
            subOrderQuery = subOrderQuery.Where(o =>
                o.DeliveryCategory == filterParams.DeliveryCategory
            );
        }

        return subOrderQuery;
    }
}
