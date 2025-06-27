using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Common;
using MAS.FloraFire.ClientPortal.CorporateSettings;
using MAS.FloraFire.ClientPortal.Countries;
using MAS.FloraFire.ClientPortal.Employees;
using MAS.FloraFire.ClientPortal.Logs;
using MAS.FloraFire.ClientPortal.Permissions;
using MAS.FloraFire.ClientPortal.ProductRecipes;
using MAS.FloraFire.ClientPortal.Products;
using MAS.FloraFire.ClientPortal.Recipients;
using MAS.FloraFire.ClientPortal.StateProvinces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Timing;

namespace MAS.FloraFire.ClientPortal.Orders;

public class DesignerOrderAppService : ClientPortalAppService, IDesignerOrderAppService
{
    private readonly IRepository<Order, Guid> _orderRepository;
    private readonly IRepository<SubOrder, Guid> _subOrderRepository;
    private readonly IRepository<Employee, Guid> _employeeRepository;
    private readonly IRepository<Product, Guid> _productRepository;
    private readonly IRepository<Recipient, Guid> _recipientRepository;
    private readonly IRepository<Country, Guid> _countryRepository;
    private readonly IRepository<StateProvince, Guid> _stateProvinceRepository;
    private readonly ICorporateSettingAppService _corporateSettingAppService;
    private readonly IEmployeeAppService _employeeAppService;
    private readonly IProductStockAppService _productStockAppService;
    private readonly IClock _clock;
    private readonly IAuditLogAppService _auditLogAppService;
    private readonly IRepository<ProductRecipe, Guid> _recipeProductRepository;

    public DesignerOrderAppService(
        IRepository<Order, Guid> orderRepository,
        IRepository<SubOrder, Guid> subOrderRepository,
        IRepository<Employee, Guid> employeeRepository,
        IRepository<Product, Guid> productRepository,
        IRepository<Recipient, Guid> recipientRepository,
        IRepository<Country, Guid> countryRepository,
        IRepository<StateProvince, Guid> stateProvinceRepository,
        ICorporateSettingAppService corporateSettingAppService,
        IEmployeeAppService employeeAppService,
        IClock clock,
        IAuditLogAppService auditLogAppService,
        IRepository<ProductRecipe, Guid> recipeProductRepository,
        IProductStockAppService productStockAppService
    )
    {
        _orderRepository = orderRepository;
        _subOrderRepository = subOrderRepository;
        _employeeRepository = employeeRepository;
        _productRepository = productRepository;
        _recipientRepository = recipientRepository;
        _countryRepository = countryRepository;
        _stateProvinceRepository = stateProvinceRepository;
        _corporateSettingAppService = corporateSettingAppService;
        _employeeAppService = employeeAppService;
        _clock = clock;
        _auditLogAppService = auditLogAppService;
        _recipeProductRepository = recipeProductRepository;
        _productStockAppService = productStockAppService;
    }

    [Authorize(ClientPortalPermissions.Design.Default)]
    public async Task<PagedResultDto<DesignerSubOrderControlListDto>> GetAllDesignerOrdersAsync(
        FilterPagedAndSortedDesignerOrderListRequestDto filter
    )
    {
        await UpdateUnPrintedSubOrdersDesignStatusAsync();

        var query = (await BuildOrderQueryAsync(filter)).AsNoTracking();
        var totalCount = await query.CountAsync();
        var items = await query
            .OrderBy(NormalizeSorting(filter.Sorting))
            .PageBy(filter.SkipCount, filter.MaxResultCount)
            .ToListAsync();

        return new PagedResultDto<DesignerSubOrderControlListDto>(totalCount, items);
    }

