using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Employees;
using MAS.FloraFire.ClientPortal.Localization;
using MAS.FloraFire.ClientPortal.Logs;
using MAS.FloraFire.ClientPortal.Permissions;
using MAS.FloraFire.ClientPortal.Services;
using MAS.FloraFire.ClientPortal.Stores;
using MAS.FloraFire.ClientPortal.Transactions;
using MAS.FloraFire.ClientPortal.Values;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Security.Encryption;
using Volo.Abp.Timing;
using Volo.Abp.Uow;

namespace MAS.FloraFire.ClientPortal.MiscOrders;

[Authorize(ClientPortalPermissions.Orders.MiscOrder)]
public class MiscOrderAppService
    : CrudAppService<MiscOrder, MiscOrderDto, Guid, GetMiscOrderListDto, CreateUpdateMiscOrderDto>,
        IMiscOrderAppService
{
    private readonly IRepository<Employee, Guid> _employeeRepository;
    private readonly IStringEncryptionService _encryptionService;
    private readonly IFinancialTransactionAppService _financialTransactionService;
    private readonly IClock _clock;
    private readonly IAuditLogAppService _auditLogAppService;
    private readonly IStringLocalizer<ClientPortalResource> _stringLocalizer;
    private readonly IStoreContextService _storeContextService;
    private readonly IUnitOfWorkManager _unitOfWorkManager;
    private readonly IRepository<Store, Guid> _storeRepository;
    private readonly IRepository<Value, Guid> _valueRepository;

    public MiscOrderAppService(
        IRepository<MiscOrder, Guid> repository,
        IRepository<Employee, Guid> employeeRepository,
        IStringEncryptionService encryptionService,
        IFinancialTransactionAppService financialTransactionService,
        IClock clock,
        IAuditLogAppService auditLogAppService,
        IStringLocalizer<ClientPortalResource> stringLocalizer,
        IStoreContextService storeContextService,
        IUnitOfWorkManager unitOfWorkManager,
        IRepository<Store, Guid> storeRepository,
        IRepository<Value, Guid> valueRepository
    )
        : base(repository)
    {
        _employeeRepository = employeeRepository;
        _encryptionService = encryptionService;
        _financialTransactionService = financialTransactionService;
        _clock = clock;
        _auditLogAppService = auditLogAppService;
        _stringLocalizer = stringLocalizer;
        _storeContextService = storeContextService;
        _unitOfWorkManager = unitOfWorkManager;
        _storeRepository = storeRepository;
        _valueRepository = valueRepository;
    }

    public override async Task<MiscOrderDto> CreateAsync(CreateUpdateMiscOrderDto input)
    {
        var currentStore = await _storeContextService.GetCurrentStoreAsync();
        if (currentStore is null)
            throw new UserFriendlyException(
                _stringLocalizer.GetString("Pos:MiscOrder:StoreNotFound").Value
            );

        var employee = await ValidateEmployeeAsync(input.EmployeeId, input.Pin);
        if (employee is null)
            throw new UserFriendlyException(
                _stringLocalizer.GetString("Pos:MiscOrder:InvalidEmployeeOrPin").Value
            );

        MiscOrderDto miscOrderDto;
        using (var unitOfWork = _unitOfWorkManager.Begin())
        {
            await CreateFinancialInvoiceAsync(input.Amount, input.Description);

            input.StoreId = currentStore.Id;
            miscOrderDto = await base.CreateAsync(input);
        }

        await _auditLogAppService.InsertAuditLogAsync(
            LogTypes.AuditLogType.Transaction,
            "Created Misc Order",
            nameof(MiscOrder),
            miscOrderDto.Id
        );
        return miscOrderDto;
    }

    [RemoteService(false)]
    public override Task<MiscOrderDto> UpdateAsync(Guid id, CreateUpdateMiscOrderDto input)
    {
        return base.UpdateAsync(id, input);
    }

    [RemoteService(false)]
    public override Task DeleteAsync(Guid id)
    {
        return base.DeleteAsync(id);
    }

    [RemoteService(false)]
    protected override Task DeleteByIdAsync(Guid id)
    {
        return base.DeleteByIdAsync(id);
    }

    private async Task<Employee?> ValidateEmployeeAsync(string employeeId, string pin)
    {
        var encryptedPin = _encryptionService.Encrypt(pin) ?? string.Empty;
        var queryableEmployee = await _employeeRepository.GetQueryableAsync();

        return await queryableEmployee
            .Where(e => e.EmployeeId == employeeId && e.Pin == encryptedPin)
            .FirstOrDefaultAsync();
    }

    private async Task<FinancialTransactionDto> CreateFinancialInvoiceAsync(
        decimal amount,
        string? description
    )
    {
        var financialInvoice = new CreateUpdateFinancialTransactionDto
        {
            TransactionType = TransactionType.Invoice,
            TransactionDate = _clock.Now,
            TotalAmount = amount,
            PaidAmount = amount,
            Note = description,
        };

        return await _financialTransactionService.CreateAsync(financialInvoice);
    }

    public override async Task<PagedResultDto<MiscOrderDto>> GetListAsync(GetMiscOrderListDto input)
    {
        var miscOrderQueryable = await Repository.GetQueryableAsync();
        var storeQueryable = await _storeRepository.GetQueryableAsync();
        var valueQueryable = await _valueRepository.GetQueryableAsync();
        var employeeQueryable = await _employeeRepository.GetQueryableAsync();

        if (input.FromDate.HasValue && input.ToDate.HasValue)
        {
            miscOrderQueryable = miscOrderQueryable.Where(e =>
                e.CreationTime.Date >= input.FromDate.Value.Date
                && e.CreationTime.Date <= input.ToDate.Value.Date
            );
        }
        if (input.Employees.Count > 0)
        {
            miscOrderQueryable = miscOrderQueryable.Where(e =>
                input.Employees.Contains(e.EmployeeId)
            );
        }
        if (input.Stores.Count > 0)
        {
            storeQueryable = storeQueryable.Where(e => input.Stores.Contains(e.Id));
        }
        if (input.MiscOrderType.HasValue)
        {
            miscOrderQueryable = miscOrderQueryable.Where(c =>
                c.OrderTypeId == input.MiscOrderType.Value
            );
        }
        if (input.ReasonId.HasValue)
        {
            miscOrderQueryable = miscOrderQueryable.Where(e => e.ReasonId == input.ReasonId);
        }

        var query =
            from miscOrder in miscOrderQueryable
            join employee in employeeQueryable on miscOrder.EmployeeId equals employee.EmployeeId
            join store in storeQueryable on miscOrder.StoreId equals store.Id
            join value in valueQueryable on miscOrder.ReasonId equals value.Id
            select new MiscOrderDto
            {
                Id = miscOrder.Id,
                EmployeeId = miscOrder.EmployeeId,
                EmployeeName = employee.DisplayName,
                StoreId = miscOrder.StoreId,
                StoreCode = store.StoreCode,
                StoreName = store.StoreName,
                OrderTypeId = miscOrder.OrderTypeId,
                Description = miscOrder.Description,
                ReasonId = miscOrder.ReasonId,
                ReasonName = value.Name,
                Amount = miscOrder.Amount,
                CreationTime = miscOrder.CreationTime,
            };

        var totalCount = await query.CountAsync();
        var items = await query
            .OrderBy(input.Sorting ?? $"{nameof(MiscOrderDto.CreationTime)} DESC")
            .Skip(input.SkipCount)
            .Take(input.MaxResultCount)
            .ToListAsync();

        return new PagedResultDto<MiscOrderDto>(totalCount, items);
    }
}
