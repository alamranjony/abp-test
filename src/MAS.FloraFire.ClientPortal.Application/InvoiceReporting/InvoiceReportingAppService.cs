using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Customers;
using MAS.FloraFire.ClientPortal.Employees;
using MAS.FloraFire.ClientPortal.Orders;
using MAS.FloraFire.ClientPortal.Payment;
using MAS.FloraFire.ClientPortal.PaymentHistories;
using MAS.FloraFire.ClientPortal.Permissions;
using MAS.FloraFire.ClientPortal.Recipients;
using MAS.FloraFire.ClientPortal.Services;
using MAS.FloraFire.ClientPortal.Shops;
using MAS.FloraFire.ClientPortal.Stores;
using MAS.FloraFire.ClientPortal.Transactions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Domain.Repositories;

namespace MAS.FloraFire.ClientPortal.InvoiceReporting;

public class InvoiceReportingAppService(
    IRepository<Order> orderRepository,
    IRepository<Employee> employeeRepository,
    IRepository<SubOrder> subOrderRepository,
    IRepository<Customer> customerRepository,
    IRepository<Store> storeRepository,
    IRepository<PaymentHistory> paymentHistoryRepository,
    IStoreContextService storeContextService,
    IRepository<FinancialTransaction> financialTransactionRepository,
    IRepository<DeliveryDetail> deliveryDetailRepository,
    IRepository<Shop> shopRepository,
    IRepository<Recipient> recipientRepository
) : ClientPortalAppService
{
    public async Task<List<SubOrderControlListDto>> GetDailyInvoiceRegisterListAsync(
        DateTime fromDate,
        DateTime toDate
    )
    {
        var currentStore = await storeContextService.GetCurrentStoreOrThrowAsync();

        var query =
            from order in await orderRepository.GetQueryableAsync()
            join employee in await employeeRepository.GetQueryableAsync()
                on order.EmployeeId equals employee.EmployeeId
            join paymentHistory in await paymentHistoryRepository.GetQueryableAsync()
                on order.Id equals paymentHistory.OrderId
            join transaction in await financialTransactionRepository.GetQueryableAsync()
                on order.Id equals transaction.OrderId
            join store in await storeRepository.GetQueryableAsync()
                on order.CurrentStoreId equals store.Id
            join customer in await customerRepository.GetQueryableAsync()
                on order.CustomerId equals customer.Id
                into customerGroup
            from customer in customerGroup.DefaultIfEmpty()
            where
                order.CurrentStoreId == currentStore.Id
                && transaction.AccountingStatus == AccountingStatus.Invoiced
                && order.CreationTime.Date >= fromDate.Date
                && order.CreationTime <= toDate.AddDays(1).AddTicks(-1)

            select new SubOrderControlListDto
            {
                SalesRepresentative = employee.EmployeeId,
                OrderDate = order.CreationTime,
                DiscountAmount = order.OrderDiscount,
                TaxAmount = order.TaxAmount,
                TipAmount = order.TipAmount,
                DeliveryFee = order.DeliveryTotal,
                OrderTotal = order.OrderTotal,
                OrderNumber = order.OrderNumber,
                CustomerName = customer != null ? $"{customer.CustomerId}-{customer.Name}" : "-",
                OriginalStoreName = store.StoreName,
                OrderId = order.Id,
                OrderType = order.OrderType,
                PaymentMethod = paymentHistory.PaymentMethod,
            };

        var result = await query.AsNoTracking().ToListAsync();
        var orderIdList = result.Select(r => r.OrderId).ToList();
        var subOrders = await subOrderRepository.GetListAsync(s => orderIdList.Contains(s.OrderId));
        foreach (var item in result)
        {
            var subOrderList = subOrders.Where(s => s.OrderId == item.OrderId).ToList();
            item.DeliveryCategoryList = string.Join(
                ",",
                subOrderList.Select(s => s.DeliveryCategory.ToString()).Distinct()
            );
            item.TotalUnitPrice = subOrderList.Sum(s => s.SubTotal);
            item.DeliveryDate = subOrderList.Max(s => s.DeliveredDate);
        }

        return result;
    }

    public async Task<List<SubOrderControlListDto>> GetDailyInvoiceOrderListAndUpdateAsync(
        DateTime fromDate,
        DateTime toDate
    )
    {
        var currentStore = await storeContextService.GetCurrentStoreOrThrowAsync();

        var result = await GetSubOrderControlListAsync(fromDate, toDate, currentStore);
        var invoiceOrderList = new List<Guid>();

        foreach (var item in result)
        {
            var exceptions = GetExceptionsForSubOrder(item);
            if (exceptions.Any())
            {
                item.IsException = true;
                item.ExceptionReason = string.Join(",", exceptions);
            }
            else
            {
                invoiceOrderList.Add(item.OrderId);
            }
        }

        await UpdateFinancialTransactionsAsync(invoiceOrderList);
        return result;
    }

    private async Task<List<SubOrderControlListDto>> GetSubOrderControlListAsync(
        DateTime fromDate,
        DateTime toDate,
        StoreDto currentStore
    )
    {
        var query =
            from order in await orderRepository.GetQueryableAsync()
            join subOrder in await subOrderRepository.GetQueryableAsync()
                on order.Id equals subOrder.OrderId
            join paymentHistory in await paymentHistoryRepository.GetQueryableAsync()
                on order.Id equals paymentHistory.OrderId
            join transaction in await financialTransactionRepository.GetQueryableAsync()
                on order.Id equals transaction.OrderId
            join store in await storeRepository.GetQueryableAsync()
                on order.CurrentStoreId equals store.Id
            join customer in await customerRepository.GetQueryableAsync()
                on order.CustomerId equals customer.Id
                into customerGroup
            from customer in customerGroup.DefaultIfEmpty()
            join deliveryDetail in await deliveryDetailRepository.GetQueryableAsync()
                on subOrder.DeliveryDetailId equals deliveryDetail.Id
                into deliveryDetailGroup
            from deliveryDetail in deliveryDetailGroup.DefaultIfEmpty()
            where
                subOrder.StoreId == currentStore.Id
                && subOrder.CreationTime.Date >= fromDate.Date
                && subOrder.CreationTime <= toDate.AddDays(1).AddTicks(-1)
            select new SubOrderControlListDto
            {
                SubOrderNumber = subOrder.SubOrderNumber,
                OrderType = order.OrderType,
                DeliveryCategory = subOrder.DeliveryCategory,
                PaymentMethod = paymentHistory.PaymentMethod,
                CustomerName = customer != null ? $"${customer.CustomerId}-{customer.Name}" : "-",
                OrderDate = order.CreationTime,
                DeliveryDate =
                    subOrder.DeliveryCategory == DeliveryCategory.WillCall
                        ? subOrder.DeliveredDate
                        : deliveryDetail.DeliveryToDate,
                UnitPrice = subOrder.UnitPrice,
                DeliveredDate = subOrder.DeliveredDate,
                IsTaxExempt = customer != null && customer.TaxExempt,
                TaxAmount = order.TaxAmount,
                SubOrderDeliveryStatus = subOrder.DeliveryStatus,
                OrderStatus = order.OrderStatus,
                OrderTotal = transaction.TotalAmount,
                PaidAmount = transaction.PaidAmount,
                OrderId = order.Id,
            };

        return await query.AsNoTracking().ToListAsync();
    }

    private List<string> GetExceptionsForSubOrder(SubOrderControlListDto item)
    {
        var exceptions = new List<string>();

        if (item.DeliveryCategory == DeliveryCategory.WillCall && item.DeliveredDate == null)
            exceptions.Add(L["Invoicing:WillCallException"]);

        if (item.IsTaxExempt && item.TaxAmount > 0)
            exceptions.Add(L["Invoicing:TaxException"]);

        if (item.SubOrderDeliveryStatus != SubOrderDeliveryStatus.Delivered)
            exceptions.Add(L["Invoicing:DeliveryException"]);

        if (item.OrderStatus == OrderStatus.Hold)
            exceptions.Add(L["Invoicing:HoldException"]);

        if (
            item.OrderTotal != item.PaidAmount
            && (
                item.PaymentMethod != PaymentMethod.HouseAccount
                && item.PaymentMethod != PaymentMethod.Unpaid
            )
        )
            exceptions.Add(L["Invoicing:PaymentException"]);

        return exceptions;
    }

    private async Task UpdateFinancialTransactionsAsync(List<Guid> invoiceOrderList)
    {
        if (invoiceOrderList.Any())
        {
            var financialTransactionList = await financialTransactionRepository.GetListAsync(f =>
                invoiceOrderList.Contains(f.OrderId!.Value)
            );

            if (financialTransactionList.Any())
            {
                foreach (var item in financialTransactionList)
                    item.AccountingStatus = AccountingStatus.Invoiced;

                await financialTransactionRepository.UpdateManyAsync(financialTransactionList);
            }
        }
    }

    [Authorize(ClientPortalPermissions.InvoiceReports.Save)]
    [Authorize(ClientPortalPermissions.InvoiceReports.Print)]
    public async Task<List<SubOrderControlListDto>> GetPhoneOutOrderListAsync(
        DateTime fromDate,
        DateTime toDate
    )
    {
        var currentStore = await storeContextService.GetCurrentStoreOrThrowAsync();

        var query =
            from order in await orderRepository.GetQueryableAsync()
            join subOrder in await subOrderRepository.GetQueryableAsync()
                on order.Id equals subOrder.OrderId
            join shop in await shopRepository.GetQueryableAsync() on subOrder.ShopId equals shop.Id
            join store in await storeRepository.GetQueryableAsync()
                on subOrder.StoreId equals store.Id
            join deliveryDetail in await deliveryDetailRepository.GetQueryableAsync()
                on subOrder.DeliveryDetailId equals deliveryDetail.Id
            join recipient in await recipientRepository.GetQueryableAsync()
                on subOrder.RecipientId equals recipient.Id
            where
                subOrder.StoreId == currentStore.Id
                && (
                    order.OrderType == OrderType.WI
                    || order.OrderType == OrderType.WO
                    || order.OrderType == OrderType.PHO
                )
                && subOrder.CreationTime.Date >= fromDate.Date
                && subOrder.CreationTime <= toDate.AddDays(1).AddTicks(-1)

            select new SubOrderControlListDto
            {
                ShopCode = shop.ShopCode,
                ShopName = shop.Name,
                ShopPhone = shop.Phone,
                DeliveryDate = deliveryDetail.DeliveryToDate,
                RecipientName = $"{recipient.FirstName} {recipient.LastName}",
                OccasionCode = subOrder.OccasionCode,
                SubOrderNumber = subOrder.SubOrderNumber,
                Amount =
                    subOrder.SubTotal
                    + subOrder.DeliveryFee
                    + subOrder.DiscountAmount
                    + subOrder.SalesTax,
                WireServiceType = shop.WireServiceId,
            };

        var result = await query.AsNoTracking().ToListAsync();

        return result;
    }

    public async Task<List<SubOrderControlListDto>> GetUnpostedOrderListAndUpdateToPostedAsync(
        DateTime fromDate,
        DateTime toDate
    )
    {
        var result = await GetUnpostedOrderListAsync(fromDate, toDate);
        var toBePostedOrderIds = result.Select(order => order.OrderId).ToList();

        await UpdateFinancialTransactionsToPostedAsync(toBePostedOrderIds);
        return result;
    }

    private async Task<List<SubOrderControlListDto>> GetUnpostedOrderListAsync(
        DateTime fromDate,
        DateTime toDate
    )
    {
        var currentStore = await storeContextService.GetCurrentStoreOrThrowAsync();

        var query =
            from order in await orderRepository.GetQueryableAsync()
            join subOrder in await subOrderRepository.GetQueryableAsync()
                on order.Id equals subOrder.OrderId
            join employee in await employeeRepository.GetQueryableAsync()
                on order.EmployeeId equals employee.EmployeeId
            join paymentHistory in await paymentHistoryRepository.GetQueryableAsync()
                on order.Id equals paymentHistory.OrderId
            join transaction in await financialTransactionRepository.GetQueryableAsync()
                on order.Id equals transaction.OrderId
            join store in await storeRepository.GetQueryableAsync()
                on order.CurrentStoreId equals store.Id
            join customer in await customerRepository.GetQueryableAsync()
                on order.CustomerId equals customer.Id
                into customerGroup
            from customer in customerGroup.DefaultIfEmpty()
            join deliveryDetail in await deliveryDetailRepository.GetQueryableAsync()
                on subOrder.DeliveryDetailId equals deliveryDetail.Id
                into deliveryDetailGroup
            from deliveryDetail in deliveryDetailGroup.DefaultIfEmpty()
            join recipient in await recipientRepository.GetQueryableAsync()
                on subOrder.RecipientId equals recipient.Id
                into recipientGroup
            from recipient in recipientGroup.DefaultIfEmpty()
            where
                order.CurrentStoreId == currentStore.Id
                && transaction.AccountingStatus == AccountingStatus.Invoiced
                && subOrder.CreationTime.Date >= fromDate.Date
                && subOrder.CreationTime <= toDate.AddDays(1).AddTicks(-1)

            select new SubOrderControlListDto
            {
                SubOrderNumber = subOrder.SubOrderNumber,
                DeliveryCategory = subOrder.DeliveryCategory,
                SalesRepresentative = employee.EmployeeId,
                RecipientName = recipient != null ? recipient.LastName : "-",
                OrderDate = subOrder.CreationTime,
                DeliveryDate =
                    subOrder.DeliveryCategory == DeliveryCategory.WillCall
                        ? subOrder.DeliveredDate
                        : deliveryDetail.DeliveryToDate,
                PostDate = DateTime.UtcNow,
                DiscountAmount = subOrder.DiscountAmount,
                TaxAmount = subOrder.SalesTax,
                DeliveryFee = subOrder.DeliveryFee,
                UnitPrice = subOrder.UnitPrice,
                OrderTotal =
                    (subOrder.SubTotal + subOrder.SalesTax + subOrder.DeliveryFee)
                    - subOrder.DiscountAmount,
                CustomerName = customer != null ? $"{customer.CustomerId}-{customer.Name}" : "-",
                OrderId = order.Id,
                OrderType = order.OrderType,
                PaymentMethod = paymentHistory.PaymentMethod,
            };

        var result = await query.AsNoTracking().ToListAsync();
        return result;
    }

    private async Task UpdateFinancialTransactionsToPostedAsync(List<Guid> invoiceOrderList)
    {
        if (invoiceOrderList.Any())
        {
            var financialTransactionList = await financialTransactionRepository.GetListAsync(f =>
                invoiceOrderList.Contains(f.OrderId!.Value)
            );

            if (financialTransactionList.Any())
            {
                foreach (var item in financialTransactionList)
                    item.AccountingStatus = AccountingStatus.Posted;

                await financialTransactionRepository.UpdateManyAsync(financialTransactionList);
            }
        }
    }
}