    private async Task<IQueryable<DesignerSubOrderControlListDto>> BuildOrderQueryAsync(
        FilterPagedAndSortedDesignerOrderListRequestDto filter
    )
    {
        var orderQueryable = await _orderRepository.GetQueryableAsync();
        var subOrderQueryable = await _subOrderRepository.GetQueryableAsync();
        var employeeQueryable = await _employeeRepository.GetQueryableAsync();
        var productQueryable = await _productRepository.GetQueryableAsync();
        var recipientQueryable = await _recipientRepository.GetQueryableAsync();
        var countryQueryable = await _countryRepository.GetQueryableAsync();
        var stateProvinceQueryable = await _stateProvinceRepository.GetQueryableAsync();

        var query =
            from order in orderQueryable
            join subOrder in subOrderQueryable on order.Id equals subOrder.OrderId
            join designer in employeeQueryable
                on subOrder.DesignerId equals designer.EmployeeId
                into designerDetailsGroup
            from designer in designerDetailsGroup.DefaultIfEmpty()
            join product in productQueryable
                on subOrder.ProductId equals product.Id
                into productDetailsGroup
            from product in productDetailsGroup.DefaultIfEmpty()
            join recipient in recipientQueryable
                on subOrder.RecipientId equals recipient.Id
                into recipientGroup
            from recipient in recipientGroup.DefaultIfEmpty()
            join country in countryQueryable
                on recipient.CountryId equals country.Id
                into countryGroup
            from country in countryGroup.DefaultIfEmpty()
            join stateProvince in stateProvinceQueryable
                on recipient.StateProvinceId equals stateProvince.Id
                into stateProvinceGroup
            from stateProvince in stateProvinceGroup.DefaultIfEmpty()
            where
                order.OrderStatus != OrderStatus.Complete
                && subOrder.DesignStatus != DesignStatus.Complete
            select new
            {
                order,
                subOrder,
                designer,
                product,
                recipient,
                country,
                stateProvince,
            };

        query = query.Where(x =>
            (!filter.FromDate.HasValue || x.order.CreationTime.Date >= filter.FromDate.Value.Date)
            && (!filter.ToDate.HasValue || x.order.CreationTime.Date <= filter.ToDate.Value.Date)
            && (!filter.DesignStatus.HasValue || x.subOrder.DesignStatus == filter.DesignStatus)
            && (
                !filter.AssignedEmployees.Any()
                || (
                    !string.IsNullOrEmpty(x.subOrder.DesignerId)
                    && filter.AssignedEmployees.Contains(x.subOrder.DesignerId)
                )
            )
            && (
                string.IsNullOrEmpty(filter.Keyword)
                || (
                    x.recipient != null
                    && (x.recipient.FirstName + " " + x.recipient.LastName).Contains(filter.Keyword)
                )
                || (
                    x.recipient != null
                    && x.stateProvince != null
                    && x.country != null
                    && (
                        x.recipient.Address1
                        + " "
                        + x.recipient.Address2
                        + " "
                        + x.recipient.City
                        + " "
                        + x.recipient.ZipCode
                        + " "
                        + x.stateProvince.Name
                        + " "
                        + x.country.Name
                        + " "
                        + x.recipient.ZipCode
                    ).Contains(filter.Keyword)
                )
                || (x.product != null && x.product.Name.Contains(filter.Keyword))
                || (x.product != null && x.product.ProductCode.Contains(filter.Keyword))
                || (x.product != null && x.product.Description.Contains(filter.Keyword))
                || x.subOrder.SubOrderNumber.ToString().Contains(filter.Keyword)
            )
        );

        return query.Select(x => new DesignerSubOrderControlListDto
        {
            OrderId = x.order.Id,
            SubOrderId = x.subOrder.Id,
            OrderNumber = x.order.OrderNumber,
            SubOrderNumber = x.subOrder.SubOrderNumber,
            OrderType = x.order.OrderType,
            OrderStatus = x.order.OrderStatus,
            DesignStatus = x.subOrder.DesignStatus,
            ProductName = x.product != null ? x.product.Name : string.Empty,
            ProductId = x.product != null ? x.product.Id : Guid.Empty,
            SubOrderDeliveryStatus = x.subOrder.DeliveryStatus,
            RecipientAddress =
                x.recipient != null
                    ? x.recipient.Address1
                        + " "
                        + x.recipient.City
                        + " "
                        + x.recipient.ZipCode
                        + " "
                        + x.stateProvince.Name
                        + " "
                        + x.country.Name
                    : null,
            DeliveredDate = x.subOrder.DeliveredDate,
            DeliveryCategory = x.subOrder.DeliveryCategory,
            Recipient =
                x.recipient != null ? x.recipient.FirstName + " " + x.recipient.LastName : null,
            AssignedEmployeeId = x.subOrder.DesignerId,
            AssignedEmployeeName =
                x.designer != null ? x.designer.FirstName + " " + x.designer.LastName : null,
        });
    }

