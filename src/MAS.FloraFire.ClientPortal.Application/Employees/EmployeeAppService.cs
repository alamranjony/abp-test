using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Countries;
using MAS.FloraFire.ClientPortal.Defaults;
using MAS.FloraFire.ClientPortal.Identity;
using MAS.FloraFire.ClientPortal.Localization;
using MAS.FloraFire.ClientPortal.Logs;
using MAS.FloraFire.ClientPortal.Permissions;
using MAS.FloraFire.ClientPortal.PhoneDirectories;
using MAS.FloraFire.ClientPortal.Shared;
using MAS.FloraFire.ClientPortal.StateProvinces;
using MAS.FloraFire.ClientPortal.Stores;
using MAS.FloraFire.ClientPortal.Values;
using MAS.FloraFire.ClientPortal.ValueTypeSettings;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Data;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Identity;
using Volo.Abp.MultiTenancy;
using Volo.Abp.Security.Encryption;
using Volo.Abp.TenantManagement;

namespace MAS.FloraFire.ClientPortal.Employees;

public class EmployeeAppService
    : CrudAppService<
        Employee,
        EmployeeDto,
        Guid,
        FilterPagedAndSortedResultRequestDto,
        CreateUpdateEmployeeDto
    >,
        IEmployeeAppService
{
    #region Fields

    private readonly IRepository<Value> _valueRepository;
    private readonly IRepository<Store> _storeRepository;
    private readonly IRepository<PhoneDirectory> _phoneDirectoryRepository;
    private readonly IIdentityUserRepository _identityUserRepository;
    private readonly IPhoneDirectoryAppService _phoneDirectoryAppService;
    private readonly IStringEncryptionService _encryptionService;
    private readonly IValueTypeSettingAppService _valueTypeSettingAppService;
    private readonly IValueAppService _valueAppService;
    private readonly IdentityUserAppService _identityUserAppService;
    private readonly IdentityRoleAppService _identityRoleAppService;
    private readonly IDataFilter _dataFilter;
    private readonly ICountryAppService _countryAppService;
    private readonly IStateProvinceAppService _stateProvinceAppService;
    private readonly IStringLocalizer<ClientPortalResource> _stringLocalizer;
    private readonly IAuditLogAppService _auditLogAppService;
    private readonly ITenantRepository _tenantRepository;
    private readonly ICurrentTenant _currentTenant;
    private readonly IdentityUserManager _identityUserManager;
    private readonly IIdentityRoleRepository _roleRepository;
    protected readonly ILookupNormalizer _lookupNormalizer;

    #endregion

    #region Ctor

    public EmployeeAppService(
        IRepository<Employee, Guid> repository,
        IRepository<Value> valueRepository,
        IRepository<Store> storeRepository,
        IRepository<PhoneDirectory> phoneDirectoryRepository,
        IIdentityUserRepository identityUserRepository,
        IPhoneDirectoryAppService phoneDirectoryAppService,
        IStringEncryptionService encryptionService,
        IValueTypeSettingAppService valueTypeSettingAppService,
        IValueAppService valueAppService,
        IdentityUserAppService identityUserAppService,
        IdentityRoleAppService identityRoleAppService,
        IDataFilter dataFilter,
        ICountryAppService countryAppService,
        IStateProvinceAppService stateProvinceAppService,
        IStringLocalizer<ClientPortalResource> stringLocalizer,
        IAuditLogAppService auditLogAppService,
        ITenantRepository tenantRepository,
        ICurrentTenant currentTenant,
        IdentityUserManager identityUserManager,
        IIdentityRoleRepository identityRoleRepository,
        ILookupNormalizer lookupNormalizer
    )
        : base(repository)
    {
        GetPolicyName = ClientPortalPermissions.Employees.Default;
        GetListPolicyName = ClientPortalPermissions.Employees.Default;
        CreatePolicyName = ClientPortalPermissions.Employees.CreateAndEdit;
        UpdatePolicyName = ClientPortalPermissions.Employees.CreateAndEdit;
        DeletePolicyName = ClientPortalPermissions.Employees.Delete;
        _valueRepository = valueRepository;
        _storeRepository = storeRepository;
        _phoneDirectoryRepository = phoneDirectoryRepository;
        _identityUserRepository = identityUserRepository;
        _phoneDirectoryAppService = phoneDirectoryAppService;
        _encryptionService = encryptionService;
        _valueTypeSettingAppService = valueTypeSettingAppService;
        _valueAppService = valueAppService;
        _identityUserAppService = identityUserAppService;
        _identityRoleAppService = identityRoleAppService;
        _dataFilter = dataFilter;
        _countryAppService = countryAppService;
        _stateProvinceAppService = stateProvinceAppService;
        _stringLocalizer = stringLocalizer;
        _auditLogAppService = auditLogAppService;
        _tenantRepository = tenantRepository;
        _currentTenant = currentTenant;
        _identityUserManager = identityUserManager;
        _roleRepository = identityRoleRepository;
        _lookupNormalizer = lookupNormalizer;
    }

    #endregion

    #region Utilities

    private static string NormalizeSorting(string? sorting)
    {
        if (string.IsNullOrWhiteSpace(sorting))
        {
            return $"employee.{nameof(Employee.FirstName)}";
        }

        return sorting.ToLower() switch
        {
            var s when s.Contains("department") => sorting.Replace(
                "department",
                "dept.Name",
                StringComparison.OrdinalIgnoreCase
            ),
            var s when s.Contains("role") => sorting.Replace(
                "role",
                "role.Name",
                StringComparison.OrdinalIgnoreCase
            ),
            var s when s.Contains("status") => sorting.Replace(
                "status",
                "status.Name",
                StringComparison.OrdinalIgnoreCase
            ),
            var s when s.Contains("location") => sorting.Replace(
                "location",
                "store.StoreName",
                StringComparison.OrdinalIgnoreCase
            ),
            _ => $"employee.{sorting}",
        };
    }

    private async Task GetRolesAsync(List<EmployeeDto> employeeDtos)
    {
        foreach (var dto in employeeDtos)
        {
            var roleNames = await _identityUserRepository.GetRoleNamesAsync(dto.UserId);
            dto.Role = roleNames.Count > 0 ? string.Join(", ", roleNames) : string.Empty;
        }
    }

    private async Task GetCountryAsync(List<EmployeeDto> employeeDtos)
    {
        var countryIds = employeeDtos.Select(e => e.CountryId).Distinct().ToArray();
        var countries = (await _countryAppService.GetByIdsAsync(countryIds)).ToImmutableDictionary(
            e => e.Id,
            e => e.Name
        );
        foreach (var dto in employeeDtos)
        {
            if (!countries.TryGetValue(dto.CountryId, out var countryName))
            {
                continue;
            }

            dto.Country = countryName;
        }
    }

    private async Task GetStateAsync(List<EmployeeDto> employeeDtos)
    {
        var stateProvinceIds = employeeDtos.Select(e => e.StateProvinceId).Distinct().ToArray();
        var stateProvinces = (
            await _stateProvinceAppService.GetByIdsAsync(stateProvinceIds)
        ).ToImmutableDictionary(e => e.Id, e => e.Name);

        foreach (var dto in employeeDtos)
        {
            if (!stateProvinces.TryGetValue(dto.StateProvinceId, out var stateName))
            {
                continue;
            }

            dto.StateProvince = stateName;
        }
    }

    #endregion

    #region Methods

    public override async Task<PagedResultDto<EmployeeDto>> GetListAsync(
        FilterPagedAndSortedResultRequestDto input
    )
    {
        await CheckGetListPolicyAsync();

        var employeeQuery = await Repository.GetQueryableAsync();
        var valueQuery = await _valueRepository.GetQueryableAsync();
        var phoneDirectoryQuery = await _phoneDirectoryRepository.GetQueryableAsync();

        var query =
            from employee in employeeQuery
            join v in valueQuery on employee.DepartmentValueId equals v.Id into deptGroup
            from dept in deptGroup.DefaultIfEmpty()
            join s in valueQuery on employee.StatusValueId equals s.Id into statusGroup
            from status in statusGroup.DefaultIfEmpty()
            join cr in valueQuery
                on employee.ContactPersonRelationValueId equals cr.Id
                into relationGroup
            from relation in relationGroup.DefaultIfEmpty()
            join str in await _storeRepository.GetQueryableAsync()
                on employee.LocationId equals str.Id
                into storeGroup
            from store in storeGroup.DefaultIfEmpty()
            select new
            {
                employee,
                dept,
                status,
                relation,
                store,
            };

        if (!string.IsNullOrEmpty(input.Filter))
        {
            input.Filter = input.Filter.Trim();
            query = query.Where(x =>
                x.employee.EmployeeId.Contains(input.Filter)
                || x.employee.FirstName.Contains(input.Filter)
                || x.employee.LastName.Contains(input.Filter)
            );
        }

        var totalCount = await query.CountAsync();

        query = query
            .OrderBy(NormalizeSorting(input.Sorting))
            .PageBy(input.SkipCount, input.MaxResultCount)
            .AsNoTracking();

        var queryResult = await AsyncExecuter.ToListAsync(query);

        var employeeDtos = queryResult
            .Select(x =>
            {
                var phoneDirectory = phoneDirectoryQuery.FirstOrDefault(pd =>
                    pd.EntityId == x.employee.Id
                );
                var employeeDto = ObjectMapper.Map<Employee, EmployeeDto>(x.employee);
                employeeDto.Department = x.dept?.Name ?? string.Empty;
                employeeDto.Status = x.status?.Name ?? string.Empty;
                employeeDto.ContactPersonRelation = x.relation?.Name ?? string.Empty;
                employeeDto.StoreName = x.store?.StoreName ?? string.Empty;
                employeeDto.PhoneNumber = phoneDirectory?.PhoneNumber ?? string.Empty;

                return employeeDto;
            })
            .ToList();

        await GetRolesAsync(employeeDtos);
        await GetCountryAsync(employeeDtos);
        await GetStateAsync(employeeDtos);

        return new PagedResultDto<EmployeeDto>(totalCount, employeeDtos);
    }

    public override async Task DeleteAsync(Guid id)
    {
        await CheckDeletePolicyAsync();

        var employee = await Repository.FirstOrDefaultAsync(e => e.Id == id);

        if (employee == null)
        {
            throw new UserFriendlyException(_stringLocalizer["EmployeeNotFoundError"]);
        }

        await _identityUserAppService.DeleteAsync(employee.UserId);
        await _phoneDirectoryAppService.DeleteByEntityIdAsync(id);
        await base.DeleteAsync(id);

        await _auditLogAppService.InsertAuditLogAsync(
            LogTypes.AuditLogType.Employee,
            "Employee Deleted",
            employee.GetType().Name,
            employee.Id
        );
    }

    public override async Task<EmployeeDto> GetAsync(Guid id)
    {
        await CheckGetPolicyAsync();

        var employeeDto = await base.GetAsync(id);

        employeeDto.Password =
            _encryptionService.Decrypt(employeeDto.Password.Trim()) ?? string.Empty;
        employeeDto.Pin = _encryptionService.Decrypt(employeeDto.Pin) ?? string.Empty;

        var phoneDirectory = await _phoneDirectoryAppService.GetByEntityIdAsync(employeeDto.Id);

        if (phoneDirectory is not null)
        {
            employeeDto.PhoneNumberType = phoneDirectory.NumberType;
            employeeDto.PhoneNumber = phoneDirectory.PhoneNumber;
        }

        return employeeDto;
    }

    public override async Task<EmployeeDto> CreateAsync(CreateUpdateEmployeeDto input)
    {
        await CheckCreatePolicyAsync();

        var identityUserCreateDto = ObjectMapper.Map<
            CreateUpdateEmployeeDto,
            IdentityUserCreateDto
        >(input);
        identityUserCreateDto.IsActive = true;
        identityUserCreateDto.Email = identityUserCreateDto.Email.IsNullOrEmpty()
            ? IdentityConstant.DefaultEmailPlaceholder
            : identityUserCreateDto.Email;
        var identityUserDto = await _identityUserAppService.CreateAsync(identityUserCreateDto);

        var employee = ObjectMapper.Map<CreateUpdateEmployeeDto, Employee>(input);
        employee.UserId = identityUserDto.Id;
        employee.Password = _encryptionService.Encrypt(input.Password) ?? input.Password;
        employee.Pin = _encryptionService.Encrypt(input.Pin) ?? input.Pin;
        employee = await Repository.InsertAsync(employee, true);

        var role = await _identityRoleAppService.GetAsync(input.RoleValueId);
        if (role == null)
            throw new UserFriendlyException(_stringLocalizer["RoleDoesNotExistMessage"]);

        string[] roleNames = [role.Name];

        var identityUserUpdateRolesDto = new IdentityUserUpdateRolesDto { RoleNames = roleNames };

        await _identityUserAppService.UpdateRolesAsync(
            employee.User.Id,
            identityUserUpdateRolesDto
        );
        var phoneDirectoryDto = new CreateUpdatePhoneDirectoryDto
        {
            IsAcceptTextMessage = true,
            IsPrimary = true,
            EntityId = employee.Id,
            EntityName = nameof(Employee),
            NumberType = input.PhoneNumberType,
            PhoneNumber = input.PhoneNumber,
        };

        await _phoneDirectoryAppService.CreateAsync(phoneDirectoryDto);

        await _auditLogAppService.InsertAuditLogAsync(
            LogTypes.AuditLogType.Employee,
            "Employee Created",
            employee.GetType().Name,
            employee.Id
        );

        return ObjectMapper.Map<Employee, EmployeeDto>(employee);
    }

    public override async Task<EmployeeDto> UpdateAsync(Guid id, CreateUpdateEmployeeDto input)
    {
        await CheckUpdatePolicyAsync();

        var employeePhoneDirectoryDto = await _phoneDirectoryAppService.GetByEntityIdAsync(id);

        if (employeePhoneDirectoryDto is null)
        {
            var phoneDirectoryDto = new CreateUpdatePhoneDirectoryDto
            {
                IsAcceptTextMessage = true,
                IsPrimary = true,
                EntityId = id,
                EntityName = nameof(Employee),
                NumberType = input.PhoneNumberType,
                PhoneNumber = input.PhoneNumber,
            };

            await _phoneDirectoryAppService.CreateAsync(phoneDirectoryDto);
        }
        else if (
            employeePhoneDirectoryDto.NumberType != input.PhoneNumberType
            || employeePhoneDirectoryDto.PhoneNumber != input.PhoneNumber
        )
        {
            employeePhoneDirectoryDto.NumberType = input.PhoneNumberType;
            employeePhoneDirectoryDto.PhoneNumber = input.PhoneNumber;
            var phoneDirectoryDto = ObjectMapper.Map<
                PhoneDirectoryDto,
                CreateUpdatePhoneDirectoryDto
            >(employeePhoneDirectoryDto);
            await _phoneDirectoryAppService.UpdateAsync(
                employeePhoneDirectoryDto.Id,
                phoneDirectoryDto
            );
        }

        var employee =
            await GetEntityByIdAsync(id) ?? throw new EntityNotFoundException(typeof(Employee), id);

        var identityUserUpdateDto = ObjectMapper.Map<
            CreateUpdateEmployeeDto,
            IdentityUserUpdateDto
        >(input);

        identityUserUpdateDto.IsActive = true;
        identityUserUpdateDto.Email = identityUserUpdateDto.Email.IsNullOrEmpty()
            ? IdentityConstant.DefaultEmailPlaceholder
            : identityUserUpdateDto.Email;

        await _identityUserAppService.UpdateAsync(employee.UserId, identityUserUpdateDto);

        input.Password = _encryptionService.Encrypt(input.Password) ?? input.Password;
        input.Pin = _encryptionService.Encrypt(input.Pin) ?? input.Pin;

        var employeeDto = await base.UpdateAsync(id, input);

        await _auditLogAppService.InsertAuditLogAsync(
            LogTypes.AuditLogType.Employee,
            "Employee Updated",
            employee.GetType().Name,
            employee.Id
        );

        return employeeDto;
    }

    public async Task<bool> EmployeeIdExistsAsync(Guid id, string employeeId)
    {
        await CheckGetPolicyAsync();

        using (_dataFilter.Disable<ISoftDelete>())
        {
            await CheckGetPolicyAsync();

            return await Repository.AnyAsync(e => e.EmployeeId == employeeId && e.Id != id);
        }
    }

    public async Task<EmployeeValueTypeListDto> GetEmployeeValueTypeListAsync()
    {
        var employeeValueSettings =
            await _valueTypeSettingAppService.GetEmployeeValueTypeSettingAsync();
        var valueList = await _valueAppService.GetAllValuesAsync();
        var contactRelationList = valueList
            .Where(v => v.ValueTypeId == employeeValueSettings.ContactPersonRelation)
            .OrderBy(v => v.DisplayOrder)
            .ToList();
        var departmentList = valueList
            .Where(v => v.ValueTypeId == employeeValueSettings.Department)
            .OrderBy(v => v.DisplayOrder)
            .ToList();
        var roleList = valueList.Where(v => v.ValueTypeId == employeeValueSettings.Role).ToList();
        var statusList = valueList
            .Where(v => v.ValueTypeId == employeeValueSettings.Status)
            .OrderBy(v => v.DisplayOrder)
            .ToList();

        return new EmployeeValueTypeListDto
        {
            ContactRelationList = contactRelationList,
            PreselectedContactRelationId = contactRelationList
                .FirstOrDefault(cr => cr.IsPreSelect)
                ?.Id,
            DepartmentList = departmentList,
            PreselectedDepartmentId = departmentList.FirstOrDefault(d => d.IsPreSelect)?.Id,
            RoleList = roleList,
            PreselectedRoleId = roleList.FirstOrDefault(r => r.IsPreSelect)?.Id,
            StatusList = statusList,
            PreselectedStatusId = statusList.FirstOrDefault(s => s.IsPreSelect)?.Id,
        };
    }

    public async Task<ListResultDto<EmployeeLookupDto>> GetEmployeeLookupAsync()
    {
        var employeesQueryable = await Repository.GetQueryableAsync();
        var employees = await AsyncExecuter.ToListAsync(
            employeesQueryable.AsNoTracking().OrderBy(c => c.DisplayName)
        );

        return new ListResultDto<EmployeeLookupDto>(
            ObjectMapper.Map<List<Employee>, List<EmployeeLookupDto>>(employees.ToList())
        );
    }

    public async Task<bool> EmailExistsAsync(Guid id, string email)
    {
        await CheckGetPolicyAsync();

        using (_dataFilter.Disable<ISoftDelete>())
        {
            return await Repository.AnyAsync(e => e.Email == email && e.Id != id);
        }
    }

    public async Task<bool> UserNameExistsAsync(Guid id, string userName)
    {
        await CheckGetPolicyAsync();

        using (_dataFilter.Disable<ISoftDelete>())
        {
            return await Repository.AnyAsync(e => e.UserName == userName && e.Id != id);
        }
    }

    public async Task<EmployeeDto?> GetCurrentEmployeeAsync()
    {
        var employee = await Repository.FirstOrDefaultAsync(e => e.UserId == CurrentUser.Id);
        if (employee is null)
            throw new UserFriendlyException(_stringLocalizer["EmployeeNotFoundError"]);

        return ObjectMapper.Map<Employee, EmployeeDto>(employee);
    }

    [CustomAuthorize(
        ClientPortalPermissions.Employees.Default,
        ClientPortalPermissions.Orders.CreateAndEdit
    )]
    public async Task<bool> UserEligibilityForOpeningBalanceAsync(string employeeId, string pin)
    {
        if (string.IsNullOrEmpty(pin))
            throw new UserFriendlyException(_stringLocalizer["Pos:OpeningBalancePinRequired"]);

        var encryptedPin = _encryptionService.Encrypt(pin);

        if (await IsGenericUserAsync())
            return await Repository.AnyAsync(e =>
                e.EmployeeId == employeeId && e.Pin == encryptedPin
            );
        else
            return await Repository.AnyAsync(e =>
                e.EmployeeId == employeeId && e.Pin == encryptedPin && e.UserId == CurrentUser.Id
            );
    }

    public async Task<bool> IsGenericUserAsync()
    {
        var currentUserId = CurrentUser.Id;
        if (currentUserId is not null)
        {
            var userRoles = await _identityUserAppService.GetRolesAsync(currentUserId.Value);
            var isGeneric = userRoles.Items.Any(x =>
                x.Name.ToLower().Contains(EmployeeDefaults.EmployeeGenericRole)
            );
            return isGeneric;
        }

        return false;
    }

    public async Task<EmployeeDto?> GetEmployeeByEmployeeIdAsync(string employeeId)
    {
        var employee = await Repository.FirstOrDefaultAsync(x => x.EmployeeId == employeeId);

        return ObjectMapper.Map<Employee, EmployeeDto>(employee);
    }

    public async Task<List<EmployeeDto>> GetAllSalesEmployeeListAsync()
    {
        await CheckGetPolicyAsync();

        var employeesQueryable = await Repository.GetQueryableAsync();
        var employees = await AsyncExecuter.ToListAsync(
            employeesQueryable.AsNoTracking().OrderBy(c => c.DisplayName)
        );
        var appValues = await _valueAppService.GetAllValuesAsync();

        var salesDepartmentIds = appValues
            .Where(value => value.Name == "Sales")
            .Select(value => value.Id)
            .ToHashSet();

        var result = employees
            .Where(employee => salesDepartmentIds.Contains(employee.DepartmentValueId))
            .ToList();

        return ObjectMapper.Map<List<Employee>, List<EmployeeDto>>(result.ToList());
    }

    public async Task SyncAdminEmployeeAsync(string tenantName, EcomEmployeeDto employeeDto)
    {
        var tenant = await _tenantRepository.FindByNameAsync(tenantName);
        if (tenant is null)
            throw new Exception("Tenant is not found");

        using (_currentTenant.Change(tenant.Id))
        {
            var country = await _countryAppService.FromCountryCode(employeeDto.TwoLetterISOCode);
            var state = await _stateProvinceAppService.GetStateProvinceByAbbreviationAsync(
                employeeDto.Abbreviation,
                country.Id
            );

            var role = await _roleRepository.FindByNormalizedNameAsync(
                _lookupNormalizer.NormalizeName(EcomEmployeeDefaults.AdminUserAndRoleName)
            );
            if (role is null)
                return;

            var adminUser = await _identityUserManager.FindByNameAsync(
                EcomEmployeeDefaults.AdminUserAndRoleName
            );
            if (adminUser is null)
                return;

            var primaryStore = await _storeRepository.FirstOrDefaultAsync(s => s.IsPrimaryStore);
            if (primaryStore is null)
                return;

            var existingEmployee = await Repository.FirstOrDefaultAsync(e =>
                e.UserId == adminUser.Id
            );

            if (existingEmployee is not null)
                return;

            var employee = new Employee
            {
                UserId = adminUser.Id,
                FirstName = employeeDto.Name.Split(" ")[0],
                LastName = employeeDto.Name.Split(" ")[1],
                DisplayName = employeeDto.Name,
                Address1 = employeeDto.AddressLine1,
                Address2 = employeeDto.AddressLine2,
                City = employeeDto.City,
                Zipcode = employeeDto.Zip,
                StateProvinceId = state.Id,
                CountryId = country.Id,
                RoleValueId = role.Id,
                LocationId = primaryStore.Id,
                UserName = adminUser.UserName,
                Password = _encryptionService.Encrypt(employeeDto.Password) ?? employeeDto.Password,
                Pin =
                    _encryptionService.Encrypt(EcomEmployeeDefaults.Pin)
                    ?? EcomEmployeeDefaults.Pin,
                Email = employeeDto.Email,
                EmployeeId = EcomEmployeeDefaults.EmployeeId,
                ContactPersonName = string.Empty,
                ContactPersonPhone = string.Empty,
            };

            await Repository.InsertAsync(employee, autoSave: true);
        }
    }

    #endregion
}
