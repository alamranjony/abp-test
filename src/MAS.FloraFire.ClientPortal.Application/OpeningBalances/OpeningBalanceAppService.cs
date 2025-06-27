using System;
using System.Linq;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Employees;
using MAS.FloraFire.ClientPortal.Localization;
using MAS.FloraFire.ClientPortal.Payment;
using MAS.FloraFire.ClientPortal.PaymentHistories;
using MAS.FloraFire.ClientPortal.Permissions;
using MAS.FloraFire.ClientPortal.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Volo.Abp;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace MAS.FloraFire.ClientPortal.OpeningBalances;

public class OpeningBalanceAppService(
    IRepository<OpeningBalance> openingBalanceRepository,
    IStringLocalizer<ClientPortalResource> stringLocalizer,
    IStoreContextService storeContextService,
    IEmployeeAppService employeeAppService,
    IRepository<PaymentHistory, Guid> paymentHistoryRepository
) : ApplicationService, IOpeningBalanceAppService
{
    [Authorize(ClientPortalPermissions.Orders.OpeningBalance)]
    public async Task CreateAsync(CreateUpdateOpeningBalanceDto input)
    {
        input.UserId = await employeeAppService.IsGenericUserAsync()
            ? await AssignUserId(input)
            : CurrentUser.Id;

        var openingBalance = ObjectMapper.Map<CreateUpdateOpeningBalanceDto, OpeningBalance>(input);

        var currentStore = await storeContextService.GetCurrentStoreAsync();

        openingBalance.StoreId = currentStore?.Id;
        openingBalance.TenantId = CurrentTenant.Id;

        await openingBalanceRepository.InsertAsync(openingBalance);
    }

    [Authorize(ClientPortalPermissions.Orders.OpeningBalance)]
    public async Task<OpeningBalanceDto?> GetTodayOpeningBalanceAsync()
    {
        var currentStore = await storeContextService.GetCurrentStoreAsync();

        if (currentStore is null)
            return null;

        var openingBalance = await openingBalanceRepository.FirstOrDefaultAsync(ob =>
            ob.CreationTime.Date == DateTime.Today
            && !ob.ClosingDate.HasValue
            && ob.StoreId == currentStore!.Id
        );

        if (openingBalance is null)
            return null;

        return ObjectMapper.Map<OpeningBalance, OpeningBalanceDto>(openingBalance);
    }

    [Authorize(ClientPortalPermissions.Orders.OpeningBalance)]
    public async Task UpdateAsync(CreateUpdateOpeningBalanceDto input)
    {
        var currentStore = await storeContextService.GetCurrentStoreAsync();

        if (currentStore is null)
            return;

        var openingBalance = await GetTodayOpeningBalanceAsync(currentStore.Id);

        if (openingBalance is null)
            throw new UserFriendlyException(stringLocalizer["Pos:OpeningBalanceNotFound"]);

        openingBalance.UserId = await employeeAppService.IsGenericUserAsync()
            ? await AssignUserId(input)
            : CurrentUser.Id;

        openingBalance.Balance = input.Balance;
        openingBalance.TenantId = CurrentTenant.Id;

        await openingBalanceRepository.UpdateAsync(openingBalance);
    }

    [Authorize(ClientPortalPermissions.Orders.OpeningBalance)]
    public async Task<OpeningBalancePaidAmountsDto> GetOpeningBalancePaidAmountsAsync()
    {
        var currentStore = await storeContextService.GetCurrentStoreAsync();

        if (currentStore is null)
            throw new UserFriendlyException(stringLocalizer["Store:NotFound"]);

        var openingBalance = await GetTodayOpeningBalanceAsync(currentStore.Id);

        if (openingBalance is null)
            throw new UserFriendlyException(stringLocalizer["Pos:OpeningBalanceNotFound"]);

        var paymentHistories = await paymentHistoryRepository.GetQueryableAsync();

        var filteredPayments = paymentHistories.Where(ph =>
            ph.CreationTime >= openingBalance.CreationTime
        );

        var groupedAmounts = await filteredPayments
            .GroupBy(ph => ph.PaymentMethod)
            .Select(group => new
            {
                PaymentMethod = group.Key,
                TotalAmount = group.Sum(ph => ph.AmountCharged),
            })
            .ToListAsync();

        var paidAmountsDto = new OpeningBalancePaidAmountsDto
        {
            OpeningBalance = openingBalance.Balance,
            TotalCashAmount =
                groupedAmounts
                    .FirstOrDefault(g => g.PaymentMethod == PaymentMethod.Cash)
                    ?.TotalAmount ?? 0,
            TotalCheckAmount =
                groupedAmounts
                    .FirstOrDefault(g => g.PaymentMethod == PaymentMethod.Check)
                    ?.TotalAmount ?? 0,
            TotalCardAmount =
                groupedAmounts
                    .FirstOrDefault(g => g.PaymentMethod == PaymentMethod.Card)
                    ?.TotalAmount ?? 0,
            TotalHouseAccountAmount =
                groupedAmounts
                    .FirstOrDefault(g => g.PaymentMethod == PaymentMethod.HouseAccount)
                    ?.TotalAmount ?? 0,
            TotalGiftCardAmount =
                groupedAmounts
                    .FirstOrDefault(g => g.PaymentMethod == PaymentMethod.GiftCard)
                    ?.TotalAmount ?? 0,
        };

        return paidAmountsDto;
    }

    [Authorize(ClientPortalPermissions.Orders.OpeningBalance)]
    public async Task CloseOpeningBalanceAsync(CreateUpdateOpeningBalanceDto input)
    {
        var currentStore = await storeContextService.GetCurrentStoreAsync();
        if (currentStore is null)
            return;

        var openingBalance = await GetTodayOpeningBalanceAsync(currentStore.Id);

        if (openingBalance is null)
            throw new UserFriendlyException(stringLocalizer["Pos:OpeningBalanceNotFound"]);

        openingBalance.UserId = await employeeAppService.IsGenericUserAsync()
            ? await AssignUserId(input)
            : CurrentUser.Id;

        openingBalance.ClosingDate = DateTime.UtcNow;
        openingBalance.Note = input.Note;
        openingBalance.TenantId = CurrentTenant.Id;

        await openingBalanceRepository.UpdateAsync(openingBalance);
    }

    private async Task<Guid> AssignUserId(CreateUpdateOpeningBalanceDto input)
    {
        var employee = await employeeAppService.GetEmployeeByEmployeeIdAsync(input.EmployeeId!);

        return employee.UserId;
    }

    private async Task<OpeningBalance?> GetTodayOpeningBalanceAsync(Guid storeId)
    {
        return await openingBalanceRepository.FirstOrDefaultAsync(ob =>
            ob.CreationTime.Date == DateTime.Today
            && !ob.ClosingDate.HasValue
            && ob.StoreId == storeId
        );
    }
}
