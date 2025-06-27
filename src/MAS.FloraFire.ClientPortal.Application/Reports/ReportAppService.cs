using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Customers;
using MAS.FloraFire.ClientPortal.Discounts;
using MAS.FloraFire.ClientPortal.Employees;
using MAS.FloraFire.ClientPortal.IRepositories;
using MAS.FloraFire.ClientPortal.Orders;
using MAS.FloraFire.ClientPortal.PaymentHistories;
using MAS.FloraFire.ClientPortal.Permissions;
using MAS.FloraFire.ClientPortal.PhoneDirectories;
using MAS.FloraFire.ClientPortal.Products;
using MAS.FloraFire.ClientPortal.Recipients;
using MAS.FloraFire.ClientPortal.Stores;
using MAS.FloraFire.ClientPortal.Values;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace MAS.FloraFire.ClientPortal.Reports;

public class ReportAppService(
    IReportRepository reportRepository,
    IRepository<Employee> employeeRepository,
    IRepository<Order> orderRepository,
    IRepository<SubOrder> subOrderRepository,
    IRepository<Store> storeRepository,
    IRepository<DeliveryDetail> deliveryDetailRepository,
    IRepository<Recipient> recipientRepository,
    IRepository<PaymentHistory> paymentRepository,
    IRepository<Value> valueRepository,
    IRepository<Customer> customerRepository,
    IRepository<Product> productRepository,
    IRepository<Discount> discountRepository,
    IRepository<PhoneDirectory> phoneDirectoryRepository,
    IRepository<PaymentHistory> paymentHistoryRepository
) : ApplicationService
{
    [Authorize(ClientPortalPermissions.Reports.TimeClockReportingAndSummaryReport)]
    public async Task<List<EmployeeWorkHourDto>> GenerateTimeCardSummaryPdfReportAsync(
        InputFilterDto inputFilterDto
    )
    {
        var rawResult = await reportRepository.GetEmployeeWorkHoursAsync(
            inputFilterDto.FromDate,
            inputFilterDto.ToDate,
            inputFilterDto.Stores,
            inputFilterDto.Employees,
            inputFilterDto.Departments
        );

        var employeeWorkHours = rawResult.Select(ToEmployeeWorkHourDto).ToList();
        return employeeWorkHours;
    }

    [Authorize(ClientPortalPermissions.Reports.EmployeeProductivityReport)]
    public async Task<List<EmployeeWorkHourDto>> GenerateSalesRepProductivitySummaryPdfReportAsync(
        InputFilterDto inputFilterDto
    )
    {
        var result = await GetEmployeeWorkHourDetails(inputFilterDto);

        var employeeWorkHourDtos = result
            .Select(x => new EmployeeWorkHourDto
            {
                EmployeeName = x.EmployeeName,
                HoursWorked = x.HoursWorked,
                NetHoursDesign = 0,
                OrdersFilled = x.OrdersFilled,
                ValueProduced = x.ValueProduced,
                ProductionPerHour = x.ValueProduced / x.HoursWorked,
                OrdersPerHour = x.OrdersFilled / x.HoursWorked,
                ExtrasMade = 0,
                ExtrasValue = 0,
                PulledItems = 0,
                PulledValue = 0,
            })
            .ToList();

        return employeeWorkHourDtos;
    }

    [Authorize(ClientPortalPermissions.Reports.EmployeeProductivityReport)]
    public async Task<List<EmployeeWorkHourDto>> GenerateSalesRepProductivityDetailPdfReportAsync(
        InputFilterDto inputFilterDto
    )
    {
        var result = await GetEmployeeWorkHourDetails(inputFilterDto);
        var employeeOrderDetails = await GetEmployeeOrderDetails(inputFilterDto);

        var employeeWorkHourDtos = result
            .Select(x => new EmployeeWorkHourDto
            {
                EmployeeId = x.EmployeeId,
                EmployeeName = x.EmployeeName,
                HoursWorked = x.HoursWorked,
                OrdersFilled = x.OrdersFilled,
                ValueProduced = x.ValueProduced,
                ProductionPerHour = x.ValueProduced / x.OrdersFilled,
                OrdersPerHour = x.ValueProduced / x.HoursWorked,
                PerHourSalesNumber = x.OrdersFilled / x.HoursWorked,
                AveragePerMin = x.ValueProduced / x.MinutesWorked,
                TotalPhoneOrder = x.TotalPhoneOrder,
                TotalWalkingOrder = x.TotalWalkingOrder,
                EmployeeOrderDetails = employeeOrderDetails
                    .Where(o => o.EmployeeId == x.EmployeeId)
                    .ToList(),
            })
            .ToList();

        return employeeWorkHourDtos;
    }

    [Authorize(ClientPortalPermissions.Reports.ProductSalesAnalysisReport)]
    public async Task<List<EmployeeWorkHourDto>> GenerateSalesVarianceBySalesRepPdfReportAsync(
        InputFilterDto input
    )
    {
        var employees = await employeeRepository.GetQueryableAsync();
        var orders = await orderRepository.GetQueryableAsync();
        var subOrders = await subOrderRepository.GetQueryableAsync();
        var stores = await storeRepository.GetQueryableAsync();
        var values = await valueRepository.GetQueryableAsync();

        var amountFilter = input.TotalSubOrderAmount;

        var query =
            from e in employees
            join o in orders on e.EmployeeId equals o.EmployeeId
            join so in subOrders on o.Id equals so.OrderId
            join store in stores on e.LocationId equals store.Id
            join value in values on e.DepartmentValueId equals value.Id
            where
                o.OrderStatus == OrderStatus.Complete
                && o.DeliveryStatus == OrderDeliveryStatus.Delivered
                && (!input.Stores.Any() || input.Stores.Contains(store.Id))
                && (!input.Employees.Any() || !input.Employees.Contains(e.EmployeeId))
                && (
                    !amountFilter.HasValue
                    || so.SubTotal == amountFilter.Value
                    || o.OrderTotal == amountFilter.Value
                )

            select new EmployeeWorkHourDto
            {
                EmployeeId = e.EmployeeId,
                EmployeeName = e.FirstName + " " + e.LastName,
                DeliveredDate = so.DeliveredDate,
                SubOrderId = so.Id,
                ValueProduced = o.OrderTotal,
            };

        return await query.AsNoTracking().ToListAsync();
    }

    [Authorize(ClientPortalPermissions.Reports.ProductSalesAnalysisReport)]
    public async Task<List<SubOrderControlListDto>> GenerateDiscountGrantedAnalysisPdfReportAsync(
        InputFilterDto input
    )
    {
        var subOrders = await subOrderRepository.GetQueryableAsync();
        var stores = await storeRepository.GetQueryableAsync();
        var products = await productRepository.GetQueryableAsync();
        var orders = await orderRepository.GetQueryableAsync();
        var discounts = await discountRepository.GetQueryableAsync();

        var query =
            from order in orders
            join subOrder in subOrders on order.Id equals subOrder.OrderId
            join product in products on subOrder.ProductId equals product.Id
            join store in stores on order.CurrentStoreId equals store.Id
            join discount in discounts on subOrder.DiscountId equals discount.Id
            where
                order.OrderStatus == OrderStatus.Complete
                && order.DeliveryStatus == OrderDeliveryStatus.Delivered
                && (!input.Stores.Any() || input.Stores.Contains(store.Id))
                && (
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
                        && subOrder.DeliveredDate.Value
                            <= input.ToDate.Value.AddDays(1).AddTicks(-1)
                    )
                )

            select new SubOrderControlListDto
            {
                DiscountCode = discount.DiscountCode,
                DiscountDescription = discount.Description,
                DiscountAmount = subOrder.DiscountAmount,
                Quantity = subOrder.Qty,
                DeliveredDate = subOrder.DeliveredDate,
                DiscountId = discount.Id,
            };

        var subOrderList = await query.AsNoTracking().ToListAsync();

        return subOrderList;
    }

    [Authorize(ClientPortalPermissions.Reports.TimeClockReportingAndSummaryReport)]
    public async Task<List<EmployeeWorkHourDto>> GeneratePayPeriodSummaryPdfReportAsync(
        InputFilterDto input
    )
    {
        var rawResult = await reportRepository.GetEmployeePayPeriodSummaryAsync(
            input.FromDate,
            input.ToDate,
            input.Stores,
            input.Departments,
            input.DailyOverTime!.Value,
            input.WeeklyOverTime!.Value
        );

        var employeeWorkHoursDetails = rawResult.Select(ToEmployeeWorkHourDto).ToList();
        return employeeWorkHoursDetails;
    }

    [Authorize(ClientPortalPermissions.Reports.EmployeeProductivityReport)]
    public async Task<List<DriverTripSummaryDto>> GenerateDriverSummaryPdfReportAsync(
        InputFilterDto input
    )
    {
        var rawResult = await reportRepository.GetDriverTripSummaryAsync(
            input.FromDate!.Value,
            input.ToDate!.Value
        );

        var driverTripDetails = rawResult.Select(ToDriverTripSummaryDto).ToList();

        foreach (var item in driverTripDetails)
        {
            item.NonDriveTime = item.HoursWorked - item.DriveTime;
            item.TimeOnRoad = (item.DriveTime / item.HoursWorked) * 100;
            item.NonDriveTimePercentage =
                ((item.HoursWorked - item.DriveTime) / item.HoursWorked) * 100;
        }

        return driverTripDetails;
    }

    [Authorize(ClientPortalPermissions.Reports.BusinessAnalysisReport)]
    public async Task<List<SubOrderControlListDto>> GenerateBusinessAnalysisPdfReportAsync(
        InputFilterDto input
    )
    {
        var excludedStatuses = new[]
        {
            OrderStatus.Hold,
            OrderStatus.Abandoned,
            OrderStatus.Cancelled,
            OrderStatus.Reject,
        };

        var query =
            from order in await orderRepository.GetQueryableAsync()
            join subOrder in await subOrderRepository.GetQueryableAsync()
                on order.Id equals subOrder.OrderId
            join store in await storeRepository.GetQueryableAsync()
                on order.CurrentStoreId equals store.Id
            join product in await productRepository.GetQueryableAsync()
                on subOrder.ProductId equals product.Id
            join payment in await paymentHistoryRepository.GetQueryableAsync()
                on order.Id equals payment.OrderId
            join deliveryDetail in await deliveryDetailRepository.GetQueryableAsync()
                on subOrder.DeliveryDetailId equals deliveryDetail.Id
                into deliveryDetailsGroup
            from deliveryDetail in deliveryDetailsGroup.DefaultIfEmpty()
            where
                !excludedStatuses.Contains(order.OrderStatus)
                && order.PaymentStatus == PaymentStatus.Paid
                && (
                    !input.FromDate.HasValue || order.CreationTime.Date >= input.FromDate.Value.Date
                )
                && (
                    !input.ToDate.HasValue
                    || order.CreationTime <= input.ToDate.Value.Date.AddHours(23).AddMinutes(59)
                )
                && (!input.Stores.Any() || input.Stores.Contains(store.Id))
            select new SubOrderControlListDto
            {
                OrderId = order.Id,
                SubOrderId = subOrder.Id,
                OrderTotal = order.OrderTotal,
                SubTotal = subOrder.SubTotal,
                Quantity = subOrder.Qty,
                OrderType = order.OrderType,
                OrderStatus = order.OrderStatus,
                SubOrderDeliveryStatus = subOrder.DeliveryStatus,
                PaymentStatus = order.PaymentStatus,
                PaymentMethod = payment.PaymentMethod,
                OrderDate = order.CreationTime,
                ProductCategoryType = product.ProductCategoryType,
                DeliveryCategory = subOrder.DeliveryCategory,
                DeliveryType = deliveryDetail != null ? deliveryDetail.DeliveryType : null,
                OccasionCode = subOrder.OccasionCode,
            };

        var queryResultList = await query.AsNoTracking().ToListAsync();
        return queryResultList;
    }

    private static EmployeeWorkHourDto ToEmployeeWorkHourDto(Dictionary<string, object> row)
    {
        return new EmployeeWorkHourDto
        {
            EmployeeId = GetString(row, nameof(EmployeeWorkHourDto.EmployeeId)),
            EmployeeName = GetString(row, nameof(EmployeeWorkHourDto.EmployeeName)),
            Location = GetString(row, nameof(EmployeeWorkHourDto.Location)),
            Department = GetString(row, nameof(EmployeeWorkHourDto.Department)),
            HoursWorked = GetDecimal(row, nameof(EmployeeWorkHourDto.HoursWorked)),
            MinutesWorked = GetDecimal(row, nameof(EmployeeWorkHourDto.MinutesWorked)),
            NetHoursDesign = 0.00M,
            OrdersFilled = GetInt(row, nameof(EmployeeWorkHourDto.OrdersFilled)),
            ValueProduced = GetInt(row, nameof(EmployeeWorkHourDto.ValueProduced)),
            ProductionPerHour = GetDecimal(row, nameof(EmployeeWorkHourDto.ProductionPerHour)),
            OrdersPerHour = GetDecimal(row, nameof(EmployeeWorkHourDto.OrdersPerHour)),
            ExtrasMade = 0,
            ExtrasValue = 0,
            PulledItems = 0,
            PulledValue = 0,
            AccumulatedHoursWorked = GetDecimal(
                row,
                nameof(EmployeeWorkHourDto.AccumulatedHoursWorked)
            ),
            TotalPhoneOrder = GetInt(row, nameof(EmployeeWorkHourDto.TotalPhoneOrder)),
            TotalWalkingOrder = GetInt(row, nameof(EmployeeWorkHourDto.TotalWalkingOrder)),
            DaysWorked = GetInt(row, nameof(EmployeeWorkHourDto.DaysWorked)),
            Week1WorkedHour = GetDecimal(row, nameof(EmployeeWorkHourDto.Week1WorkedHour)),
            Week1OverTime = GetDecimal(row, nameof(EmployeeWorkHourDto.Week1OverTime)),
            Week2WorkedHour = GetDecimal(row, nameof(EmployeeWorkHourDto.Week2WorkedHour)),
            Week2OverTime = GetDecimal(row, nameof(EmployeeWorkHourDto.Week2OverTime)),
            Month1WorkedHour = GetDecimal(row, nameof(EmployeeWorkHourDto.Month1WorkedHour)),
            Month1OverTime = GetDecimal(row, nameof(EmployeeWorkHourDto.Month1OverTime)),
            Month2WorkedHour = GetDecimal(row, nameof(EmployeeWorkHourDto.Month2WorkedHour)),
            Month2OverTime = GetDecimal(row, nameof(EmployeeWorkHourDto.Month2OverTime)),
        };
    }

    private static DriverTripSummaryDto ToDriverTripSummaryDto(Dictionary<string, object> row)
    {
        return new DriverTripSummaryDto
        {
            EmployeeId = GetString(row, nameof(DriverTripSummaryDto.EmployeeId)),
            EmployeeName = GetString(row, nameof(DriverTripSummaryDto.EmployeeName)),
            HoursWorked = GetDecimal(row, nameof(DriverTripSummaryDto.HoursWorked)),
            DriveTime = GetDecimal(row, nameof(DriverTripSummaryDto.DriveTime)),
            EtaTime = GetDecimal(row, nameof(DriverTripSummaryDto.EtaTime)),
            NoOfTrips = GetInt(row, nameof(DriverTripSummaryDto.NoOfTrips)),
        };
    }

    private static string GetString(Dictionary<string, object> row, string key) =>
        row.TryGetValue(key, out var value) ? value?.ToString() ?? string.Empty : string.Empty;

    private static decimal GetDecimal(Dictionary<string, object> row, string key) =>
        row.TryGetValue(key, out var value) && value != null ? Convert.ToDecimal(value) : 0;

    private static int GetInt(Dictionary<string, object> row, string key) =>
        row.TryGetValue(key, out var value) && value != null ? Convert.ToInt32(value) : 0;

    private async Task<List<EmployeeWorkHourDto>> GetEmployeeWorkHourDetails(InputFilterDto input)
    {
        var rawResult = await reportRepository.GetEmployeeWorkHoursWithOrdersAsync(
            input.FromDate,
            input.ToDate,
            input.Stores,
            input.Employees,
            input.OrderTypes,
            input.TotalSubOrderAmount
        );

        var employeeWorkHoursDetails = rawResult.Select(ToEmployeeWorkHourDto).ToList();
        return employeeWorkHoursDetails;
    }

    private async Task<List<EmployeeOrderDetails>> GetEmployeeOrderDetails(InputFilterDto input)
    {
        var employees = await employeeRepository.GetQueryableAsync();
        var orders = await orderRepository.GetQueryableAsync();
        var subOrders = await subOrderRepository.GetQueryableAsync();
        var recipients = await recipientRepository.GetQueryableAsync();
        var deliveryDetails = await deliveryDetailRepository.GetQueryableAsync();
        var stores = await storeRepository.GetQueryableAsync();
        var paymentHistories = await paymentRepository.GetQueryableAsync();
        var values = await valueRepository.GetQueryableAsync();
        var customers = await customerRepository.GetQueryableAsync();
        var phoneDirectories = await phoneDirectoryRepository.GetQueryableAsync();
        var amountFilter = input.TotalSubOrderAmount;

        var query =
            from order in orders
            join subOrder in subOrders on order.Id equals subOrder.OrderId
            join employee in employees on order.EmployeeId equals employee.EmployeeId
            join store in stores on employee.LocationId equals store.Id
            join paymentHistory in paymentHistories on order.Id equals paymentHistory.OrderId
            join value in values on employee.DepartmentValueId equals value.Id
            join recipient in recipients
                on subOrder.RecipientId equals recipient.Id
                into recipientGroup
            from recipient in recipientGroup.DefaultIfEmpty()
            join deliveryDetail in deliveryDetails
                on subOrder.DeliveryDetailId equals deliveryDetail.Id
                into deliveryDetailsGroup
            from deliveryDetail in deliveryDetailsGroup.DefaultIfEmpty()
            join customer in customers
                on order.CustomerId equals customer.Id
                into customerDetailsGroup
            from customer in customerDetailsGroup.DefaultIfEmpty()
            join phone in phoneDirectories on customer.Id equals phone.EntityId into phoneGroup
            from phone in phoneGroup
                .Where(p => p.IsPrimary)
                .OrderBy(p => p.PhoneNumber)
                .Take(1)
                .DefaultIfEmpty()
            where
                order.OrderStatus == OrderStatus.Complete
                && order.DeliveryStatus == OrderDeliveryStatus.Delivered
                && (
                    !input.FromDate.HasValue || order.CreationTime.Date >= input.FromDate.Value.Date
                )
                && (
                    !input.ToDate.HasValue
                    || order.CreationTime <= input.ToDate.Value.Date.AddHours(23).AddMinutes(59)
                )
                && (!input.OrderTypes.Any() || input.OrderTypes.Contains((int)order.OrderType))
                && (!input.Stores.Any() || input.Stores.Contains(store.Id))
                && (!input.Employees.Any() || input.Employees.Contains(employee.EmployeeId))
                && (
                    !amountFilter.HasValue
                    || subOrder.SubTotal == amountFilter.Value
                    || order.OrderTotal == amountFilter.Value
                )

            select new EmployeeOrderDetails
            {
                SubOrderId = subOrder.Id,
                SubOrderNumber = subOrder.SubOrderNumber,
                OrderType = order.OrderType,
                DeliveryCategory = subOrder.DeliveryCategory,
                PaymentMethod = paymentHistory.PaymentMethod,
                StoreCode = store.StoreCode,
                EmployeeId = employee.EmployeeId,
                EmployeeName = employee.FirstName + ' ' + employee.LastName,
                SoldPhoneNumber = phone != null ? phone.PhoneNumber : null,
                RecipientName =
                    recipient != null ? recipient.FirstName + ' ' + recipient.LastName : "-",
                OrderDate = order.CreationTime,
                DeliveryDate = subOrder.DeliveredDate != null ? subOrder.DeliveredDate : null,
                SubTotal = subOrder.SubTotal,
                DiscountAmount = subOrder.DiscountAmount,
                DeliveryFee = subOrder.DeliveryFee,
                RelayFee = subOrder.RelayFee,
                SalesTax = subOrder.SalesTax,
            };

        return await query.AsNoTracking().ToListAsync();
    }
}