    private static string NormalizeSorting(string sorting)
    {
        if (sorting.IsNullOrEmpty())
            return $"{nameof(DesignerSubOrderControlListDto.SubOrderNumber)} desc";

        return sorting.ToLower() switch
        {
            var s when s.Contains("recipientaddress") => sorting.Replace(
                "recipientAddress",
                $"{nameof(DesignerSubOrderControlListDto.RecipientAddress).ToLower()}",
                StringComparison.OrdinalIgnoreCase
            ),
            var s when s.Contains("productname") => sorting.Replace(
                "productname",
                $"{nameof(DesignerSubOrderControlListDto.ProductName).ToLower()}",
                StringComparison.OrdinalIgnoreCase
            ),
            var s when s.Contains("designstatus") => sorting.Replace(
                "designstatus",
                $"{nameof(DesignerSubOrderControlListDto.DesignStatus).ToLower()}",
                StringComparison.OrdinalIgnoreCase
            ),
            var s when s.Contains("assignedemployee") => sorting.Replace(
                "assignedemployee",
                $"{nameof(DesignerSubOrderControlListDto.AssignedEmployeeName).ToLower()}",
                StringComparison.OrdinalIgnoreCase
            ),
            _ => sorting,
        };
    }

    private async Task UpdateUnPrintedSubOrdersDesignStatusAsync()
    {
        int orderCutOffTime = await _corporateSettingAppService.GetOrderCutOffTimeAsync();
        var unprintedSubOrders = await _subOrderRepository.GetListAsync(c =>
            c.DesignStatus == DesignStatus.UnPrint
            && _clock.Now > c.CreationTime.AddMinutes(orderCutOffTime)
        );

        if (unprintedSubOrders.Count == 0)
            return;

        foreach (var unPrintSubOrder in unprintedSubOrders)
        {
            unPrintSubOrder.DesignStatus = DesignStatus.Print;
        }

        await _subOrderRepository.UpdateManyAsync(unprintedSubOrders, autoSave: true);
    }

    [Authorize(ClientPortalPermissions.Design.AssignOrder)]
    public async Task<SubOrderDto> GetAssignedAndCompletedSubOrderAsync(string subOrderNo)
    {
        if (!IsValidSubOrderNumber(subOrderNo))
            throw new UserFriendlyException(L["DesignerOrder:InvalidOrderNo", subOrderNo]);

        var (parsedSubOrderNo, prefix) = ParseSubOrderNumberWithPrefix(subOrderNo);

        var existingSubOrder = await _subOrderRepository.FirstOrDefaultAsync(c =>
            c.SubOrderNumber == parsedSubOrderNo
        );
        if (existingSubOrder is null)
            throw new UserFriendlyException(L["DesignerOrder:OrderNotFound", parsedSubOrderNo]);

        ValidateOrderIsAssignableOrCompletable(existingSubOrder);

        var currentEmployee = await _employeeAppService.GetCurrentEmployeeAsync();
        if (currentEmployee is null)
            throw new UserFriendlyException(L["DesignerOrder:CurrentUserNotFound"]);

        if (prefix == DesignerOrderDefaults.PooledOrderPrefix)
        {
            existingSubOrder = UpdateStatusForPooledOrder(
                existingSubOrder,
                currentEmployee.EmployeeId
            );
        }
        else
        {
            if (
                existingSubOrder.DesignerId is not null
                && existingSubOrder.DesignerId != currentEmployee.EmployeeId
            )
                throw new UserFriendlyException(
                    L["DesignerOrder:OrderAlreadyAssigned", parsedSubOrderNo]
                );

            existingSubOrder = UpdateStatusForAssignedOrCompletedOrder(
                existingSubOrder,
                currentEmployee.EmployeeId
            );
        }

        await _subOrderRepository.UpdateAsync(existingSubOrder, autoSave: true);
        await UpdateOrderStatusAsync(existingSubOrder.OrderId);

        var subOrderDto = ObjectMapper.Map<SubOrder, SubOrderDto>(existingSubOrder);
        var productStockAdjustments =
            await _productStockAppService.PrepareProductStockAdjustmentDtoList(
                new List<SubOrderDto> { subOrderDto }
            );
        await _productStockAppService.UpdateProductStockAsync(
            productStockAdjustments,
            designStatus: subOrderDto.DesignStatus
        );

        return subOrderDto;
    }

    private void ValidateOrderIsAssignableOrCompletable(SubOrder subOrder)
    {
        switch (subOrder.DesignStatus)
        {
            case DesignStatus.UnPrint:
                throw new UserFriendlyException(L["DesignerOrder:NotAssignableDuringUnprint"]);

            case DesignStatus.Complete:
                throw new UserFriendlyException(
                    L["DesignerOrder:OrderAlreadyCompleted", subOrder.SubOrderNumber]
                );

            case DesignStatus.Review:
                throw new UserFriendlyException(
                    L["DesignerOrder:OrderInReview", subOrder.SubOrderNumber]
                );

            default:
                break;
        }
    }

