using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.CorporateSettings;
using MAS.FloraFire.ClientPortal.Countries;
using MAS.FloraFire.ClientPortal.Defaults;
using MAS.FloraFire.ClientPortal.EmailDirectories;
using MAS.FloraFire.ClientPortal.Employees;
using MAS.FloraFire.ClientPortal.Localization;
using MAS.FloraFire.ClientPortal.Logs;
using MAS.FloraFire.ClientPortal.Orders;
using MAS.FloraFire.ClientPortal.Permissions;
using MAS.FloraFire.ClientPortal.PhoneDirectories;
using MAS.FloraFire.ClientPortal.Recipients;
using MAS.FloraFire.ClientPortal.Services;
using MAS.FloraFire.ClientPortal.StateProvinces;
using MAS.FloraFire.ClientPortal.Stores;
using MAS.FloraFire.ClientPortal.Values;
using MAS.FloraFire.ClientPortal.ValueTypeSettings;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Domain.Repositories;

namespace MAS.FloraFire.ClientPortal.Customers;

public class CustomerAppService
    : CrudAppService<Customer, CustomerDto, Guid, GetCustomerListDto, CreateUpdateCustomerDto>,
        ICustomerAppService
{
    #region Fields

    private readonly IRepository<Store> _storeRepository;
    private readonly IRepository<Customer, Guid> _customerRepository;
    private readonly IRepository<Employee, Guid> _employeeRepository;
    private readonly ICustomerHouseAccountAppService _customerHouseAccountAppService;
    private readonly ICorporateSettingAppService _corporateSettingAppService;
    private readonly IRepository<EmailDirectory, Guid> _emailDirectoryRepository;
    private readonly IRepository<PhoneDirectory, Guid> _phoneDirectoryRepository;
    private readonly IValueTypeSettingAppService _valueTypeSettingAppService;
    private readonly IValueAppService _valueAppService;
    private readonly IAuditLogAppService _auditLogAppService;
    private readonly IStringLocalizer<ClientPortalResource> _stringLocalizer;
    private readonly ICountryAppService _countryAppService;
    private readonly IStateProvinceAppService _stateProvinceAppService;
    private readonly IRepository<Order, Guid> _orderRepository;
    private readonly IRepository<SubOrder, Guid> _subOrderRepository;
    private readonly IRepository<Recipient, Guid> _recipientRepository;
    private readonly IRepository<DeliveryDetail, Guid> _recipientDeliveryDetailsRepository;
    private readonly IRepository<Country, Guid> _countryRepository;
    private readonly IRepository<StateProvince, Guid> _stateProvinceRepository;
    private readonly IRepository<Value, Guid> _valueRepository;
    private readonly IRepository<CustomerHouseAccount, Guid> _customerHouseAccountRepository;
    private readonly IStoreContextService _storeContextService;

    #endregion

    #region Ctor

    public CustomerAppService(
        IRepository<Customer, Guid> customerRepository,
        IRepository<EmailDirectory, Guid> emailDirectoryRepository,
        IRepository<PhoneDirectory, Guid> phoneDirectoryRepository,
        IValueTypeSettingAppService valueTypeSettingAppService,
        IValueAppService valueAppService,
        IRepository<Store> storeRepository,
        IAuditLogAppService auditLogAppService,
        IStringLocalizer<ClientPortalResource> stringLocalizer,
        ICountryAppService countryAppService,
        IStateProvinceAppService stateProvinceAppService,
        IRepository<Employee, Guid> employeeRepository,
        IRepository<Order, Guid> orderRepository,
        IRepository<SubOrder, Guid> subOrderRepository,
        IRepository<Recipient, Guid> recipientRepository,
        IRepository<DeliveryDetail, Guid> recipientDeliveryDetailsRepository,
        IRepository<Country, Guid> countryRepository,
        IRepository<StateProvince, Guid> stateProvinceRepository,
        ICustomerHouseAccountAppService customerHouseAccountAppService,
        ICorporateSettingAppService corporateSettingAppService,
        IRepository<Value, Guid> valueRepository,
        IRepository<CustomerHouseAccount, Guid> customerHouseAccountRepository,
        IStoreContextService storeContextService
    )
        : base(customerRepository)
    {
        GetPolicyName = ClientPortalPermissions.Customers.Default;
        GetListPolicyName = ClientPortalPermissions.Customers.Default;
        DeletePolicyName = ClientPortalPermissions.Customers.Delete;

        _customerRepository = customerRepository;
        _emailDirectoryRepository = emailDirectoryRepository;
        _phoneDirectoryRepository = phoneDirectoryRepository;
        _valueTypeSettingAppService = valueTypeSettingAppService;
        _valueAppService = valueAppService;
        _storeRepository = storeRepository;
        _auditLogAppService = auditLogAppService;
        _stringLocalizer = stringLocalizer;
        _countryAppService = countryAppService;
        _stateProvinceAppService = stateProvinceAppService;
        _employeeRepository = employeeRepository;
        _orderRepository = orderRepository;
        _subOrderRepository = subOrderRepository;
        _recipientRepository = recipientRepository;
        _recipientDeliveryDetailsRepository = recipientDeliveryDetailsRepository;
        _countryRepository = countryRepository;
        _stateProvinceRepository = stateProvinceRepository;
        _customerHouseAccountAppService = customerHouseAccountAppService;
        _corporateSettingAppService = corporateSettingAppService;
        _valueRepository = valueRepository;
        _customerHouseAccountRepository = customerHouseAccountRepository;
        _storeContextService = storeContextService;
    }

    #endregion

    #region Utilities

    private Guid? GetPreselectedValueId(IEnumerable<ValueDto> items)
    {
        return items.FirstOrDefault(v => v.IsPreSelect)?.Id ?? null;
    }

    private static string NormalizeSorting(string sorting)
    {
        if (sorting.IsNullOrEmpty())
        {
            return $"Customer.{nameof(Customer.Name)}";
        }

        return $"Customer.{sorting}";
    }

    #endregion

    #region Methods

    [CustomAuthorize(
        ClientPortalPermissions.Customers.Default,
        ClientPortalPermissions.Orders.CreateAndEdit
    )]
    public override async Task<CustomerDto> GetAsync(Guid id)
    {
        var customerQuery = await Repository.GetQueryableAsync();
        var queryResult = await AsyncExecuter.FirstOrDefaultAsync(
            customerQuery.Where(x => x.Id == id)
        );

        if (queryResult == null)
        {
            throw new EntityNotFoundException(typeof(Customer), id);
        }

        var emailDirectories = await _emailDirectoryRepository.GetListAsync(x =>
            x.EntityName == nameof(Customer) && x.EntityId == id
        );

        var phoneDirectories = await _phoneDirectoryRepository.GetListAsync(x =>
            x.EntityName == nameof(Customer) && x.EntityId == id
        );

        var customerDto = ObjectMapper.Map<Customer, CustomerDto>(queryResult);

        customerDto.EmailDirectories = ObjectMapper.Map<
            List<EmailDirectory>,
            List<EmailDirectoryDto>
        >(emailDirectories);

        customerDto.PhoneDirectories = ObjectMapper.Map<
            List<PhoneDirectory>,
            List<PhoneDirectoryDto>
        >(phoneDirectories);

        customerDto.Country = (await _countryAppService.GetAsync(queryResult.CountryId)).Name;
        customerDto.StateProvince = (
            await _stateProvinceAppService.GetAsync(queryResult.StateProvinceId)
        ).Name;

        var values = await _valueAppService.GetAllValuesAsync();
        customerDto.Store =
            (await _storeRepository.GetAsync(x => x.Id == customerDto.StoreId))?.StoreName
            ?? string.Empty;

        if (customerDto.AcctManagerValueId is not null)
        {
            var employeeQuery = await _employeeRepository.GetQueryableAsync();
            customerDto.AcctManagerValue =
                (
                    await employeeQuery
                        .Where(x => x.Id == customerDto.AcctManagerValueId)
                        .Select(x => x.DisplayName)
                        .FirstOrDefaultAsync()
                ) ?? string.Empty;
        }

        if (values != null && values.Count > 0)
        {
            customerDto.Status =
                values.Find(v => v.Id == customerDto.StatusValueId)?.Name ?? string.Empty;

            customerDto.AcctClassValue =
                values.Find(v => v.Id == customerDto.AcctClassValueId)?.Name ?? string.Empty;

            customerDto.InvoicePaymentSchedulerValue =
                values.Find(v => v.Id == customerDto.InvoicePaymentSchedulerValueId)?.Name
                ?? string.Empty;

            customerDto.ARStatementInvoiceTypeValue =
                values.Find(v => v.Id == customerDto.ARStatementInvoiceTypeValueId)?.Name
                ?? string.Empty;

            customerDto.ReferredByValue =
                values.Find(v => v.Id == customerDto.ReferredByValueId)?.Name ?? string.Empty;

            customerDto.TermValue =
                values.Find(v => v.Id == customerDto.TermValueId)?.Name ?? string.Empty;

            if (customerDto.PriceSheetCodeValueId.HasValue)
                customerDto.PriceSheetCodeValue =
                    values.Find(v => v.Id == customerDto.PriceSheetCodeValueId)?.Name
                    ?? string.Empty;
        }

        return customerDto;
    }

    [CustomAuthorize(
        ClientPortalPermissions.Customers.Default,
        ClientPortalPermissions.Customers.View,
        ClientPortalPermissions.Orders.CreateAndEdit
    )]
    public override async Task<PagedResultDto<CustomerDto>> GetListAsync(GetCustomerListDto input)
    {
        var query =
            from customer in await Repository.GetQueryableAsync()
            join country in await _countryRepository.GetQueryableAsync()
                on customer.CountryId equals country.Id
            join stateProvince in await _stateProvinceRepository.GetQueryableAsync()
                on customer.StateProvinceId equals stateProvince.Id
            join acctClassValue in await _valueRepository.GetQueryableAsync()
                on customer.AcctClassValueId equals acctClassValue.Id
            join invoice in await _valueRepository.GetQueryableAsync()
                on customer.InvoicePaymentSchedulerValueId equals invoice.Id
            join status in await _valueRepository.GetQueryableAsync()
                on customer.StatusValueId equals status.Id
            join manager in await _valueRepository.GetQueryableAsync()
                on customer.AcctManagerValueId equals manager.Id
                into managerGroup
            from manager in managerGroup.DefaultIfEmpty()
            join arStateMent in await _valueRepository.GetQueryableAsync()
                on customer.ARStatementInvoiceTypeValueId equals arStateMent.Id
                into arStateMentGroup
            from arStateMent in arStateMentGroup.DefaultIfEmpty()
            join referenceBy in await _valueRepository.GetQueryableAsync()
                on customer.ReferredByValueId equals referenceBy.Id
                into referenceByGroup
            from referenceBy in referenceByGroup.DefaultIfEmpty()
            join store in await _storeRepository.GetQueryableAsync()
                on customer.StoreId equals store.Id
                into storeGroup
            from store in storeGroup.DefaultIfEmpty()
            join paymentTerm in await _valueRepository.GetQueryableAsync()
                on customer.TermValueId equals paymentTerm.Id
                into paymentTermGroup
            from paymentTerm in paymentTermGroup.DefaultIfEmpty()
            join priceSheet in await _valueRepository.GetQueryableAsync()
                on customer.PriceSheetCodeValueId equals priceSheet.Id
                into priceSheetGroup
            from priceSheet in priceSheetGroup.DefaultIfEmpty()
            select new
            {
                CountryName = country.Name,
                StateProvinceName = stateProvince.Name,
                AcctClassValue = acctClassValue != null ? acctClassValue.Name : null,
                PriceSheetName = priceSheet != null ? priceSheet.Name : null,
                PaymentTermName = paymentTerm != null ? paymentTerm.Name : null,
                StoreName = store != null ? store.StoreName : null,
                ReferredByName = referenceBy != null ? referenceBy.Name : null,
                ARStatementName = arStateMent != null ? arStateMent.Name : null,
                ManagerName = manager != null ? manager.Name : null,
                InvoiceName = invoice.Name,
                Customer = customer,
                StatusValue = status.Name,
            };

        var phoneDirectoryQuery = await _phoneDirectoryRepository.GetQueryableAsync();
        var emailDirectoryQuery = await _emailDirectoryRepository.GetQueryableAsync();

        if (!string.IsNullOrEmpty(input.Filter))
        {
            input.Filter = input.Filter.Trim();
            int customerId;
            query = query.Where(e =>
                (int.TryParse(input.Filter, out customerId) && e.Customer.CustomerId == customerId)
                || e.Customer.Name.Contains(input.Filter)
                || e.Customer.Zip.Contains(input.Filter)
                || phoneDirectoryQuery.Any(p =>
                    p.EntityId == e.Customer.Id && p.PhoneNumber.Contains(input.Filter)
                )
            );
        }

        if (
            input.OrderType.HasValue
            && (input.OrderType == OrderType.PO || input.OrderType == OrderType.DO)
        )
        {
            var corporateSettings = await _corporateSettingAppService.GetCorporateSettingAsync();
            if (
                corporateSettings?.CorporateCustomers is null
                || corporateSettings.CorporateCustomers.Count <= 0
            )
                return new PagedResultDto<CustomerDto>(0, []);

            query = query.Where(c => corporateSettings.CorporateCustomers.Contains(c.Customer.Id));
        }

        var totalCount = await query.CountAsync();

        query = query
            .OrderBy(NormalizeSorting(input.Sorting))
            .PageBy(input.SkipCount, input.MaxResultCount);

        var customerWithDetails = await query.AsNoTracking().ToListAsync();
        var customerIds = customerWithDetails.Select(e => e.Customer.Id).ToArray();

        var phoneDirectories = await phoneDirectoryQuery
            .Where(e =>
                e.EntityName == nameof(Customer) && customerIds.Contains(e.EntityId ?? Guid.Empty)
            )
            .AsNoTracking()
            .ToListAsync();
        var phoneDirectoryLookup = phoneDirectories
            .GroupBy(e => e.EntityId)
            .ToImmutableDictionary(e => e.Key!.Value, e => e.Select(f => f).ToList());
        var emailDirectories = await emailDirectoryQuery
            .Where(e =>
                e.EntityName == nameof(Customer) && customerIds.Contains(e.EntityId ?? Guid.Empty)
            )
            .AsNoTracking()
            .ToListAsync();
        var emailDirectoryLookup = emailDirectories
            .GroupBy(e => e.EntityId)
            .ToImmutableDictionary(e => e.Key!.Value, e => e.Select(f => f).ToList());

        var customerDtos = customerWithDetails
            .Select(customerDetail =>
            {
                var customer = customerDetail.Customer;
                var customerDto = ObjectMapper.Map<Customer, CustomerDto>(customer);

                _ = phoneDirectoryLookup.TryGetValue(customer.Id, out var phoneDirs);
                _ = emailDirectoryLookup.TryGetValue(customer.Id, out var emailDirs);

                customerDto.PhoneDirectories = ObjectMapper.Map<
                    List<PhoneDirectory>,
                    List<PhoneDirectoryDto>
                >(phoneDirs ?? []);

                customerDto.EmailDirectories = ObjectMapper.Map<
                    List<EmailDirectory>,
                    List<EmailDirectoryDto>
                >(emailDirs ?? []);

                customerDto.Country = customerDetail.CountryName;
                customerDto.StateProvince = customerDetail.StateProvinceName;
                customerDto.AcctClassValue = customerDetail.AcctClassValue;
                customerDto.Store = customerDetail.StoreName;
                customerDto.ReferredByValue = customerDetail.ReferredByName;
                customerDto.ARStatementInvoiceTypeValue = customerDetail.ARStatementName;
                customerDto.AcctManagerValue = customerDetail.ManagerName;
                customerDto.InvoicePaymentSchedulerValue = customerDetail.InvoiceName;
                customerDto.TermValue = customerDetail.PaymentTermName;
                customerDto.PriceSheetCodeValue = customerDetail.PriceSheetName;
                customerDto.Status = customerDetail.StatusValue;

                return customerDto;
            })
            .ToList();

        //Get the total count with another query

        return new PagedResultDto<CustomerDto>(totalCount, customerDtos);
    }

    [CustomAuthorize(
        ClientPortalPermissions.Customers.Default,
        ClientPortalPermissions.Orders.CreateAndEdit
    )]
    public async Task<CustomerDto> GetCustomerDtoValuesAsync()
    {
        var customerDto = new CustomerDto();

        var customerValueTypeSettings =
            await _valueTypeSettingAppService.GetCustomerValueTypeSettingAsync();
        if (customerValueTypeSettings != null)
        {
            customerDto.AvailableStatuses = await _valueAppService.GetValuesByValueTypeIdAsync(
                customerValueTypeSettings.Status
            );
            customerDto.AvailableAcctClasses = await _valueAppService.GetValuesByValueTypeIdAsync(
                customerValueTypeSettings.AcctClass
            );
            customerDto.AvailableAcctManagers = await _valueAppService.GetValuesByValueTypeIdAsync(
                customerValueTypeSettings.AcctManager
            );
            customerDto.AvailableInvoicePaymentSchedule =
                await _valueAppService.GetValuesByValueTypeIdAsync(
                    customerValueTypeSettings.InvoicePaymentSchedule
                );
            customerDto.AvailableARStatementInvoiceTypes =
                await _valueAppService.GetValuesByValueTypeIdAsync(
                    customerValueTypeSettings.ARStatementInvoiceType
                );
            customerDto.AvailablePriceSheetCodes =
                await _valueAppService.GetValuesByValueTypeIdAsync(
                    customerValueTypeSettings.PriceSheetCode
                );
            customerDto.AvailableReferredBy = await _valueAppService.GetValuesByValueTypeIdAsync(
                customerValueTypeSettings.ReferredBy
            );

            // setting default value
            customerDto.StatusValueId = GetPreselectedValueId(customerDto.AvailableStatuses);
            customerDto.AcctClassValueId = GetPreselectedValueId(customerDto.AvailableAcctClasses);
            customerDto.AcctManagerValueId = GetPreselectedValueId(
                customerDto.AvailableAcctManagers
            );
            customerDto.InvoicePaymentSchedulerValueId = GetPreselectedValueId(
                customerDto.AvailableInvoicePaymentSchedule
            );
            customerDto.TermValueId = GetPreselectedValueId(customerDto.AvailableTerms);
            customerDto.ARStatementInvoiceTypeValueId = GetPreselectedValueId(
                customerDto.AvailableARStatementInvoiceTypes
            );
            customerDto.PriceSheetCodeValueId = GetPreselectedValueId(
                customerDto.AvailablePriceSheetCodes
            );
            customerDto.ReferredByValueId = GetPreselectedValueId(customerDto.AvailableReferredBy);
        }

        var stores = await (await _storeRepository.GetQueryableAsync()).ToListAsync();
        customerDto.AvailableStores = stores
            .Select(x => ObjectMapper.Map<Store, StoreLookupDto>(x))
            .ToList();

        return customerDto;
    }

    public async Task<bool> IsCustomerExistAsync(int customerId)
    {
        return await (await _customerRepository.GetQueryableAsync())
            .AsNoTracking()
            .IgnoreQueryFilters()
            .AnyAsync(e => e.CustomerId == customerId);
    }

    public async Task<string> GetNextCustomerIdAsync()
    {
        var query = await _customerRepository.GetQueryableAsync();
        var customerIds = await query
            .AsNoTracking()
            .IgnoreQueryFilters()
            .Select(e => e.CustomerId)
            .OrderBy(e => e)
            .ToListAsync();

        var minCustomerId = 1;
        foreach (var customerId in customerIds)
        {
            if (customerId == 0)
                continue;

            if (customerId != minCustomerId)
            {
                return minCustomerId
                    .ToString()
                    .PadLeft(CustomerDefaults.CustomerIdLength, CustomerDefaults.PaddingChar);
            }

            minCustomerId++;
        }

        return customerIds.Count == 0
            ? "1".PadLeft(CustomerDefaults.CustomerIdLength, CustomerDefaults.PaddingChar)
            : (customerIds[^1] + 1)
                .ToString()
                .PadLeft(CustomerDefaults.CustomerIdLength, CustomerDefaults.PaddingChar);
    }

    [Authorize(ClientPortalPermissions.Customers.CreateAndEdit)]
    public override async Task<CustomerDto> CreateAsync(CreateUpdateCustomerDto input)
    {
        var customerId = input.CustomerId;
        var query = await _customerRepository.GetQueryableAsync();
        var customer = await query.FirstOrDefaultAsync(e => e.CustomerId == customerId);
        if (customer != null)
        {
            throw new UserFriendlyException(_stringLocalizer["Customer:CustomerIdExistException"]);
        }

        if (input.TaxExempt && string.IsNullOrEmpty(input.TaxCertificate?.Trim()))
        {
            throw new UserFriendlyException(
                _stringLocalizer["Customer:TaxCertificateNotFoundException"]
            );
        }

        var customerDto = await base.CreateAsync(input);

        if (customerDto.CustomerAccountType == CustomerAccountType.House)
        {
            await _customerHouseAccountAppService.CreateAsync(
                new CreateUpdateCustomerHouseAccountDto { CustomerId = customerDto.Id }
            );
        }

        if (input.PhoneDirectoryDtos.Count > 0)
        {
            customerDto.PhoneDirectories = await AddCustomerPhoneDirectories(
                input.PhoneDirectoryDtos,
                customerDto.Id
            );
        }

        if (input.EmailDirectoryDtos.Count > 0)
        {
            customerDto.EmailDirectories = await AddCustomerEmailDirectories(
                input.EmailDirectoryDtos,
                customerDto.Id
            );
        }

        await _auditLogAppService.InsertAuditLogAsync(
            LogTypes.AuditLogType.Customer,
            "Customer Created",
            "Customer",
            customerDto.Id
        );

        return customerDto;
    }

    private async Task<List<EmailDirectoryDto>> AddCustomerEmailDirectories(
        List<CreateUpdateEmailDirectoryDto> emailDirectoryDtos,
        Guid customerId
    )
    {
        var emailDirectories = emailDirectoryDtos
            .Select(x => new EmailDirectory
            {
                EntityId = customerId,
                EntityName = nameof(Customer),
                Email = x.Email,
                IsPrimary = x.IsPrimary,
                OptOutForMarketing = false,
                OptForDirectMarketing = false,
            })
            .ToList();

        await _emailDirectoryRepository.InsertManyAsync(emailDirectories, true);
        return ObjectMapper.Map<List<EmailDirectory>, List<EmailDirectoryDto>>(emailDirectories);
    }

    private async Task<List<PhoneDirectoryDto>> AddCustomerPhoneDirectories(
        List<CreateUpdatePhoneDirectoryDto> phoneDirectoryDtos,
        Guid customerId
    )
    {
        var phoneDirectories = phoneDirectoryDtos
            .Select(x => new PhoneDirectory
            {
                IsAcceptTextMessage = true,
                IsPrimary = x.IsPrimary,
                EntityId = customerId,
                EntityName = nameof(Customer),
                NumberType = x.NumberType,
                PhoneNumber = x.PhoneNumber,
            })
            .ToList();

        await _phoneDirectoryRepository.InsertManyAsync(phoneDirectories, true);

        return ObjectMapper.Map<List<PhoneDirectory>, List<PhoneDirectoryDto>>(phoneDirectories);
    }

    [Authorize(ClientPortalPermissions.Customers.CreateAndEdit)]
    public override async Task<CustomerDto> UpdateAsync(Guid id, CreateUpdateCustomerDto input)
    {
        var isCustomerExist = await _customerRepository.AnyAsync(e =>
            e.Id != id && e.CustomerId == input.CustomerId
        );
        if (isCustomerExist)
        {
            throw new UserFriendlyException(_stringLocalizer["Customer:CustomerIdExistException"]);
        }

        if (input.TaxExempt && string.IsNullOrEmpty(input.TaxCertificate?.Trim()))
        {
            throw new UserFriendlyException(
                _stringLocalizer["Customer:TaxCertificateNotFoundException"]
            );
        }

        var customerDto = await base.UpdateAsync(id, input);

        if (customerDto.CustomerAccountType == CustomerAccountType.House)
        {
            var customerHouseAccountDto =
                await _customerHouseAccountAppService.GetCustomerHouseAccountByCustomerIdAsync(
                    customerDto.Id
                );
            if (customerHouseAccountDto is null)
            {
                await _customerHouseAccountAppService.CreateAsync(
                    new CreateUpdateCustomerHouseAccountDto { CustomerId = customerDto.Id }
                );
            }
        }

        await _auditLogAppService.InsertAuditLogAsync(
            LogTypes.AuditLogType.Customer,
            "Customer Updated",
            "Customer",
            customerDto.Id
        );

        return customerDto;
    }

    [Authorize(ClientPortalPermissions.Orders.CreateAndEdit)]
    public async Task<CustomerDto> CreateCustomerFromPOSAsync(CreateUpdateCustomerDto input)
    {
        input.CustomerId = Convert.ToInt32(await GetNextCustomerIdAsync());
        var currentStore =
            await _storeContextService.GetCurrentStoreAsync()
            ?? throw new UserFriendlyException(_stringLocalizer["Store:StoreNotFoundException"]);
        input.StoreId = currentStore.Id;

        var customerDto = await base.CreateAsync(input);
        if (customerDto is null)
            throw new UserFriendlyException(_stringLocalizer["Customer:CustomerCreationException"]);

        if (input.TaxExempt && string.IsNullOrEmpty(input.TaxCertificate?.Trim()))
        {
            throw new UserFriendlyException(
                _stringLocalizer["Customer:TaxCertificateNotFoundException"]
            );
        }

        await _auditLogAppService.InsertAuditLogAsync(
            LogTypes.AuditLogType.Customer,
            "Customer Created",
            "Customer",
            customerDto.Id
        );

        var phoneDirectories = input
            .PhoneDirectoryDtos.Select(x => new PhoneDirectory
            {
                IsAcceptTextMessage = true,
                IsPrimary = x.IsPrimary,
                EntityId = customerDto.Id,
                EntityName = nameof(Customer),
                NumberType = x.NumberType,
                PhoneNumber = x.PhoneNumber,
            })
            .ToList();

        var emailDirectories = input
            .EmailDirectoryDtos.Select(x => new EmailDirectory
            {
                EntityId = customerDto.Id,
                EntityName = nameof(Customer),
                Email = x.Email,
                IsPrimary = x.IsPrimary,
                OptOutForMarketing = false,
                OptForDirectMarketing = false,
            })
            .ToList();

        await _phoneDirectoryRepository.InsertManyAsync(phoneDirectories, true);
        await _emailDirectoryRepository.InsertManyAsync(emailDirectories, true);

        customerDto.EmailDirectories = ObjectMapper.Map<
            List<EmailDirectory>,
            List<EmailDirectoryDto>
        >(emailDirectories);
        customerDto.PhoneDirectories = ObjectMapper.Map<
            List<PhoneDirectory>,
            List<PhoneDirectoryDto>
        >(phoneDirectories);

        customerDto.Country = (await _countryAppService.GetAsync(customerDto.CountryId)).Name;
        customerDto.StateProvince = (
            await _stateProvinceAppService.GetAsync(customerDto.StateProvinceId)
        ).Name;

        return customerDto;
    }

    [Authorize(ClientPortalPermissions.Orders.CreateAndEdit)]
    public async Task<CustomerDto> UpdateCustomerFromPOSAsync(
        Guid id,
        CreateUpdateCustomerDto input
    )
    {
        var customer = await _customerRepository.FindAsync(e => e.Id == id);
        if (customer is null)
            throw new UserFriendlyException(_stringLocalizer["Customer:CustomerNotFoundException"]);

        if (input.TaxExempt && string.IsNullOrEmpty(input.TaxCertificate?.Trim()))
        {
            throw new UserFriendlyException(
                _stringLocalizer["Customer:TaxCertificateNotFoundException"]
            );
        }

        input.CustomerId = customer.CustomerId;
        var customerDto = await base.UpdateAsync(id, input);

        await _phoneDirectoryRepository.DeleteAsync(x => x.EntityId == customerDto.Id);
        await _emailDirectoryRepository.DeleteAsync(x => x.EntityId == customerDto.Id);

        var phoneDirectories = input
            .PhoneDirectoryDtos.Select(x => new PhoneDirectory
            {
                IsAcceptTextMessage = true,
                IsPrimary = x.IsPrimary,
                EntityId = customerDto.Id,
                EntityName = nameof(Customer),
                NumberType = x.NumberType,
                PhoneNumber = x.PhoneNumber,
            })
            .ToList();

        var emailDirectories = input
            .EmailDirectoryDtos.Select(x => new EmailDirectory
            {
                EntityId = customerDto.Id,
                EntityName = nameof(Customer),
                Email = x.Email,
                IsPrimary = x.IsPrimary,
                OptOutForMarketing = false,
                OptForDirectMarketing = false,
            })
            .ToList();

        await _phoneDirectoryRepository.InsertManyAsync(phoneDirectories, true);
        await _emailDirectoryRepository.InsertManyAsync(emailDirectories, true);

        customerDto.EmailDirectories = ObjectMapper.Map<
            List<EmailDirectory>,
            List<EmailDirectoryDto>
        >(emailDirectories);
        customerDto.PhoneDirectories = ObjectMapper.Map<
            List<PhoneDirectory>,
            List<PhoneDirectoryDto>
        >(phoneDirectories);

        customerDto.Country = (await _countryAppService.GetAsync(customerDto.CountryId)).Name;
        customerDto.StateProvince = (
            await _stateProvinceAppService.GetAsync(customerDto.StateProvinceId)
        ).Name;

        await _auditLogAppService.InsertAuditLogAsync(
            LogTypes.AuditLogType.Customer,
            "Customer Updated",
            "Customer",
            customerDto.Id
        );

        return customerDto;
    }

    [Authorize(ClientPortalPermissions.Customers.Delete)]
    public override async Task DeleteAsync(Guid id)
    {
        await CheckDeletePolicyAsync();

        var customer = await Repository.FirstOrDefaultAsync(e => e.Id == id);

        if (customer is null)
        {
            throw new UserFriendlyException(_stringLocalizer["Customer:CustomerNotFoundException"]);
        }

        var customerHouseAccountDto =
            await _customerHouseAccountAppService.GetCustomerHouseAccountByCustomerIdAsync(
                customer.Id
            );
        if (customerHouseAccountDto is not null)
        {
            await _customerHouseAccountAppService.DeleteAsync(customerHouseAccountDto.Id);
        }

        await base.DeleteAsync(id);

        await _auditLogAppService.InsertAuditLogAsync(
            LogTypes.AuditLogType.Customer,
            "Customer Deleted",
            "Customer",
            customer.Id
        );
    }

    [CustomAuthorize(
        ClientPortalPermissions.Customers.OrderHistory,
        ClientPortalPermissions.Orders.CreateAndEdit
    )]
    public async Task<List<CustomerSubOrderOrderHistoryDto>> GetCustomerOrderHistoryDetails(
        Guid customerId
    )
    {
        var query =
            from order in await _orderRepository.GetQueryableAsync()
            join subOrder in await _subOrderRepository.GetQueryableAsync()
                on order.Id equals subOrder.OrderId
            join recipient in await _recipientRepository.GetQueryableAsync()
                on subOrder.RecipientId equals recipient.Id
                into recipientGroup
            from recipient in recipientGroup.DefaultIfEmpty()
            join deliveryDetails in await _recipientDeliveryDetailsRepository.GetQueryableAsync()
                on recipient.Id equals deliveryDetails.RecipientId
                into deliveryDetailsGroup
            from deliveryDetails in deliveryDetailsGroup.DefaultIfEmpty()
            join country in await _countryRepository.GetQueryableAsync()
                on recipient.CountryId equals country.Id
                into countryGroup
            from country in countryGroup.DefaultIfEmpty()
            join stateProvince in await _stateProvinceRepository.GetQueryableAsync()
                on recipient.StateProvinceId equals stateProvince.Id
                into stateProvinceGroup
            from stateProvince in stateProvinceGroup.DefaultIfEmpty()
            where order.CustomerId == customerId
            orderby order.CreationTime descending
            select new CustomerSubOrderOrderHistoryDto
            {
                OrderId = order.Id,
                SubOrderId = subOrder.Id,
                DeliveryDate = deliveryDetails != null ? deliveryDetails.DeliveryToDate : null,
                OrderType = order.OrderType,
                DeliveryLocation =
                    recipient != null
                        ? $"{recipient.Address1}, {recipient.City}, {recipient.ZipCode}, {stateProvince.Name}, {country.Name}"
                        : null,
                Recipient = $"{recipient.FirstName} {recipient.LastName}",
                OrderDetails = subOrder.OrderDetails,
                OrderStatus = order.OrderStatus,
                DeliveryType = deliveryDetails != null ? deliveryDetails.DeliveryType : null,
                DeliveryStatus = subOrder.DeliveryStatus,
                DeliveredDate = null, //TODO : Will be added when we will work on the app
                OrderNumber = order.OrderNumber,
            };

        var customerSubOrderHistoryList = await query.ToListAsync();

        return customerSubOrderHistoryList;
    }

    public async Task<List<CustomerDto>> FetchCustomerDtosAsync()
    {
        return await (await Repository.GetQueryableAsync())
            .AsNoTracking()
            .Select(c => new CustomerDto
            {
                Id = c.Id,
                Name = c.Name,
                Address1 = c.Address1,
            })
            .OrderBy(c => c.Name)
            .ToListAsync();
    }

    public async Task<List<CustomerDto>> GetHouseAccountCustomersAsync()
    {
        return await (await Repository.GetQueryableAsync())
            .AsNoTracking()
            .Where(c => c.CustomerAccountType == CustomerAccountType.House)
            .OrderBy(c => c.Name)
            .Select(c => new CustomerDto
            {
                Id = c.Id,
                Name = c.Name,
                Address1 = c.Address1,
            })
            .ToListAsync();
    }

    private void ValidateCustomers(ImportCustomerDto[] customers)
    {
        for (int i = 0; i < customers.Length; i++)
        {
            var customer = customers[i];
            customer.IsValidated = IsCustomerValid(customer, i + 2);
        }
    }

    private bool IsCustomerValid(ImportCustomerDto customer, int rowIndex)
    {
        var requiredFields = new List<(string FieldValue, string FieldName)>
        {
            (customer.CustomerId, "CustomerId"),
            (customer.Name, "Name"),
            (customer.Address1, "Address1"),
            (customer.City, "City"),
            (customer.Zip, "Zip"),
            (customer.StateProvince.ToString(), "StateProvince"),
            (customer.StatusValue.ToString(), "StatusValue"),
            (customer.AcctClassValue.ToString(), "AcctClassValue"),
            (customer.StoreId.ToString(), "StoreId"),
            (customer.InvoicePaymentSchedulerValue.ToString(), "InvoicePaymentSchedulerValue"),
        };

        foreach (var (fieldValue, fieldName) in requiredFields)
        {
            if (string.IsNullOrWhiteSpace(fieldValue) || fieldValue == Guid.Empty.ToString())
            {
                customer.ErrorMessages.Add($"Row {rowIndex}: {fieldName} is required.");
            }
        }

        return !customer.ErrorMessages.Any();
    }

    private async Task<(List<Customer>, List<ImportCustomerDto>)> ConvertCustomerImportDtoToList(
        ImportCustomerDto[] importCustomerDtoList
    )
    {
        var customers = new List<Customer>();
        var validCustomerDtos = new List<ImportCustomerDto>();

        var values = await _valueAppService.GetAllValuesAsync();
        var customerValueTypeSettings =
            await _valueTypeSettingAppService.GetCustomerValueTypeSettingAsync();
        var stores = await _storeRepository.GetListAsync();
        var stateProvinces = await _stateProvinceRepository.GetListAsync();
        var countries = await _countryRepository.GetListAsync();

        var query = await _customerRepository.GetQueryableAsync();
        var customerIds = await query
            .AsNoTracking()
            .IgnoreQueryFilters()
            .Select(e => e.CustomerId)
            .OrderBy(e => e)
            .ToListAsync();

        int nextCustomerId = customerIds.Count > 0 ? customerIds.Max() + 1 : 1;
        HashSet<int> generatedCustomerIds = new HashSet<int>();

        var corporateSettings = await _corporateSettingAppService.GetCorporateSettingAsync();
        Guid defaultCorporateCountryId = Guid.Empty;
        if (corporateSettings != null && corporateSettings.CountryId.HasValue)
        {
            defaultCorporateCountryId = corporateSettings.CountryId.Value;
        }

        for (int i = 0; i < importCustomerDtoList.Length; i++)
        {
            var importCustomerDto = importCustomerDtoList[i];

            if (importCustomerDto.IsValidated)
            {
                int customerId;

                if (!string.IsNullOrWhiteSpace(importCustomerDto.CustomerId))
                {
                    if (!int.TryParse(importCustomerDto.CustomerId, out customerId))
                    {
                        importCustomerDto.ErrorMessages.Add(
                            $"Row {i + 2}: Customer ID must be a valid integer."
                        );
                        importCustomerDto.IsConsistent = false;
                        continue;
                    }

                    while (
                        customerIds.Contains(customerId)
                        || generatedCustomerIds.Contains(customerId)
                    )
                    {
                        customerId = nextCustomerId++;
                    }
                }
                else
                {
                    customerId = nextCustomerId++;
                }

                generatedCustomerIds.Add(customerId);
                importCustomerDto.CustomerId = customerId.ToString();

                var customer = new Customer
                {
                    CustomerId = customerId,
                    Name = importCustomerDto.Name,
                    Address1 = importCustomerDto.Address1,
                    Address2 = importCustomerDto.Address2 ?? string.Empty,
                    City = importCustomerDto.City,
                    Zip = importCustomerDto.Zip,
                    CountryId = !string.IsNullOrEmpty(importCustomerDto.Country)
                        ? countries.FirstOrDefault(c => c.Name == importCustomerDto.Country)?.Id
                            ?? Guid.Empty
                        : defaultCorporateCountryId,
                    StateProvinceId =
                        stateProvinces
                            .FirstOrDefault(s => s.Name == importCustomerDto.StateProvince)
                            ?.Id ?? Guid.Empty,
                    IsWholeSale = importCustomerDto.Wholesale,
                    StatusValueId =
                        values
                            .FirstOrDefault(v =>
                                v.Name == importCustomerDto.StatusValue
                                && v.ValueTypeId == customerValueTypeSettings.Status
                            )
                            ?.Id ?? Guid.Empty,
                    AcctClassValueId =
                        values
                            .FirstOrDefault(v =>
                                v.Name == importCustomerDto.AcctClassValue
                                && v.ValueTypeId == customerValueTypeSettings.AcctClass
                            )
                            ?.Id ?? Guid.Empty,
                    TaxExempt = importCustomerDto.TaxExempt,
                    TaxCertificate = importCustomerDto.TaxCertificate,
                    Discount = importCustomerDto.Discount,
                    CustomerAccountType = Enum.GetValues<CustomerAccountType>()
                        .FirstOrDefault(v => v.ToString() == importCustomerDto.AcctType),
                    StoreId =
                        stores.FirstOrDefault(s => s.StoreCode == importCustomerDto.StoreId)?.Id
                        ?? Guid.Empty,
                    TermValueId =
                        values.FirstOrDefault(v => v.Name == importCustomerDto.TermValueId)?.Id
                        ?? Guid.Empty,
                    AccountOpenDateTime = importCustomerDto.AccountOpenDateTime,
                    LastStatementDate = importCustomerDto.LastStatementDate,
                    LastPurchaseDate = importCustomerDto.LastPurchaseDate,
                    LastPaymentDate = importCustomerDto.LastPaymentDate,
                    YTDPayments = importCustomerDto.YTDPayments,
                    LYTDPayments = importCustomerDto.LYTDPayments,
                    LifetimePayments = importCustomerDto.LifetimePayments,
                    LifetimeCreditLimit = importCustomerDto.LifetimeCreditLimit,
                    LYTDsalesAmount = importCustomerDto.LYTDsalesAmount,
                    YTDAmount = importCustomerDto.YTDSalesAmount,
                    LifetimeSalesAmount = importCustomerDto.LifetimeSalesAmount,
                    HasDeliveryCharge = importCustomerDto.HasDeliveryCharge,
                    DeliveryCharge = importCustomerDto.DeliveryCharge,
                    InvoicePaymentSchedulerValueId =
                        values
                            .FirstOrDefault(v =>
                                v.Name == importCustomerDto.InvoicePaymentSchedulerValue
                                && v.ValueTypeId == customerValueTypeSettings.InvoicePaymentSchedule
                            )
                            ?.Id ?? Guid.Empty,
                    Fax = importCustomerDto.Fax,
                };

                if (customer.CountryId == Guid.Empty)
                {
                    importCustomerDto.ErrorMessages.Add($"Row {i + 2}: Invalid Country");
                    importCustomerDto.IsConsistent = false;
                }

                if (customer.StateProvinceId == Guid.Empty)
                {
                    importCustomerDto.ErrorMessages.Add($"Row {i + 2}: Invalid State Province");
                    importCustomerDto.IsConsistent = false;
                }

                if (customer.StatusValueId == Guid.Empty)
                {
                    importCustomerDto.ErrorMessages.Add($"Row {i + 2}: Invalid Status Value");
                    importCustomerDto.IsConsistent = false;
                }

                if (customer.AcctClassValueId == Guid.Empty)
                {
                    importCustomerDto.ErrorMessages.Add($"Row {i + 2}: Invalid Acct Class Value");
                    importCustomerDto.IsConsistent = false;
                }

                if (customer.InvoicePaymentSchedulerValueId == Guid.Empty)
                {
                    importCustomerDto.ErrorMessages.Add(
                        $"Row {i + 2}: Invalid Invoice Payment Scheduler Value"
                    );
                    importCustomerDto.IsConsistent = false;
                }

                if (importCustomerDto.IsConsistent)
                {
                    customers.Add(customer);
                    validCustomerDtos.Add(importCustomerDto);
                }
            }
        }

        return (customers, validCustomerDtos);
    }

    [Authorize(ClientPortalPermissions.Customers.Import)]
    public async Task<CustomerImportResponseDto> BatchCustomerImportAsync(
        ImportCustomerDto[] customerDtoArray
    )
    {
        ValidateCustomers(customerDtoArray);

        var (customerList, validCustomerDtos) = await ConvertCustomerImportDtoToList(
            customerDtoArray
        );

        await Repository.InsertManyAsync(customerList, autoSave: true);

        var insertedCustomers = await _customerRepository.GetListAsync(x =>
            customerList.Select(c => c.CustomerId).Contains(x.CustomerId)
        );

        var customerPhones = new List<PhoneDirectory>();
        var customerEmails = new List<EmailDirectory>();
        List<CustomerHouseAccount> customerHouseAccounts = new List<CustomerHouseAccount>();

        foreach (var customer in insertedCustomers)
        {
            var matchingDto = validCustomerDtos.FirstOrDefault(x =>
                x.Name == customer.Name && x.Address1 == customer.Address1
            );

            if (matchingDto != null)
            {
                if (!string.IsNullOrEmpty(matchingDto.Email))
                {
                    customerEmails.Add(
                        new EmailDirectory
                        {
                            EntityId = customer.Id,
                            EntityName = nameof(Customer),
                            Email = matchingDto.Email,
                        }
                    );
                }

                if (!string.IsNullOrEmpty(matchingDto.Phone1))
                {
                    customerPhones.Add(
                        new PhoneDirectory
                        {
                            EntityId = customer.Id,
                            EntityName = nameof(Customer),
                            PhoneNumber = matchingDto.Phone1,
                        }
                    );
                }

                if (!string.IsNullOrEmpty(matchingDto.Phone2))
                {
                    customerPhones.Add(
                        new PhoneDirectory
                        {
                            EntityId = customer.Id,
                            EntityName = nameof(Customer),
                            PhoneNumber = matchingDto.Phone2,
                        }
                    );
                }

                if (IsValidToAddCustomerHouseAccount(matchingDto))
                {
                    var customerHouseAccountInfo = new CustomerHouseAccount
                    {
                        CustomerId = customer.Id,
                        PreviousMonthBilledAmount = matchingDto.PreviousMonthBalance,
                        UnBilledCharge = matchingDto.UnbilledCharges,
                        BilledCharge = matchingDto.BilledCharges,
                        Payment = matchingDto.MTDPayments,
                        Credit = matchingDto.MTDCredits,
                        Balance = matchingDto.TotalDue,
                        Balance30Days = matchingDto.Balance30Days,
                        Balance60Days = matchingDto.Balance60Days,
                        Balance90Days = matchingDto.Balance90Days,
                        Balance120Days = matchingDto.Balance120Days,
                        BalanceOver120Days = matchingDto.BalanceOver120Days,
                        UnAppliedAmount = matchingDto.UnappliedAmount,
                    };

                    customerHouseAccounts.Add(customerHouseAccountInfo);
                }
            }
        }

        if (customerEmails.Any())
        {
            await _emailDirectoryRepository.InsertManyAsync(customerEmails, autoSave: true);
        }

        if (customerPhones.Any())
        {
            await _phoneDirectoryRepository.InsertManyAsync(customerPhones, autoSave: true);
        }

        if (customerHouseAccounts.Count > 0)
        {
            await _customerHouseAccountRepository.InsertManyAsync(
                customerHouseAccounts,
                autoSave: true
            );
        }

        var response = new CustomerImportResponseDto
        {
            ProcessedCustomers = customerList.Count,
            FailedImport = customerDtoArray.Count(x => !x.IsValidated || !x.IsConsistent),
            FailedCustomerList = customerDtoArray.Where(x => x.ErrorMessages.Any()).ToList(),
        };

        return response;
    }

    private bool IsValidToAddCustomerHouseAccount(ImportCustomerDto customer)
    {
        if (customer is null)
            return false;

        return customer.PreviousMonthBalance > 0
            || customer.UnbilledCharges > 0
            || customer.BilledCharges > 0
            || customer.MTDPayments > 0
            || customer.MTDCredits > 0
            || customer.TotalDue > 0
            || customer.Balance30Days > 0
            || customer.Balance60Days > 0
            || customer.Balance90Days > 0
            || customer.Balance120Days > 0
            || customer.BalanceOver120Days > 0
            || customer.UnappliedAmount > 0;
    }

    [Authorize(ClientPortalPermissions.Customers.Export)]
    public async Task<PagedResultDto<CustomerExportDto>> GetCustomersExportedDataAsync()
    {
        var customerQueryable = await Repository.GetQueryableAsync();
        var countryQueryable = await _countryRepository.GetQueryableAsync();
        var stateProvenceQueryable = await _stateProvinceRepository.GetQueryableAsync();
        var valueQueryable = await _valueRepository.GetQueryableAsync();
        var storeQueryable = await _storeRepository.GetQueryableAsync();
        var houseAccountQueryable = await _customerHouseAccountRepository.GetQueryableAsync();

        var query =
            from customer in customerQueryable
            join country in countryQueryable on customer.CountryId equals country.Id
            join stateProvince in stateProvenceQueryable
                on customer.StateProvinceId equals stateProvince.Id
            join acctClassValue in valueQueryable
                on customer.AcctClassValueId equals acctClassValue.Id
            join invoice in valueQueryable
                on customer.InvoicePaymentSchedulerValueId equals invoice.Id
            join status in valueQueryable on customer.StatusValueId equals status.Id
            join manager in valueQueryable
                on customer.AcctManagerValueId equals manager.Id
                into managerGroup
            from manager in managerGroup.DefaultIfEmpty()
            join arStateMent in valueQueryable
                on customer.ARStatementInvoiceTypeValueId equals arStateMent.Id
                into arStateMentGroup
            from arStateMent in arStateMentGroup.DefaultIfEmpty()
            join referenceBy in valueQueryable
                on customer.ReferredByValueId equals referenceBy.Id
                into referenceByGroup
            from referenceBy in referenceByGroup.DefaultIfEmpty()
            join store in storeQueryable on customer.StoreId equals store.Id into storeGroup
            from store in storeGroup.DefaultIfEmpty()
            join paymentTerm in valueQueryable
                on customer.TermValueId equals paymentTerm.Id
                into paymentTermGroup
            from paymentTerm in paymentTermGroup.DefaultIfEmpty()
            join priceSheet in valueQueryable
                on customer.PriceSheetCodeValueId equals priceSheet.Id
                into priceSheetGroup
            from priceSheet in priceSheetGroup.DefaultIfEmpty()
            join houseAccount in houseAccountQueryable
                on customer.Id equals houseAccount.CustomerId
                into houseAccountGroup
            from houseAccount in houseAccountGroup.DefaultIfEmpty()
            select new
            {
                CountryName = country.Name,
                StateProvinceName = stateProvince.Name,
                AcctClassValue = acctClassValue != null ? acctClassValue.Name : null,
                PriceSheetName = priceSheet != null ? priceSheet.Name : null,
                PaymentTermName = paymentTerm != null ? paymentTerm.Name : null,
                StoreName = store != null ? store.StoreName : null,
                ReferredByName = referenceBy != null ? referenceBy.Name : null,
                ARStatementName = arStateMent != null ? arStateMent.Name : null,
                ManagerName = manager != null ? manager.Name : null,
                InvoiceName = invoice.Name,
                Customer = customer,
                StatusValue = status.Name,
                CustomerHouseAccount = houseAccount,
            };

        query = query.OrderBy(c => c.Customer.CustomerId).ThenBy(c => c.Customer.Name);
        var customerWithDetails = await query.AsNoTracking().ToListAsync();
        var customerIds = customerWithDetails.Select(e => e.Customer.Id).ToArray();

        var phoneDirectoryQuery = await _phoneDirectoryRepository.GetQueryableAsync();
        var emailDirectoryQuery = await _emailDirectoryRepository.GetQueryableAsync();
        var phoneDirectories = await phoneDirectoryQuery
            .Where(e =>
                e.EntityName == nameof(Customer) && customerIds.Contains(e.EntityId ?? Guid.Empty)
            )
            .AsNoTracking()
            .ToListAsync();
        var phoneDirectoryLookup = phoneDirectories
            .GroupBy(e => e.EntityId)
            .ToImmutableDictionary(e => e.Key!.Value, e => e.Select(f => f).ToList());
        var emailDirectories = await emailDirectoryQuery
            .Where(e =>
                e.EntityName == nameof(Customer) && customerIds.Contains(e.EntityId ?? Guid.Empty)
            )
            .AsNoTracking()
            .ToListAsync();
        var emailDirectoryLookup = emailDirectories
            .GroupBy(e => e.EntityId)
            .ToImmutableDictionary(e => e.Key!.Value, e => e.Select(f => f).ToList());

        var customerDtos = customerWithDetails
            .Select(customerDetail =>
            {
                var customer = customerDetail.Customer;
                var customerHouseAccount = customerDetail.CustomerHouseAccount;
                var customerDto = ObjectMapper.Map<Customer, CustomerExportDto>(customer);

                _ = phoneDirectoryLookup.TryGetValue(customer.Id, out var phoneDirs);
                _ = emailDirectoryLookup.TryGetValue(customer.Id, out var emailDirs);
                customerDto.Phone1 = phoneDirs?.ElementAtOrDefault(0)?.PhoneNumber ?? string.Empty;
                customerDto.Phone2 = phoneDirs?.ElementAtOrDefault(1)?.PhoneNumber ?? string.Empty;
                customerDto.Email = emailDirs?.ElementAtOrDefault(0)?.Email ?? string.Empty;
                customerDto.Country = customerDetail.CountryName;
                customerDto.StateProvince = customerDetail.StateProvinceName;
                customerDto.AcctClassValue = customerDetail.AcctClassValue;
                customerDto.Store = customerDetail.StoreName;
                customerDto.ReferredByValue = customerDetail.ReferredByName;
                customerDto.ARStatementInvoiceTypeValue = customerDetail.ARStatementName;
                customerDto.AcctManagerValue = customerDetail.ManagerName;
                customerDto.InvoicePaymentSchedulerValue = customerDetail.InvoiceName;
                customerDto.TermValue = customerDetail.PaymentTermName;
                customerDto.PriceSheetCodeValue = customerDetail.PriceSheetName;
                customerDto.Status = customerDetail.StatusValue;

                if (customerHouseAccount is not null)
                {
                    customerDto.PreviousMonthBalance =
                    customerDto.PreviousMonthBalance = customerHouseAccount.PreviousMonthBilledAmount;
                    customerDto.UnbilledCharges = customerHouseAccount.UnBilledCharge;
                    customerDto.BilledCharges = customerHouseAccount.BilledCharge;
                    customerDto.MTDCredits = customerHouseAccount.Credit;
                    customerDto.MTDPayments = customerHouseAccount.Payment;
                    customerDto.TotalDue = customerHouseAccount.Balance;
                    customerDto.UnappliedAmount = customerHouseAccount.UnAppliedAmount;
                    customerDto.Balance30Days = customerHouseAccount.Balance30Days;
                    customerDto.Balance60Days = customerHouseAccount.Balance60Days;
                    customerDto.Balance90Days = customerHouseAccount.Balance90Days;
                    customerDto.Balance120Days = customerHouseAccount.Balance120Days;
                    customerDto.BalanceOver120Days = customerHouseAccount.BalanceOver120Days;
                }

                return customerDto;
            })
            .ToList();

        int totalCount = customerDtos.Count;
        return new PagedResultDto<CustomerExportDto>(totalCount, customerDtos);
    }

    #endregion
}