    private SubOrder UpdateStatusForPooledOrder(SubOrder existingSubOrder, string currentEmployeeId)
    {
        existingSubOrder.DesignStatus = DesignStatus.Complete;
        existingSubOrder.DesignerId ??= currentEmployeeId;
        if (existingSubOrder.DeliveryCategory == DeliveryCategory.CarryOut)
        {
            existingSubOrder.DeliveryStatus = SubOrderDeliveryStatus.Delivered;
            existingSubOrder.DeliveredDate = _clock.Now;
        }
        if (existingSubOrder.DeliveryCategory == DeliveryCategory.WillCall)
            existingSubOrder.DeliveryStatus = SubOrderDeliveryStatus.ToBePickedUp;
        if (existingSubOrder.DeliveryCategory == DeliveryCategory.Recipient)
            existingSubOrder.DeliveryStatus = SubOrderDeliveryStatus.ToBeDelivered;

        return existingSubOrder;
    }

    private SubOrder UpdateStatusForAssignedOrCompletedOrder(
        SubOrder existingSubOrder,
        string currentEmployeeId
    )
    {
        existingSubOrder.DesignerId ??= currentEmployeeId;
        existingSubOrder.DesignStatus =
            existingSubOrder.DesignStatus == DesignStatus.Assigned
                ? DesignStatus.Complete
                : DesignStatus.Assigned;

        if (existingSubOrder.DesignStatus == DesignStatus.Complete)
        {
            if (existingSubOrder.DeliveryCategory == DeliveryCategory.CarryOut)
            {
                existingSubOrder.DeliveryStatus = SubOrderDeliveryStatus.Delivered;
                existingSubOrder.DeliveredDate = _clock.Now;
            }
            if (existingSubOrder.DeliveryCategory == DeliveryCategory.WillCall)
                existingSubOrder.DeliveryStatus = SubOrderDeliveryStatus.ToBePickedUp;
            if (existingSubOrder.DeliveryCategory == DeliveryCategory.Recipient)
                existingSubOrder.DeliveryStatus = SubOrderDeliveryStatus.ToBeDelivered;
        }

        return existingSubOrder;
    }

    private async Task UpdateOrderStatusAsync(Guid orderId)
    {
        var isAllItemsCompleted = await (await _subOrderRepository.GetQueryableAsync())
            .Where(c => c.OrderId == orderId)
            .AllAsync(c =>
                c.DesignStatus == DesignStatus.Complete
                && c.DeliveryCategory == DeliveryCategory.CarryOut
            );

        if (!isAllItemsCompleted)
            return;

        var existingOrder = await _orderRepository.FirstOrDefaultAsync(c => c.Id == orderId);
        if (existingOrder == null)
            return;

        existingOrder.OrderStatus = OrderStatus.Complete;
        await _orderRepository.UpdateAsync(existingOrder);
    }

    private bool IsValidSubOrderNumber(string subOrderNo)
    {
        if (string.IsNullOrWhiteSpace(subOrderNo))
            return false;

        return Regex.IsMatch(subOrderNo, DesignerOrderDefaults.OrderNoValidatePattern);
    }

    private (int subOrderNumber, char? prefix) ParseSubOrderNumberWithPrefix(string subOrderNo)
    {
        var match = Regex.Match(subOrderNo, DesignerOrderDefaults.OrderNoExtractPattern);

        if (!match.Success)
            return (0, null);

        string numberPart = match.Groups["number"].Value;
        char? prefix = match.Groups[1].Success ? match.Groups[1].Value[0] : null;

        return (int.TryParse(numberPart, out var result) ? result : 0, prefix);
    }

    [Authorize(ClientPortalPermissions.Design.AssignOrder)]
    public async Task ChangeAssignedEmployeeAsync(int subOrderNo, string employeeId)
    {
        var existingSubOrder = await _subOrderRepository.FirstOrDefaultAsync(c =>
            c.SubOrderNumber == subOrderNo
        );
        if (existingSubOrder is null)
            throw new UserFriendlyException(L["DesignerOrder:OrderNotFound"]);

        if (
            existingSubOrder.DesignStatus != DesignStatus.Assigned
            || existingSubOrder.DesignerId is null
        )
            throw new UserFriendlyException(L["DesignerOrder:OrderNotAssigned"]);

        var oldAssigneeId = existingSubOrder.DesignerId;
        existingSubOrder.DesignerId = employeeId;
        await _subOrderRepository.UpdateAsync(existingSubOrder);

        await _auditLogAppService.InsertAuditLogAsync(
            LogTypes.AuditLogType.Order,
            $"Order assigned employee changed from employee '{oldAssigneeId}' to '{employeeId}'.",
            "Order",
            existingSubOrder.Id
        );
    }

    [Authorize(ClientPortalPermissions.Design.UpdateOrderDetails)]
    public async Task<DesignerSubOrderControlListDto> GetDesignerOrderDetailsAsync(
        int subOrderNumber
    )
    {
        var orderQueryable = await _orderRepository.GetQueryableAsync();
        var subOrderQueryable = await _subOrderRepository.GetQueryableAsync();
        var employeeQueryable = await _employeeRepository.GetQueryableAsync();
        var productQueryable = await _productRepository.GetQueryableAsync();
        var recipientQueryable = await _recipientRepository.GetQueryableAsync();
        var countryQueryable = await _countryRepository.GetQueryableAsync();
        var stateProvinceQueryable = await _stateProvinceRepository.GetQueryableAsync();

        var query =
            from order in orderQueryable
            join subOrder in subOrderQueryable on order.Id equals subOrder.OrderId
            join product in productQueryable on subOrder.ProductId equals product.Id
            join designer in employeeQueryable
                on subOrder.DesignerId equals designer.EmployeeId
                into designerGroup
            from designer in designerGroup.DefaultIfEmpty()

            join recipient in recipientQueryable
                on subOrder.RecipientId equals recipient.Id
                into recipientGroup
            from recipient in recipientGroup.DefaultIfEmpty()
            join country in countryQueryable
                on recipient.CountryId equals country.Id
                into countryGroup
            from country in countryGroup.DefaultIfEmpty()
            join stateProvince in stateProvinceQueryable
                on recipient.StateProvinceId equals stateProvince.Id
                into stateGroup
            from stateProvince in stateGroup.DefaultIfEmpty()
            where
                order.OrderStatus != OrderStatus.Complete
                && subOrder.DesignStatus != DesignStatus.Complete
                && subOrder.SubOrderNumber == subOrderNumber
            select new DesignerSubOrderControlListDto
            {
                OrderNumber = subOrder.SubOrderNumber,
                AssignedEmployeeName =
                    designer != null ? $"{designer.FirstName} {designer.LastName}" : null,
                OrderDetails = subOrder.OrderDetails,
                RecipientAddress =
                    recipient != null
                        ? CommonHelper.GetFullAddress(
                            recipient.Address1,
                            recipient.Address2,
                            recipient.City,
                            stateProvince.Name,
                            country.Name,
                            recipient.ZipCode
                        )
                        : null,
                ProductName = product.Name,
                DesignStatus = subOrder.DesignStatus,
                HasProductRecipe = product.HasRecipes ?? false,
                ProductId = product.Id,
                SubOrderId = subOrder.Id,
            };

        var dto = await query.AsNoTracking().FirstOrDefaultAsync();

        if (dto is null)
            throw new UserFriendlyException(L["SubOrder:NotFoundException"]);

        if (dto.HasProductRecipe)
            await LoadRecipeProductsAsync(dto);

        return dto;
    }

    private async Task LoadRecipeProductsAsync(DesignerSubOrderControlListDto dto)
    {
        var recipeProducts = await _recipeProductRepository.GetListAsync(p =>
            p.MasterProductId == dto.ProductId
        );
        var recipeProductIds = recipeProducts.Select(p => p.ProductId).ToList();

        var allProducts = await _productRepository.GetListAsync();
        var matchedProducts = allProducts.Where(p => recipeProductIds.Contains(p.Id)).ToList();

        var mappedDtos = ObjectMapper.Map<List<ProductRecipe>, List<ProductRecipeDto>>(
            recipeProducts
        );

        foreach (var item in mappedDtos)
        {
            var match = matchedProducts.FirstOrDefault(p => p.Id == item.ProductId);
            if (match != null)
            {
                item.ProductCode = match.ProductCode;
                item.Description = match.Description;
            }
        }

        dto.RecipeProductsList = mappedDtos;
    }
}
