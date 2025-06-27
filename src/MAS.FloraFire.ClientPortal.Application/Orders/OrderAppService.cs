using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using GlobalPayments.Api.Entities;
using GlobalPayments.Api.PaymentMethods;
using GlobalPayments.Api.Services;
using MAS.FloraFire.ClientPortal.CheckoutBox;
using MAS.FloraFire.ClientPortal.Common;
using MAS.FloraFire.ClientPortal.CorporateSettings;
using MAS.FloraFire.ClientPortal.Countries;
using MAS.FloraFire.ClientPortal.Customers;
using MAS.FloraFire.ClientPortal.Discounts;
using MAS.FloraFire.ClientPortal.EmailDirectories;
using MAS.FloraFire.ClientPortal.Employees;
using MAS.FloraFire.ClientPortal.GiftCards;
using MAS.FloraFire.ClientPortal.Localization;
using MAS.FloraFire.ClientPortal.Logs;
using MAS.FloraFire.ClientPortal.OrderNotes;
using MAS.FloraFire.ClientPortal.Payment;
using MAS.FloraFire.ClientPortal.PaymentHistories;
using MAS.FloraFire.ClientPortal.Permissions;
using MAS.FloraFire.ClientPortal.PhoneDirectories;
using MAS.FloraFire.ClientPortal.Pictures;
using MAS.FloraFire.ClientPortal.Products;
using MAS.FloraFire.ClientPortal.Recipients;
using MAS.FloraFire.ClientPortal.Reports;
using MAS.FloraFire.ClientPortal.Services;
using MAS.FloraFire.ClientPortal.Shared;
using MAS.FloraFire.ClientPortal.StateProvinces;
using MAS.FloraFire.ClientPortal.Stores;
using MAS.FloraFire.ClientPortal.Transactions;
using MAS.FloraFire.ClientPortal.UnapprovedCreditCardOrders;
using MAS.FloraFire.ClientPortal.Values;
using MAS.FloraFire.ClientPortal.WireServices.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Security.Encryption;
using Volo.Abp.SettingManagement;
using Volo.Abp.Timing;
using Volo.Abp.Uow;
using Customer = MAS.FloraFire.ClientPortal.Customers.Customer;
using Employee = MAS.FloraFire.ClientPortal.Employees.Employee;
using OccasionCode = MAS.FloraFire.ClientPortal.Recipients.OccasionCode;
using Product = MAS.FloraFire.ClientPortal.Products.Product;
using Recipient = MAS.FloraFire.ClientPortal.Recipients.Recipient;
using Transaction = GlobalPayments.Api.Entities.Transaction;
using TransactionType = MAS.FloraFire.ClientPortal.Transactions.TransactionType;

namespace MAS.FloraFire.ClientPortal.Orders;

public class OrderAppService
    : CrudAppService<
        Order,
        OrderDto,
        Guid,
        FilterPagedAndSortedResultRequestDto,
        CreateUpdateOrderDto
    >,
        IOrderAppService
{
    private readonly HpsCreditAppService _hpsCreditAppService;
    private readonly IRepository<Customer, Guid> _customerRepository;
    private readonly IStringEncryptionService _stringEncryptionService;
    private readonly ICustomerCardHistoryAppService _customerCardHistoryAppService;
    private readonly IStringLocalizer<ClientPortalResource> _stringLocalizer;
    private readonly IOrderNoteAppService _orderNoteAppService;
    private readonly IAuditLogAppService _auditLogAppService;
    private readonly IEmployeeAppService _employeeAppService;
    private readonly IPaymentHistoryAppService _paymentHistoryAppService;
    private readonly IFinancialTransactionAppService _financialTransactionAppService;
    private readonly ICustomerHouseAccountAppService _customerHouseAccountAppService;
    private readonly IDiscountAppService _discountAppService;
    private readonly IRepository<Value, Guid> _valueRepository;
    private readonly IRepository<Employee, Guid> _employeeRepository;
    private readonly IRepository<Product, Guid> _productRepository;
    private readonly IRepository<SubOrder, Guid> _subOrderRepository;
    private readonly IStoreContextService _storeContextService;
    private readonly IRepository<Recipient, Guid> _recipientRepository;
    private readonly IRepository<Country, Guid> _countryRepository;
    private readonly IRepository<StateProvince, Guid> _stateProvinceRepository;
    private readonly IRepository<DeliveryDetail, Guid> _deliveryDetailRepository;
    private readonly IRepository<Store, Guid> _storeRepository;
    private readonly IUnitOfWorkManager _unitOfWorkManager;
    private readonly IProductAppService _productAppService;
    private readonly IClock _clock;
    private readonly IGiftCardTransactionAppService _giftCardTransactionAppService;
    private readonly IRepository<PaymentHistory, Guid> _paymentHistoryRepository;
    private readonly IRepository<PhoneDirectory, Guid> _phoneDirectoryRepository;
    private readonly IRepository<UnapprovedCreditCardOrder, Guid> _unApprovedCCOrderRepository;
    private readonly IValueAppService _valueAppService;
    private readonly IWireServiceSyncOrderService _wireServiceSyncOrderService;
    private readonly ICorporateSettingAppService _corporateSettingAppService;
    private readonly IProductStockAppService _productStockAppService;
    private readonly IRepository<FinancialTransaction, Guid> _financialTransactionRepository;
    private readonly IRepository<EmailDirectory, Guid> _emailDirectoryRepository;

    public OrderAppService(
        IRepository<Order, Guid> repository,
        HpsCreditAppService hpsCreditAppService,
        IRepository<Customer, Guid> customerRepository,
        IStringEncryptionService stringEncryptionService,
        ICustomerCardHistoryAppService customerCardHistoryAppService,
        IStringLocalizer<ClientPortalResource> stringLocalizer,
        IOrderNoteAppService orderNoteAppService,
        IAuditLogAppService auditLogAppService,
        IPaymentHistoryAppService paymentHistoryAppService,
        IEmployeeAppService employeeAppService,
        IRepository<Employee, Guid> employeeRepository,
        IRepository<Product, Guid> productRepository,
        IRepository<SubOrder, Guid> subOrderRepository,
        IStoreContextService storeContextService,
        IRepository<Recipient, Guid> recipientRepository,
        IRepository<Country, Guid> countryRepository,
        IRepository<StateProvince, Guid> stateProvinceRepository,
        IRepository<DeliveryDetail, Guid> deliveryDetailRepository,
        IRepository<Store, Guid> storeRepository,
        IFinancialTransactionAppService financialTransactionAppService,
        IClock clock,
        IUnitOfWorkManager unitOfWorkManager,
        IProductAppService productAppService,
        IGiftCardTransactionAppService giftCardTransactionAppService,
        IRepository<PaymentHistory, Guid> paymentHistoryRepository,
        IRepository<PhoneDirectory, Guid> phoneDirectoryRepository,
        IDiscountAppService discountAppService,
        IRepository<Value, Guid> valueRepository,
        ICustomerHouseAccountAppService customerHouseAccountAppService,
        IValueAppService valueAppService,
        IRepository<UnapprovedCreditCardOrder, Guid> unApprovedCCOrderRepository,
        IWireServiceSyncOrderService wireServiceSyncOrderService,
        IProductStockAppService productStockAppService,
        IRepository<FinancialTransaction, Guid> financialTransactionRepository,
        ISettingManager settingManager,
        IRepository<RecipientPersonalization, Guid> recipientPersonalizationRepository,
        IRepository<EmailDirectory, Guid> emailDirectoryRepository,
        ICorporateSettingAppService corporateSettingAppService
    )
        : base(repository)
    {
        _hpsCreditAppService = hpsCreditAppService;
        _customerRepository = customerRepository;
        _stringEncryptionService = stringEncryptionService;
        _customerCardHistoryAppService = customerCardHistoryAppService;
        _stringLocalizer = stringLocalizer;
        _orderNoteAppService = orderNoteAppService;
        _auditLogAppService = auditLogAppService;
        _employeeAppService = employeeAppService;
        _paymentHistoryAppService = paymentHistoryAppService;
        _employeeRepository = employeeRepository;
        _productRepository = productRepository;
        _subOrderRepository = subOrderRepository;
        _storeContextService = storeContextService;
        _recipientRepository = recipientRepository;
        _countryRepository = countryRepository;
        _stateProvinceRepository = stateProvinceRepository;
        _deliveryDetailRepository = deliveryDetailRepository;
        _storeRepository = storeRepository;
        _financialTransactionAppService = financialTransactionAppService;
        _clock = clock;
        _unitOfWorkManager = unitOfWorkManager;
        _productAppService = productAppService;
        _giftCardTransactionAppService = giftCardTransactionAppService;
        _paymentHistoryRepository = paymentHistoryRepository;
        _phoneDirectoryRepository = phoneDirectoryRepository;
        _discountAppService = discountAppService;
        _valueRepository = valueRepository;
        _customerHouseAccountAppService = customerHouseAccountAppService;
        _valueAppService = valueAppService;
        _unApprovedCCOrderRepository = unApprovedCCOrderRepository;
        _wireServiceSyncOrderService = wireServiceSyncOrderService;
        _productStockAppService = productStockAppService;
        _financialTransactionRepository = financialTransactionRepository;
        _emailDirectoryRepository = emailDirectoryRepository;
        _corporateSettingAppService = corporateSettingAppService;
    }

    [Authorize(ClientPortalPermissions.Orders.CreateAndEdit)]
    public override async Task<OrderDto> CreateAsync(CreateUpdateOrderDto input)
    {
        var isGeneric = await _employeeAppService.IsGenericUserAsync();

        if (!isGeneric)
        {
            var employee = await _employeeAppService.GetCurrentEmployeeAsync();
            input.EmployeeId = employee?.EmployeeId;
        }
        else
        {
            if (input.EmployeeId is null)
                throw new UserFriendlyException(
                    _stringLocalizer["Pos:GenericLoginEmployeeIdNotFound"]
                );

            var employee = await _employeeAppService.GetEmployeeByEmployeeIdAsync(
                input.EmployeeId.Trim()
            );

            if (employee is null)
                throw new UserFriendlyException(_stringLocalizer["Pos:InvalidEmployeeId"]);
        }

        var subOrders = new List<SubOrder>();
        var subOrdertos = new List<SubOrderDto>();
        foreach (var item in input.CreateUpdateSubOrderDtos)
        {
            var subOrder = ObjectMapper.Map<CreateUpdateSubOrderDto, SubOrder>(item);
            subOrder.TenantId = CurrentTenant.Id;
            subOrders.Add(subOrder);

            var subOrderDto = ObjectMapper.Map<SubOrder, SubOrderDto>(subOrder);

            subOrdertos.Add(subOrderDto);
        }

        var order = ObjectMapper.Map<CreateUpdateOrderDto, Order>(input);
        order.CustomerId = input.CustomerId;
        order.OrderStatus = OrderStatus.Abandoned;
        order.TenantId = CurrentTenant.Id;

        var currentStore = await _storeContextService.GetCurrentStoreAsync();
        if (currentStore is null)
            throw new UserFriendlyException("Store not specified");

        order.CurrentStoreId = currentStore.Id;

        if (input.AssignedUserId is not null)
        {
            order.AssignedDateTime = _clock.Now;
        }

        OrderDto orderDto;

        using (var unitOfWork = _unitOfWorkManager.Begin())
        {
            order = await Repository.InsertAsync(order, autoSave: true);

            subOrders.ForEach(subOrder =>
            {
                subOrder.OrderId = order.Id;
                subOrder.StoreId = currentStore.Id;
            });
            await _subOrderRepository.InsertManyAsync(subOrders);

            orderDto = ObjectMapper.Map<Order, OrderDto>(order);
            orderDto.SubOrderDtos = ObjectMapper.Map<List<SubOrder>, List<SubOrderDto>>(subOrders);

            await CreateOrderNoteAndAuditLogAsync(orderDto);

            var adjustProductStockDtos =
                await _productStockAppService.PrepareProductStockAdjustmentDtoList(subOrdertos);
            await _productStockAppService.UpdateProductStockAsync(
                adjustProductStockDtos,
                order.OrderStatus
            );

            await unitOfWork.CompleteAsync();
        }

        return orderDto;
    }

    private async Task CreateOrderNoteAndAuditLogAsync(OrderDto orderDto)
    {
        await _orderNoteAppService.CreateOrderNoteAsync(orderDto);
        await _auditLogAppService.InsertAuditLogAsync(
            LogTypes.AuditLogType.Order,
            "Order Created",
            "Order",
            orderDto.Id
        );
    }

    [CustomAuthorize(
        ClientPortalPermissions.Orders.CreateAndEdit,
        ClientPortalPermissions.Orders.HoldOrder
    )]
    public override async Task<OrderDto> UpdateAsync(
        Guid id,
        CreateUpdateOrderDto createUpdateOrderDto
    )
    {
        var query = await Repository.GetQueryableAsync();
        var order = await query.Include(x => x.SubOrders).FirstOrDefaultAsync(x => x.Id == id);
        if (order is null)
            throw new UserFriendlyException(_stringLocalizer["Order:NotFoundException"]);

        var employeeId = order.EmployeeId;
        order = ObjectMapper.Map(createUpdateOrderDto, order);
        order.EmployeeId = employeeId;

        foreach (var dto in createUpdateOrderDto.CreateUpdateSubOrderDtos)
        {
            foreach (var subOrder in order.SubOrders)
            {
                if (subOrder.Id == dto.Id)
                {
                    dto.OrderDetails = subOrder.OrderDetails;
                    dto.ShopId = subOrder.ShopId;
                    ObjectMapper.Map(dto, subOrder);
                }
            }
        }

        await UpdateOrderAndReviewStatus(order);

        var orderDto = ObjectMapper.Map<Order, OrderDto>(order);
        return orderDto;
    }

    [Authorize(ClientPortalPermissions.Orders.Default)]
    public override async Task<OrderDto> GetAsync(Guid id)
    {
        var query = await Repository.GetQueryableAsync();
        var order = await query.Include(x => x.SubOrders).FirstOrDefaultAsync(x => x.Id == id);

        return ObjectMapper.Map<Order, OrderDto>(order);
    }

    [Authorize(ClientPortalPermissions.Orders.Default)]
    public async Task ProcessCreditCardPaymentAsync(
        Guid orderId,
        Guid customerId,
        string cardToken,
        decimal amount,
        decimal paymentMethodAdditionalFee
    )
    {
        try
        {
            var customer = await _customerRepository.GetAsync(customerId);
            if (customer == null)
                throw new UserFriendlyException(
                    _stringLocalizer["Pos:Payment:CreditCard:InvalidCustomer"]
                );

            var card = new CreditCardData { Token = cardToken };
            var response = await _hpsCreditAppService.VerifyCardAsync(card, customer);

            if (
                response.Transaction == null
                || response.Transaction?.ResponseCode != PaymentResponse.Success
                || response.Token == null
            )
            {
                throw new UserFriendlyException(
                    _stringLocalizer["Pos:Payment:CreditCard:CardVerifyFailed"]
                );
            }

            var details = GetTransactionDetails(response.Transaction.TransactionId);
            if (details == null)
            {
                throw new UserFriendlyException(
                    _stringLocalizer["Pos:Payment:CreditCard:TransactionDetailsNotFound"]
                );
            }

            var encryptedCardData = new CreateCustomerCardHistoryDto
            {
                CustomerId = customerId,
                CardType = _stringEncryptionService.Encrypt(response.Transaction.CardType) ?? "",
                MaskedCardNumber = _stringEncryptionService.Encrypt(details.MaskedCardNumber) ?? "",
                Token = _stringEncryptionService.Encrypt(response.Token) ?? "",
            };

            await _customerCardHistoryAppService.CreateAsync(encryptedCardData);

            var amountIncPaymentMethodAdditionalFee = Math.Round(
                amount + paymentMethodAdditionalFee,
                2
            );
            var chargeResponse = await ChargeCardAsync(
                response.Token,
                customer,
                amountIncPaymentMethodAdditionalFee,
                orderId
            );
            if (chargeResponse?.ResponseCode == PaymentResponse.Success)
            {
                var applyPaymentDto = new ApplyPaymentDto
                {
                    PaymentMethod = PaymentMethod.Card,
                    PaidAmount = amount,
                    PaymentMethodAdditionalFee = paymentMethodAdditionalFee,
                    CustomerId = customerId,
                    OrderId = orderId,
                    AuthorizationCode = response.Transaction.AuthorizationCode,
                    CardLastFourDigits = GetLast4Digits(details.MaskedCardNumber),
                    CardType = details.CardType,
                };

                await ApplyPaymentToOrderAsync(orderId, applyPaymentDto);

                var createPaymentHistoryDto = ObjectMapper.Map<
                    ApplyPaymentDto,
                    CreatePaymentHistoryDto
                >(applyPaymentDto);

                createPaymentHistoryDto.TransactionId = chargeResponse.TransactionId;
                await _paymentHistoryAppService.CreateAsync(createPaymentHistoryDto);
            }
        }
        catch (Exception ex)
        {
            await InsertUnapprovedCreditCardOrderAsync(orderId);
            if (ex is UserFriendlyException)
                throw;
        }
    }

    private static string GetLast4Digits(string maskedCardNumber)
    {
        if (!string.IsNullOrEmpty(maskedCardNumber) && maskedCardNumber.Length >= 4)
            return maskedCardNumber.Substring(maskedCardNumber.Length - 4);

        return string.Empty;
    }

    public async Task ProcessSavedCardPaymentAsync(
        Guid customerId,
        string savedToken,
        decimal amount
    )
    {
        var customer = await _customerRepository.GetAsync(customerId);
        if (customer == null)
            throw new UserFriendlyException(
                _stringLocalizer["Pos:Payment:CreditCard:InvalidCustomer"]
            );

        var chargeResponse = await ChargeCardAsync(savedToken, customer, amount, Guid.NewGuid());
        if (chargeResponse?.ResponseCode == PaymentResponse.Success)
        {
            // Update order if charge is successful
            // Implement order update logic here
        }
    }

    private async Task InsertUnapprovedCreditCardOrderAsync(Guid orderId)
    {
        var currentStore =
            await _storeContextService.GetCurrentStoreAsync()
            ?? throw new UserFriendlyException(_stringLocalizer["Store:StoreNotFoundException"]);
        var unapprovedCCOrder = await _unApprovedCCOrderRepository.GetQueryableAsync();
        var existingCCOrder = await unapprovedCCOrder.FirstOrDefaultAsync(cc =>
            cc.OrderId == orderId
        );
        if (existingCCOrder is null)
        {
            using (var unitOfWork = _unitOfWorkManager.Begin(requiresNew: true))
            {
                var newUnapprovedCCOrder = new UnapprovedCreditCardOrder
                {
                    OrderId = orderId,
                    StoreId = currentStore.Id,
                };
                await _unApprovedCCOrderRepository.InsertAsync(
                    newUnapprovedCCOrder,
                    autoSave: true
                );
                await unitOfWork.CompleteAsync();
            }
        }
    }

    public async Task<List<CustomerCardHistoryDto>> GetCustomerRecentCreditCardsAsync(
        Guid customerId
    )
    {
        return await _customerCardHistoryAppService.GetCustomerRecentCreditCardsAsync(customerId);
    }

    private async Task<Transaction> ChargeCardAsync(
        string token,
        Customer customer,
        decimal amount,
        Guid orderId
    )
    {
        var cardData = new CreditCardData { Token = token };
        return await _hpsCreditAppService.ChargeCardAsync(cardData, customer, amount, orderId);
    }

    private static TransactionSummary GetTransactionDetails(string transactionId)
    {
        return ReportingService.TransactionDetail(transactionId).Execute();
    }

    public async Task ApplyPaymentToOrderAsync(Guid orderId, ApplyPaymentDto applyPaymentDto)
    {
        var query = await Repository.GetQueryableAsync();

        var order = await query.FirstOrDefaultAsync(x => x.Id == orderId);
        if (order is null)
            throw new UserFriendlyException(_stringLocalizer["Order:NotFoundException"]);

        order.PaidAmount = order.PaidAmount + applyPaymentDto.PaidAmount;

        if (order.PaidAmount > 0 && order.PaidAmount < order.OrderTotal)
            order.PaymentStatus = PaymentStatus.Partial;
        if (order.PaidAmount >= order.OrderTotal)
            order.PaymentStatus = PaymentStatus.Paid;

        var createPaymentHistoryDto = ObjectMapper.Map<ApplyPaymentDto, CreatePaymentHistoryDto>(
            applyPaymentDto
        );

        if (applyPaymentDto.PaymentMethod != PaymentMethod.Card)
            await _paymentHistoryAppService.CreateAsync(createPaymentHistoryDto);

        if (applyPaymentDto.PaymentMethod == PaymentMethod.HouseAccount)
        {
            await _customerHouseAccountAppService.UpdateHouseAccountUnBilledChargeAsync(
                applyPaymentDto.CustomerId,
                applyPaymentDto.PaidAmount,
                true
            );
        }
    }

    [Authorize(ClientPortalPermissions.Orders.Default)]
    public async Task UpdateOrderStatusAsync(
        Guid orderId,
        UpdateOrderStatusDto updateOrderStatusDto,
        bool isOrderReleased = false
    )
    {
        var query = await Repository.GetQueryableAsync();
        var order = await query.Include(x => x.SubOrders).FirstOrDefaultAsync(x => x.Id == orderId);
        if (order is null)
            throw new UserFriendlyException(_stringLocalizer["Order:NotFoundException"]);

        var isDesignModuleActive = await _corporateSettingAppService.IsDesignModuleActiveAsync();
        var ds = CommonHelper.IsDesignModuleNotApplicable(order.OrderType);

        order.PaymentStatus = updateOrderStatusDto.PaymentStatus;
        order.OrderStatus = updateOrderStatusDto.OrderStatus;
        order.DeliveryStatus = updateOrderStatusDto.DeliveryStatus;
        order.ChangeDueAmount = updateOrderStatusDto.ChangeDueAmount;

        foreach (var subOrder in order.SubOrders)
        {
            if (subOrder.DeliveryCategory == DeliveryCategory.CarryOut)
            {
                if (
                    !isDesignModuleActive
                    || CommonHelper.IsDesignModuleNotApplicable(order.OrderType)
                )
                {
                    subOrder.DeliveryStatus = SubOrderDeliveryStatus.Delivered;
                    subOrder.DeliveredDate = DateTime.UtcNow;
                }
            }
            if (subOrder.DeliveryCategory == DeliveryCategory.WillCall)
                subOrder.DeliveryStatus = SubOrderDeliveryStatus.ToBePickedUp;
        }

        if (!isOrderReleased)
            await UpdateOrderAndReviewStatus(order);

        var subOrderDtos = ObjectMapper.Map<List<SubOrder>, List<SubOrderDto>>(order.SubOrders);

        var productStockDtos = await _productStockAppService.PrepareProductStockAdjustmentDtoList(
            subOrderDtos
        );

        if (order.IsGiftCardOrder)
        {
            var subOrders = await _subOrderRepository.GetListAsync(x => x.OrderId == order.Id);

            foreach (var subOrder in subOrders)
            {
                List<int> numberArrays = [];

                if (!string.IsNullOrWhiteSpace(subOrder.OrderDetails))
                {
                    var numbers = subOrder
                        .OrderDetails.Split(',')
                        .Where(x => int.TryParse(x, out _))
                        .Select(int.Parse)
                        .ToArray();

                    numberArrays.AddRange(numbers);
                }

                var expireDate = subOrder.GiftCardExpireDate ?? null;
                var balance = subOrder.UnitPrice;

                await _giftCardTransactionAppService.CreateBulkGiftCardAsync(
                    numberArrays,
                    expireDate,
                    balance
                );
            }
        }

        await InsertOrUpdateFinancialTransactionAsync(order);

        await _orderNoteAppService.InsertOrderNoteForPaymentAsync(orderId, order.OrderNumber);
        if (
            order.OrderStatus != OrderStatus.Abandoned
            && (!isDesignModuleActive || CommonHelper.IsDesignModuleNotApplicable(order.OrderType))
        )
            await _productStockAppService.UpdateProductStockAsync(
                productStockDtos,
                updateOrderStatusDto.OrderStatus
            );
    }

    private async Task InsertOrUpdateFinancialTransactionAsync(Order order)
    {
        var paymentHistories = await _paymentHistoryRepository.GetListAsync(e =>
            e.OrderId == order.Id
        );

        var totalAmount = paymentHistories.Sum(e => e.AmountCharged);
        var paidAmount = paymentHistories
            .Where(e =>
                e.PaymentMethod != PaymentMethod.Unpaid
                && e.PaymentMethod != PaymentMethod.HouseAccount
            )
            .Sum(e => e.AmountCharged);

        var orderHasHouseAccountPayment = paymentHistories.Any(x =>
            x.PaymentMethod == PaymentMethod.HouseAccount
        );

        var existingTransaction = await _financialTransactionRepository.FirstOrDefaultAsync(x =>
            x.OrderId == order.Id
        );

        var financialTransaction = new CreateUpdateFinancialTransactionDto
        {
            CustomerId = order.CustomerId,
            OrderId = order.Id,
            TransactionDate = _clock.Now,
            TotalAmount = totalAmount,
            PaidAmount = paidAmount,
            DueAmount = totalAmount - paidAmount,
            TransactionType = TransactionType.Invoice,
            AccountingStatus =
                order.PaymentStatus == PaymentStatus.Paid && !orderHasHouseAccountPayment
                    ? AccountingStatus.Invoiced
                    : AccountingStatus.UnInvoiced,
            IsHouseAccountTransaction = orderHasHouseAccountPayment,
        };

        if (existingTransaction is null)
        {
            await _financialTransactionAppService.CreateAsync(financialTransaction);
        }
        else
        {
            await _financialTransactionAppService.UpdateAsync(
                existingTransaction.Id,
                financialTransaction
            );
        }
    }

    [Authorize(ClientPortalPermissions.Orders.Default)]
    public async Task<PagedResultDto<SubOrderControlListDto>> GetAllOrdersAsync(
        FilterPagedAndSortedOrderControlListResultRequestDto input
    )
    {
        var query = (await BuildOrderQueryAsync(input)).AsNoTracking();
        var totalCount = await query.CountAsync();
        var items = await query
            .OrderBy(NormalizeSorting(input.Sorting))
            .PageBy(input.SkipCount, input.MaxResultCount)
            .ToListAsync();

        return new PagedResultDto<SubOrderControlListDto>(totalCount, items);
    }

    [Authorize(ClientPortalPermissions.Orders.Default)]
    public async Task<PagedResultDto<SubOrderControlListDto>> GetAllOrdersToExportAsync(
        FilterPagedAndSortedOrderControlListResultRequestDto input
    )
    {
        var query = (await BuildOrderQueryAsync(input)).AsNoTracking();
        var totalCount = await query.CountAsync();
        var items = await query.OrderByDescending(o => o.OrderNumber).ToListAsync();
        return new PagedResultDto<SubOrderControlListDto>(totalCount, items);
    }

    private async Task<IQueryable<SubOrderControlListDto>> BuildOrderQueryAsync(
        FilterPagedAndSortedOrderControlListResultRequestDto input
    )
    {
        var baseQuery =
            from o in await Repository.GetQueryableAsync()
            join so in await _subOrderRepository.GetQueryableAsync() on o.Id equals so.OrderId
            join e in await _employeeRepository.GetQueryableAsync()
                on o.EmployeeId equals e.EmployeeId
                into employeeDetailsGroup
            from e in employeeDetailsGroup.DefaultIfEmpty()
            join p in await _productRepository.GetQueryableAsync()
                on so.ProductId equals p.Id
                into productDetailsGroup
            from p in productDetailsGroup.DefaultIfEmpty()
            join r in await _recipientRepository.GetQueryableAsync()
                on so.RecipientId equals r.Id
                into recipientGroup
            from r in recipientGroup.DefaultIfEmpty()
            join c in await _countryRepository.GetQueryableAsync()
                on r.CountryId equals c.Id
                into countryGroup
            from c in countryGroup.DefaultIfEmpty()
            join sp in await _stateProvinceRepository.GetQueryableAsync()
                on r.StateProvinceId equals sp.Id
                into stateProvinceGroup
            from sp in stateProvinceGroup.DefaultIfEmpty()
            join cust in await _customerRepository.GetQueryableAsync()
                on o.CustomerId equals cust.Id
                into customerGroup
            from cust in customerGroup.DefaultIfEmpty()
            join dd in await _deliveryDetailRepository.GetQueryableAsync()
                on so.DeliveryDetailId equals dd.Id
                into deliveryDetailsGroup
            from dd in deliveryDetailsGroup.DefaultIfEmpty()
            join fulfillingStore in await _storeRepository.GetQueryableAsync()
                on dd.FulfillingStoreId equals fulfillingStore.Id
                into fulfillingStoreGroup
            from fulfillingStore in fulfillingStoreGroup.DefaultIfEmpty()
            join originalStore in await _storeRepository.GetQueryableAsync()
                on o.CurrentStoreId equals originalStore.Id
                into originalStoreGroup
            from originalStore in originalStoreGroup.DefaultIfEmpty()
            join custCountry in await _countryRepository.GetQueryableAsync()
                on cust.CountryId equals custCountry.Id
                into custCountryGroup
            from custCountry in custCountryGroup.DefaultIfEmpty()
            join custSP in await _stateProvinceRepository.GetQueryableAsync()
                on cust.StateProvinceId equals custSP.Id
                into custSPGroup
            from custSP in custSPGroup.DefaultIfEmpty()
            select new
            {
                o,
                so,
                e,
                p,
                r,
                c,
                sp,
                cust,
                dd,
                fulfillingStore,
                originalStore,
                custCountry,
                custSP,
            };

        baseQuery = baseQuery.Where(x =>
            (!input.OrderType.HasValue || x.o.OrderType == input.OrderType)
            && (!input.FromDate.HasValue || x.o.CreationTime.Date >= input.FromDate.Value.Date)
            && (!input.ToDate.HasValue || x.o.CreationTime.Date <= input.ToDate.Value.Date)
            && (!input.OrderStatus.HasValue || x.o.OrderStatus == input.OrderStatus)
            && (!input.DeliveryCategory.HasValue || x.so.DeliveryCategory == input.DeliveryCategory)
            && (!input.DeliveryStatus.HasValue || x.so.DeliveryStatus == input.DeliveryStatus)
            && (!input.StoreId.HasValue || input.StoreId == x.originalStore.Id)
            && (
                string.IsNullOrEmpty(input.Keyword)
                || x.p.Name.Contains(input.Keyword)
                || x.cust.Name.Contains(input.Keyword)
                || x.e.FirstName.Contains(input.Keyword)
                || x.e.LastName.Contains(input.Keyword)
                || x.r.FirstName.Contains(input.Keyword)
                || x.r.LastName.Contains(input.Keyword)
                || x.fulfillingStore.StoreName.Contains(input.Keyword)
                || x.originalStore.StoreName.Contains(input.Keyword)
            )
        );

        return baseQuery.Select(x => new SubOrderControlListDto
        {
            OrderId = x.o.Id,
            SubOrderId = x.so.Id,
            OrderNumber = x.o.OrderNumber,
            SubOrderNumber = x.so.SubOrderNumber,
            OrderType = x.o.OrderType,
            OrderStatus = x.o.OrderStatus,
            SalesRepresentative = x.e != null ? x.e.FirstName + " " + x.e.LastName : string.Empty,
            ProductName = x.p != null ? x.p.Name : string.Empty,
            ProductId = x.p != null ? x.p.Id : Guid.Empty,
            SubOrderDeliveryStatus = x.so.DeliveryStatus,
            DeliveryAddress =
                x.r != null
                    ? x.r.Address1
                        + " "
                        + x.r.City
                        + " "
                        + x.r.ZipCode
                        + " "
                        + x.sp.Name
                        + " "
                        + x.c.Name
                    : null,
            CustomerName = x.cust != null ? x.cust.Name : "-",
            Amount = x.so.SubTotal,
            DeliveryDate = x.dd.DeliveryToDate,
            FulfillingStoreName = x.fulfillingStore != null ? x.fulfillingStore.StoreName : null,
            DeliveryCategory = x.so.DeliveryCategory,
            OriginalStoreName = x.originalStore != null ? x.originalStore.StoreName : null,
            AssignedUserId = x.o.AssignedUserId,
            CustomerCreationDate = x.o.CreationTime,
            Recipient = x.r != null ? x.r.FirstName + " " + x.r.LastName : null,
            OrderTotal = x.o.OrderTotal,
            ReplacementReasonValueId = x.o.ReplacementReasonValueId,
            ParentOrderId = x.o.ParentOrderId,
            CustomerFullAddress =
                x.cust != null
                    ? CommonHelper.GetFullAddress(
                        x.cust.Address1,
                        x.cust.Address2,
                        x.cust.City,
                        x.cust.Zip,
                        x.custSP.Name,
                        x.custCountry.Name
                    )
                    : string.Empty,
        });
    }

    private static string NormalizeSorting(string sorting)
    {
        if (sorting.IsNullOrEmpty())
            return $"{nameof(SubOrderControlListDto.CustomerCreationDate)} desc";

        return sorting.ToLower() switch
        {
            var s when s.Contains("salesrep") => sorting.Replace(
                "salesrep",
                $"{nameof(SubOrderControlListDto.SalesRepresentative).ToLower()}",
                StringComparison.OrdinalIgnoreCase
            ),
            var s when s.Contains("customer") => sorting.Replace(
                "customer",
                $"{nameof(SubOrderControlListDto.CustomerName).ToLower()}",
                StringComparison.OrdinalIgnoreCase
            ),
            var s when s.Contains("address") => sorting.Replace(
                "address",
                $"{nameof(SubOrderControlListDto.DeliveryAddress).ToLower()}",
                StringComparison.OrdinalIgnoreCase
            ),
            var s when s.Contains("product") => sorting.Replace(
                "product",
                $"{nameof(SubOrderControlListDto.ProductName).ToLower()}",
                StringComparison.OrdinalIgnoreCase
            ),
            var s when s.Contains("deliverystatus") => sorting.Replace(
                "deliverystatus",
                $"{nameof(SubOrderControlListDto.SubOrderDeliveryStatus).ToLower()}",
                StringComparison.OrdinalIgnoreCase
            ),
            var s when s.Contains("fulfillingstore") => sorting.Replace(
                "fulfillingstore",
                $"{nameof(SubOrderControlListDto.FulfillingStoreName).ToLower()}",
                StringComparison.OrdinalIgnoreCase
            ),
            var s when s.Contains("originalstore") => sorting.Replace(
                "originalstore",
                $"{nameof(SubOrderControlListDto.OriginalStoreName).ToLower()}",
                StringComparison.OrdinalIgnoreCase
            ),
            _ => sorting,
        };
    }

    [Authorize(ClientPortalPermissions.Reports.OrderRequirementsListReport)]
    public async Task<List<SubOrderControlListDto>> GenerateOrderReportAsync(
        FilterPagedAndSortedOrderControlListResultRequestDto input
    )
    {
        var query = await BuildSubOrderControlListQueryAsync(input);
        query = ApplyFilterForOrderReport(input, query);

        return await query.AsNoTracking().ToListAsync();
    }

    private static IQueryable<SubOrderControlListDto> ApplyFilterForOrderReport(
        FilterPagedAndSortedOrderControlListResultRequestDto input,
        IQueryable<SubOrderControlListDto> query
    )
    {
        return query.Where(c =>
            (!input.FromDate.HasValue || c.OrderDate.Date >= input.FromDate.Value.Date)
            && (!input.ToDate.HasValue || c.OrderDate.Date <= input.ToDate.Value.Date)
            && (!input.OrderStatus.HasValue || c.OrderStatus == input.OrderStatus)
            && (
                input.Stores.Count <= 0
                || (c.OriginalStoreId.HasValue && input.Stores.Contains(c.OriginalStoreId.Value))
            )
            && (input.ProductTypes.Count <= 0 || input.ProductTypes.Contains(c.ProductTypeValueId))
            && (
                input.ProductDepartments.Count <= 0
                || (
                    c.DepartmentValueId.HasValue
                    && input.ProductDepartments.Contains(c.DepartmentValueId.Value)
                )
            )
            && (
                string.IsNullOrEmpty(input.Keyword)
                || c.ProductName.Contains(input.Keyword)
                || c.ProductCode.Contains(input.Keyword)
                || c.ProductSku.Contains(input.Keyword)
                || (c.ProductDescription != null && c.ProductDescription.Contains(input.Keyword))
                || (c.OriginalStoreName != null && c.OriginalStoreName.Contains(input.Keyword))
            )
        );
    }

    private async Task<IQueryable<SubOrderControlListDto>> BuildSubOrderControlListQueryAsync(
        FilterPagedAndSortedOrderControlListResultRequestDto input
    )
    {
        var ordersQueryable = await Repository.GetQueryableAsync();
        var subOrdersQueryable = await _subOrderRepository.GetQueryableAsync();
        var employeesQueryable = await _employeeRepository.GetQueryableAsync();
        var productsQueryable = await _productRepository.GetQueryableAsync();
        var storesQueryable = await _storeRepository.GetQueryableAsync();
        var deliveryDetailsQueryable = await _deliveryDetailRepository.GetQueryableAsync();

        var query =
            from order in ordersQueryable
            join subOrder in subOrdersQueryable on order.Id equals subOrder.OrderId
            join employee in employeesQueryable on order.EmployeeId equals employee.EmployeeId
            join product in productsQueryable on subOrder.ProductId equals product.Id
            join originalStore in storesQueryable
                on order.CurrentStoreId equals originalStore.Id
                into originalStoreGroup
            from originalStore in originalStoreGroup.DefaultIfEmpty()
            join deliveryDetail in deliveryDetailsQueryable
                on subOrder.DeliveryDetailId equals deliveryDetail.Id
                into deliveryDetailsGroup
            from deliveryDetail in deliveryDetailsGroup.DefaultIfEmpty()
            orderby order.CreationTime descending
            select new SubOrderControlListDto
            {
                OrderId = order.Id,
                SubOrderId = subOrder.Id,
                OrderNumber = order.OrderNumber,
                OrderType = order.OrderType,
                OrderStatus = order.OrderStatus,
                SalesRepresentative = $"{employee.FirstName} {employee.LastName}",
                ProductName = product.Name,
                ProductId = product.Id,
                ProductCode = product.ProductCode,
                ProductDescription = product.Description,
                SubOrderDeliveryStatus = subOrder.DeliveryStatus,
                Amount = subOrder.SubTotal,
                DeliveryDate = deliveryDetail.DeliveryToDate,
                DeliveryCategory = subOrder.DeliveryCategory,
                OriginalStoreId = originalStore != null ? originalStore.Id : null,
                OriginalStoreName = originalStore != null ? originalStore.StoreName : null,
                OrderDate = order.CreationTime,
                UnitPrice = subOrder.UnitPrice,
                ExtendedPrice = subOrder.Qty * subOrder.UnitPrice,
                Quantity = subOrder.Qty,
                ProductTypeValueId = product.ProductTypeValueId,
                DepartmentValueId = product.DepartmentValueId,
                ProductSku = product.Sku,
            };

        return query;
    }

    [Authorize(ClientPortalPermissions.Reports.ProductSalesAnalysisReport)]
    public async Task<List<SubOrderControlListDto>> GenerateProductRankingReportAsync(
        FilterPagedAndSortedOrderControlListResultRequestDto input
    )
    {
        IQueryable<SubOrderControlListDto> query = await BuildProductRankingReportQueryAsync(input);

        var orderItems = await query.AsNoTracking().ToListAsync();
        return orderItems
            .GroupBy(c => c.ProductCode)
            .Select(c =>
            {
                var item = c.First();
                decimal totalUnitPrice = Math.Round(c.Sum(d => d.Amount), 2);
                int totalUnits = c.Count();
                decimal avgUnitPrice = Math.Round(totalUnitPrice / totalUnits, 2);

                return new SubOrderControlListDto
                {
                    ProductCode = c.Key,
                    ProductName = item.ProductName,
                    ProductDescription = item.ProductDescription,
                    ProductId = item.ProductId,
                    SalesRepresentative = string.Empty,
                    TotalUnitPrice = totalUnitPrice,
                    TotalUnits = totalUnits,
                    AvgUnitPrice = avgUnitPrice,
                };
            })
            .OrderByDescending(c => c.TotalUnits)
            .ToList();
    }

    private async Task<IQueryable<SubOrderControlListDto>> BuildProductRankingReportQueryAsync(
        FilterPagedAndSortedOrderControlListResultRequestDto input
    )
    {
        var orderQueryable = await Repository.GetQueryableAsync();
        var subOrderQueryable = await _subOrderRepository.GetQueryableAsync();
        var productQueryable = await _productRepository.GetQueryableAsync();

        return from order in orderQueryable.AsNoTracking()
            join subOrder in subOrderQueryable on order.Id equals subOrder.OrderId
            join product in productQueryable on subOrder.ProductId equals product.Id
            where
                (!input.FromDate.HasValue || order.CreationTime.Date >= input.FromDate.Value.Date)
                && (!input.ToDate.HasValue || order.CreationTime.Date <= input.ToDate.Value.Date)
            select new SubOrderControlListDto
            {
                OrderNumber = order.OrderNumber,
                SalesRepresentative = string.Empty,
                ProductName = product.Name,
                ProductId = product.Id,
                ProductCode = product.ProductCode,
                ProductDescription = product.Description,
                Amount = subOrder.SubTotal,
                OrderDate = order.CreationTime,
                UnitPrice = subOrder.UnitPrice,
                Quantity = subOrder.Qty,
            };
    }

    [Authorize(ClientPortalPermissions.Reports.ProductSalesAnalysisReport)]
    public async Task<List<SubOrderControlListDto>> GenerateCustomerProductAnalysisReportAsync(
        FilterPagedAndSortedOrderControlListResultRequestDto input
    )
    {
        var query = await BuildCustomerProductAnalysisReportQueryAsync(input);

        return await query.AsNoTracking().ToListAsync();
    }

    private async Task<
        IQueryable<SubOrderControlListDto>
    > BuildCustomerProductAnalysisReportQueryAsync(
        FilterPagedAndSortedOrderControlListResultRequestDto input
    )
    {
        var orderQueryable = await Repository.GetQueryableAsync();
        var subOrderQueryable = await _subOrderRepository.GetQueryableAsync();
        var productQueryable = await _productRepository.GetQueryableAsync();
        var customerQueryable = await _customerRepository.GetQueryableAsync();
        var storeQueryable = await _storeRepository.GetQueryableAsync();

        var query =
            from order in orderQueryable.AsNoTracking()
            join subOrder in subOrderQueryable on order.Id equals subOrder.OrderId
            join product in productQueryable on subOrder.ProductId equals product.Id
            join customer in customerQueryable
                on order.CustomerId equals customer.Id
                into customerGroup
            from customer in customerGroup.DefaultIfEmpty()
            join originalStore in storeQueryable
                on order.CurrentStoreId equals originalStore.Id
                into originalStoreGroup
            from originalStore in originalStoreGroup.DefaultIfEmpty()
            where
                (!input.FromDate.HasValue || order.CreationTime.Date >= input.FromDate.Value.Date)
                && (!input.ToDate.HasValue || order.CreationTime.Date <= input.ToDate.Value.Date)
                && (input.Stores.Count <= 0 || input.Stores.Contains(originalStore.Id))
                && (input.Customers.Count <= 0 || input.Customers.Contains(customer.Id))
                && (
                    input.ProductDepartments.Count <= 0
                    || (
                        product.DepartmentValueId.HasValue
                        && input.ProductDepartments.Contains(product.DepartmentValueId.Value)
                    )
                )
                && (
                    input.ProductIds.Count <= 0
                    || input.ProductIds.Contains(subOrder.ProductId ?? Guid.Empty)
                )
                && (
                    input.ProductTypes.Count <= 0
                    || input.ProductTypes.Contains(product.ProductTypeValueId)
                )
                && (
                    input.SalesPersonIds.Count <= 0
                    || input.SalesPersonIds.Contains(order.EmployeeId)
                )
            orderby order.CreationTime descending
            select new SubOrderControlListDto
            {
                OrderId = order.Id,
                SubOrderId = subOrder.Id,
                OrderNumber = order.OrderNumber,
                OrderType = order.OrderType,
                OrderStatus = order.OrderStatus,
                SalesRepresentative = string.Empty,
                CustomerId = customer.CustomerId,
                CustomerName = customer.Name,
                ProductName = product.Name,
                ProductId = product.Id,
                ProductCode = product.ProductCode,
                ProductDescription = product.Description,
                SubOrderDeliveryStatus = subOrder.DeliveryStatus,
                Amount = subOrder.SubTotal,
                DeliveryCategory = subOrder.DeliveryCategory,
                OriginalStoreName = originalStore != null ? originalStore.StoreName : null,
                OrderDate = order.CreationTime,
                UnitPrice = product.UnitCost,
                ExtendedPrice = product.UnitCost,
                Quantity = subOrder.Qty,
            };

        return query;
    }

    [Authorize(ClientPortalPermissions.Reports.ProductSalesAnalysisReport)]
    public async Task<List<SubOrderControlListDto>> GenerateStoreSalesAnalysisReportAsync(
        FilterPagedAndSortedOrderControlListResultRequestDto input
    )
    {
        var query = await BuildStoreSalesAnalysisReportQueryAsync(input);

        var orderItems = await query.AsNoTracking().ToListAsync();
        return orderItems
            .GroupBy(c => c.OrderDate)
            .Select(c => new SubOrderControlListDto
            {
                OrderDate = c.Key,
                OriginalStoreName = c.First().OriginalStoreName,
                OriginalStoreCode = c.First().OriginalStoreCode,
                Amount = Math.Round(c.Sum(d => d.Amount), 2),
                DeliveryFee = Math.Round(c.Sum(d => d.DeliveryFee), 2),
                RelayFee = Math.Round(c.Sum(d => d.RelayFee), 2),
                TaxAmount = c.First().TaxAmount,
                DiscountAmount = Math.Round(c.Sum(d => d.DiscountAmount), 2),
                TotalUnits = c.Count(),
                TipAmount = c.First().TipAmount,
            })
            .ToList();
    }

    private async Task<IQueryable<SubOrderControlListDto>> BuildStoreSalesAnalysisReportQueryAsync(
        FilterPagedAndSortedOrderControlListResultRequestDto input
    )
    {
        var orderQueryable = await Repository.GetQueryableAsync();
        var subOrderQueryable = await _subOrderRepository.GetQueryableAsync();
        var storeQueryable = await _storeRepository.GetQueryableAsync();

        return from order in orderQueryable
            join subOrder in subOrderQueryable on order.Id equals subOrder.OrderId
            join originalStore in storeQueryable
                on order.CurrentStoreId equals originalStore.Id
                into originalStoreGroup
            from originalStore in originalStoreGroup.DefaultIfEmpty()
            where
                (!input.FromDate.HasValue || order.CreationTime.Date >= input.FromDate.Value.Date)
                && (!input.ToDate.HasValue || order.CreationTime.Date <= input.ToDate.Value.Date)
                && (input.Stores.Count <= 0 || input.Stores.Contains(originalStore.Id))
                && (input.OrderTypes.Count <= 0 || input.OrderTypes.Contains(order.OrderType))
            orderby order.CreationTime descending
            select new SubOrderControlListDto
            {
                OrderNumber = order.OrderNumber,
                SalesRepresentative = string.Empty,
                ProductName = string.Empty,
                Amount = subOrder.SubTotal,
                OriginalStoreName = originalStore.StoreName,
                OriginalStoreCode = originalStore.StoreCode,
                OrderDate = order.CreationTime,
                UnitPrice = subOrder.UnitPrice,
                Quantity = subOrder.Qty,
                DeliveryFee = order.DeliveryTotal,
                RelayFee = subOrder.RelayFee,
                TaxAmount = order.TaxAmount,
                DiscountAmount = order.OrderDiscount,
                TipAmount = order.TipAmount,
            };
    }

    [Authorize(ClientPortalPermissions.Orders.Default)]
    public async Task<OrderDto> GetOrderByIdAsync(Guid orderId)
    {
        var query = await Repository.GetQueryableAsync();

        var order = await query.Include(x => x.SubOrders).FirstOrDefaultAsync(x => x.Id == orderId);
        if (order is null)
            throw new UserFriendlyException(_stringLocalizer["Order:NotFoundException"]);

        var orderDto = ObjectMapper.Map<Order, OrderDto>(order);

        var subOrderProductIds = order.SubOrders.Select(so => so.ProductId).Distinct().ToList();
        var products = await _productRepository.GetQueryableAsync();
        var productDtos = await products
            .Where(p => subOrderProductIds.Contains(p.Id))
            .Select(p => ObjectMapper.Map<Product, ProductDto>(p))
            .ToDictionaryAsync(p => p.Id);

        orderDto.SubOrderDtos = order
            .SubOrders.Select(subOrder =>
            {
                var subOrderDto = ObjectMapper.Map<SubOrder, SubOrderDto>(subOrder);

                subOrderDto.ProductDto = productDtos.TryGetValue(
                    subOrder.ProductId ?? Guid.Empty,
                    out var productDto
                )
                    ? productDto
                    : null;

                return subOrderDto;
            })
            .ToList();

        return orderDto;
    }

    [Authorize(ClientPortalPermissions.Orders.OrderDetails)]
    public async Task<OrderDetailsDto> GetOrderDetailsByIdAsync(Guid orderId)
    {
        var orderQuery =
            from order in await Repository.GetQueryableAsync()
            join employee in await _employeeRepository.GetQueryableAsync()
                on order.EmployeeId equals employee.EmployeeId
            join customer in await _customerRepository.GetQueryableAsync()
                on order.CustomerId equals customer.Id
                into customerGroup
            from customer in customerGroup.DefaultIfEmpty()
            join stateProvince in await _stateProvinceRepository.GetQueryableAsync()
                on customer.StateProvinceId equals stateProvince.Id
                into stateProvinceGroup
            from stateProvince in stateProvinceGroup.DefaultIfEmpty()
            join country in await _countryRepository.GetQueryableAsync()
                on customer.CountryId equals country.Id
                into countryGroup
            from country in countryGroup.DefaultIfEmpty()
            where order.Id == orderId
            select new
            {
                Order = order,
                EmployeeName = employee.FirstName + " " + employee.LastName,
                CustomerName = customer != null ? customer.Name : null,
                CustomerId = customer != null ? customer.Id : Guid.Empty,
                CustomerAddress = customer != null
                    ? $"{customer.Address1}, {customer.City}, {customer.Zip}, {stateProvince.Name}, {country.Name}"
                    : null,
            };

        var orderResult = await orderQuery.AsNoTracking().FirstOrDefaultAsync();
        if (orderResult is null)
            throw new UserFriendlyException(_stringLocalizer["Order:NotFoundException"]);

        var subOrdersQuery =
            from subOrder in await _subOrderRepository.GetQueryableAsync()
            join product in await _productRepository.GetQueryableAsync()
                on subOrder.ProductId equals product.Id
            where subOrder.OrderId == orderId
            select new { SubOrder = subOrder, Product = product };

        var subOrdersResult = await subOrdersQuery.AsNoTracking().ToListAsync();

        var productIds = subOrdersResult.Select(s => s.Product.Id).ToList();
        var productDtos = await _productAppService.GetProductsByProductIdsAsync(
            productIds,
            PictureSizeType.Details
        );

        var phoneNumber = await GetCustomerPhoneNumberAsync(orderResult.CustomerId);

        var (paymentMethodsDisplay, hasCreditCardUsed, creditCardFee) =
            await GetPaymentDetailsAsync(orderId);
        var tipTypeName = await GetTipTypeNameAsync(orderResult.Order.TipValueTypeId);
        var discountType = await GetDiscountTypeAsync(
            orderResult.Order.OrderDiscount,
            subOrdersResult[0].SubOrder.DiscountId
        );

        var orderDetailsDto = new OrderDetailsDto
        {
            Order = ObjectMapper.Map<Order, OrderDto>(orderResult.Order),
            OrderedDate = orderResult.Order.CreationTime,
            EmployeeName = orderResult.EmployeeName,
            CustomerName = orderResult.CustomerName != null ? orderResult.CustomerName : null,
            CustomerAddress = orderResult.CustomerAddress,
            CustomerPhoneNumber = phoneNumber,
            SubOrders = subOrdersResult
                .GroupBy(result => result.SubOrder.Id)
                .Select(group => ObjectMapper.Map<SubOrder, SubOrderDto>(group.First().SubOrder))
                .ToList(),
            Products = productDtos.ToList(),
            TotalItemsInCart = subOrdersResult
                .Select(result => result.SubOrder.Id)
                .Distinct()
                .Count(),
            SubTotal = subOrdersResult.Select(result => result.SubOrder.SubTotal).Sum(),
            DeliveryFeeTotal = orderResult.Order.DeliveryTotal,
            DiscountTotal = orderResult.Order.OrderDiscount,
            TaxTotal = orderResult.Order.TaxAmount,
            AmountPaid = orderResult.Order.PaidAmount,
            AmountDue = orderResult.Order.OrderTotal - orderResult.Order.PaidAmount,
            PaymentMethods = paymentMethodsDisplay,
            CreditCardFee = creditCardFee,
            TipAmount = orderResult.Order.TipAmount,
            TipType = tipTypeName,
            HasUsedCreditCard = hasCreditCardUsed,
            DiscountType = discountType,
        };

        return orderDetailsDto;
    }

    private async Task<string?> GetCustomerPhoneNumberAsync(Guid customerId)
    {
        if (customerId == Guid.Empty)
            return null;

        var phoneDirectories = await _phoneDirectoryRepository.GetQueryableAsync();
        return await phoneDirectories
            .Where(pd => pd.EntityId == customerId && pd.IsPrimary)
            .Select(pd => pd.PhoneNumber)
            .AsNoTracking()
            .FirstOrDefaultAsync();
    }

    private async Task<string?> GetCustomerEmailAsync(Guid customerId)
    {
        var emailDirectories = await _emailDirectoryRepository.GetQueryableAsync();
        return await emailDirectories
            .Where(pd => pd.EntityId == customerId && pd.IsPrimary)
            .Select(pd => pd.Email)
            .AsNoTracking()
            .FirstOrDefaultAsync();
    }

    private async Task<(
        string MethodsDisplay,
        bool HasCard,
        decimal CardFee
    )> GetPaymentDetailsAsync(Guid orderId)
    {
        var paymentHistories = await _paymentHistoryRepository.GetQueryableAsync();
        var orderPayments = await paymentHistories
            .Where(p => p.OrderId == orderId)
            .AsNoTracking()
            .ToListAsync();

        var paymentMethodValues = orderPayments.Select(p => p.PaymentMethod).Distinct().ToList();
        var paymentMethodNames = paymentMethodValues
            .Select(p => Enum.GetName(typeof(PaymentMethod), p))
            .Where(name => !string.IsNullOrEmpty(name))
            .ToList();

        var hasCard = orderPayments.Any(p => p.PaymentMethod == PaymentMethod.Card);
        var cardFee = orderPayments
            .Where(p => p.PaymentMethod == PaymentMethod.Card)
            .Sum(p => p.PaymentMethodAdditionalFee);

        return (string.Join(", ", paymentMethodNames), hasCard, cardFee);
    }

    private async Task<string?> GetTipTypeNameAsync(Guid? tipTypeId)
    {
        if (tipTypeId is null)
            return null;
        var tipValue = await _valueAppService.GetAsync(tipTypeId.Value);
        return tipValue.Name;
    }

    private async Task<string?> GetDiscountTypeAsync(decimal orderDiscount, Guid? discountId)
    {
        if (orderDiscount <= 0)
            return null;

        if (discountId is null)
            return DiscountApplicationType.Customer.ToString();

        var discount = await _discountAppService.GetAsync(discountId.Value);
        return discount.DiscountApplicationType.ToString();
    }

    public async Task<OrderDto> ReOrderAsync(Guid orderId, ReOrderDto reOrderDto)
    {
        var orderQuery = await Repository.GetQueryableAsync();
        var order = await orderQuery
            .AsNoTracking()
            .Include(x => x.SubOrders)
            .FirstOrDefaultAsync(x => x.Id == orderId);

        if (order is null)
            throw new UserFriendlyException(_stringLocalizer["Order:NotFoundException"]);

        if (order.IsGiftCardOrder)
            throw new UserFriendlyException(_stringLocalizer["Order:GiftCardCanNotBeReOrdered"]);

        var newCreateUpdateOrderDto = new CreateUpdateOrderDto
        {
            OrderTotal = order.SubOrders.Sum(x => x.SubTotal),
            DeliveryFeeTotal = order.DeliveryTotal,
            OrderDiscount = 0,
            DiscountCodeId = null,
            IsPartialPaymentAllowed = order.IsPartialPaymentAllowed,
            TipAmount = 0,
            PaidAmount = 0,
            TaxAmount = 0,
            ShopId = order.ShopId,
            CustomerId = order.CustomerId,
            OrderType = order.OrderType,
            OrderStatus = OrderStatus.Abandoned,
            PaymentStatus = PaymentStatus.Unpaid,
            DeliveryStatus = OrderDeliveryStatus.ToBeDelivered,
            CreateUpdateSubOrderDtos = order
                .SubOrders.Select(subOrder => new CreateUpdateSubOrderDto
                {
                    ProductId = subOrder.ProductId!.Value,
                    Qty = subOrder.Qty,
                    UnitPrice = subOrder.UnitPrice,
                    SubTotal = subOrder.SubTotal,
                    PriceType = subOrder.PriceType,
                    DiscountAmount = 0,
                    DeliveryFee = 0,
                    DeliveryCategory = null,
                    DeliveryStatus = SubOrderDeliveryStatus.ToBeDelivered,
                    RecipientId = null,
                    GiftCardExpireDate = null,
                    OrderDetails = subOrder.OrderDetails,
                })
                .ToList(),
            EmployeeId = reOrderDto.EmployeeId,
            IsGiftCardOrder = false,
        };

        var orderDto = await CreateAsync(newCreateUpdateOrderDto);
        return orderDto;
    }

    [Authorize(ClientPortalPermissions.Orders.Default)]
    public async Task<OrderDto> GetOrderWithSubOrderDetailsAsync(Guid orderId)
    {
        var orderQuery = await Repository.GetQueryableAsync();
        var order = await orderQuery
            .AsNoTracking()
            .Include(o => o.SubOrders)
            .ThenInclude(so => so.Personalizations)
            .Include(o => o.SubOrders)
            .ThenInclude(so => so.Product)
            .Include(o => o.SubOrders)
            .ThenInclude(so => so.Recipient)
            .Include(o => o.SubOrders)
            .ThenInclude(so => so.DeliveryDetail)
            .FirstOrDefaultAsync(o => o.Id == orderId);

        if (order is null)
            throw new UserFriendlyException(_stringLocalizer["Order:NotFoundException"]);

        var productIds = order
            .SubOrders.Where(e => e.ProductId.HasValue)
            .Select(x => x.ProductId!.Value)
            .ToList();
        var orderedProductDtos = await _productAppService.GetProductsByProductIdsAsync(
            productIds,
            PictureSizeType.Thumbnail
        );

        DiscountDto? discountDto = null;
        if (order.DiscountCodeId.HasValue)
        {
            discountDto = await _discountAppService.GetAsync(order.DiscountCodeId.Value);
        }

        var orderDto = ObjectMapper.Map<Order, OrderDto>(order);
        orderDto.SubOrderDtos = [];
        orderDto.DiscountDto = discountDto;

        foreach (var subOrder in order.SubOrders)
        {
            var subOrderDto = ObjectMapper.Map<SubOrder, SubOrderDto>(subOrder);
            subOrderDto.RecipientPersonalizations = ObjectMapper.Map<
                List<RecipientPersonalization>,
                List<RecipientPersonalizationDto>
            >(subOrder.Personalizations);

            subOrderDto.ProductDto = orderedProductDtos.FirstOrDefault(x =>
                x.Id == subOrder.ProductId
            );

            subOrderDto.RecipientDto = ObjectMapper.Map<Recipient, RecipientDto>(
                subOrder.Recipient!
            );

            subOrderDto.DeliveryDetailDto = ObjectMapper.Map<
                DeliveryDetail,
                RecipientDeliveryDetailDto
            >(subOrder.DeliveryDetail!);

            orderDto.SubOrderDtos.Add(subOrderDto);
        }

        return orderDto;
    }

    [CustomAuthorize(
        ClientPortalPermissions.Orders.CreateRedeliveryOrder,
        ClientPortalPermissions.Orders.CreateReplacementOrder
    )]
    public async Task<OrderDto> ReOrderForCancelledOrderAsync(Guid orderId, OrderType orderType)
    {
        var existingOrder = await (await Repository.GetQueryableAsync()).FirstOrDefaultAsync(c =>
            c.Id == orderId
        );

        if (existingOrder is null)
            throw new UserFriendlyException(_stringLocalizer["Order:NotFoundException"]);

        var subOrders = await _subOrderRepository.GetListAsync(x => x.OrderId == orderId);

        if (subOrders.Count <= 0)
            throw new UserFriendlyException(_stringLocalizer["Order:NoUnDeliveredSubOrders"]);

        decimal subOrderTotal = subOrders.Sum(c => c.SubTotal);
        Order newOrder = CreateNewOrderByUnDeliveredOrder(existingOrder, subOrderTotal, orderType);

        using (var unitOfWork = _unitOfWorkManager.Begin())
        {
            newOrder = await Repository.InsertAsync(newOrder);

            var newSubOrders = CreateNewSubOrderByUnDeliveredItems(subOrders, newOrder.Id);
            var deliveryIds = newSubOrders
                .Where(c => c.DeliveryDetailId.HasValue)
                .Select(c => c.DeliveryDetailId)
                .Distinct()
                .ToList();
            if (deliveryIds.Count > 0)
                newSubOrders = await HandleSubOrderDeliveryDetailsAsync(newSubOrders, deliveryIds);

            await _subOrderRepository.InsertManyAsync(newSubOrders);

            existingOrder.OrderStatus = OrderStatus.Complete;
            await unitOfWork.CompleteAsync();
        }

        return ObjectMapper.Map<Order, OrderDto>(newOrder);
    }

    private async Task<List<SubOrder>> HandleSubOrderDeliveryDetailsAsync(
        List<SubOrder> newSubOrders,
        List<Guid?> deliveryIds
    )
    {
        var existingDeliveryDetails = await _deliveryDetailRepository.GetListAsync(x =>
            deliveryIds.Contains(x.Id)
        );

        foreach (var existingDeliveryDetail in existingDeliveryDetails)
        {
            var newDeliveryDetail = new DeliveryDetail
            {
                TenantId = existingDeliveryDetail.TenantId,
                DeliveryFromDate = existingDeliveryDetail.DeliveryFromDate,
                DeliveryToDate = existingDeliveryDetail.DeliveryToDate,
                DeliveryFeeType = existingDeliveryDetail.DeliveryFeeType,
                DeliveryType = existingDeliveryDetail.DeliveryType,
                DeliveryZoneId = existingDeliveryDetail.DeliveryZoneId,
                FulfillingStoreId = existingDeliveryDetail.FulfillingStoreId,
                SpecialInstruction = existingDeliveryDetail.SpecialInstruction,
                DeliveryFee = existingDeliveryDetail.DeliveryFee,
                RelayFee = existingDeliveryDetail.RelayFee,
                WireServiceId = existingDeliveryDetail.WireServiceId,
                HeadquarterCode = existingDeliveryDetail.HeadquarterCode,
                CustomerId = existingDeliveryDetail.CustomerId,
                PickedUpBy = existingDeliveryDetail.PickedUpBy,
                PickupLocationId = existingDeliveryDetail.PickupLocationId,
                PersonPickingUp = existingDeliveryDetail.PersonPickingUp,
                IsPickedUp = existingDeliveryDetail.IsPickedUp,
                DeliveryTimeHour = existingDeliveryDetail.DeliveryTimeHour,
                DeliveryTimeMinute = existingDeliveryDetail.DeliveryTimeMinute,
                DeliveryTimeType = existingDeliveryDetail.DeliveryTimeType,
                IsTimeRequired = existingDeliveryDetail.IsTimeRequired,
            };

            newDeliveryDetail = await _deliveryDetailRepository.InsertAsync(newDeliveryDetail);

            var newSubOrder = newSubOrders.FirstOrDefault(c =>
                c.DeliveryDetailId == existingDeliveryDetail.Id
            );
            if (newSubOrder != null)
                newSubOrder.DeliveryDetailId = newDeliveryDetail.Id;
        }

        return newSubOrders;
    }

    private static List<SubOrder> CreateNewSubOrderByUnDeliveredItems(
        List<SubOrder> unDeliveredSubOrders,
        Guid newOrderId
    )
    {
        return unDeliveredSubOrders
            .Select(subOrder => new SubOrder
            {
                ProductId = subOrder.ProductId,
                Qty = subOrder.Qty,
                UnitPrice = subOrder.UnitPrice,
                SubTotal = subOrder.SubTotal,
                RecipientId = subOrder.RecipientId,
                DeliveryDetailId = subOrder.DeliveryDetailId,
                SpecialInstruction = subOrder.SpecialInstruction,
                IsLock = subOrder.IsLock,
                DeliveryFrom = subOrder.DeliveryFrom,
                DeliveryTo = subOrder.DeliveryTo,
                CardMsg = subOrder.CardMsg,
                SlotId = subOrder.SlotId,
                ZoneId = subOrder.ZoneId,
                IsTimeRequired = subOrder.IsTimeRequired,
                PriceType = subOrder.PriceType,
                DeliveryCategory = subOrder.DeliveryCategory,
                DeliveryStatus = SubOrderDeliveryStatus.ToBeDelivered,
                IsCheckout = subOrder.IsCheckout,
                DeliveryFee = subOrder.DeliveryFee,
                DiscountAmount = subOrder.DiscountAmount,
                GiftCardExpireDate = subOrder.GiftCardExpireDate,
                OrderDetails = subOrder.OrderDetails,
                OrderId = newOrderId,
                DeliveryTimeType = subOrder.DeliveryTimeType,
                DiscountId = subOrder.DiscountId,
                RelayFee = subOrder.RelayFee,
                ShopId = subOrder.ShopId,
                PickupPersonName = subOrder.PickupPersonName,
                PickupTime = subOrder.PickupTime,
                OccasionTypeValueId = subOrder.OccasionTypeValueId,
                CreditReasonValueId = subOrder.CreditReasonValueId,
                SaleTypeId = subOrder.SaleTypeId,
                CancelReasonValueId = subOrder.CancelReasonValueId,
                ReplaceReasonValueId = subOrder.ReplaceReasonValueId,
                IsWillPickup = subOrder.IsWillPickup,
                IsCarryOut = subOrder.IsCarryOut,
                WireOrderId = subOrder.WireOrderId,
                RetryNumber = subOrder.RetryNumber,
                CutOffFee = subOrder.CutOffFee,
                ExpressFee = subOrder.ExpressFee,
                WireOutFee = subOrder.WireOutFee,
                TimeReqFee = subOrder.TimeReqFee,
                SundryFee = subOrder.SundryFee,
                WeddingFee = subOrder.WeddingFee,
                SalesTax = subOrder.SalesTax,
                IsWireServiceOrder = subOrder.IsWireServiceOrder,
                TenantId = subOrder.TenantId,
                DeliveredDate = subOrder.DeliveredDate,
                OccasionCode = subOrder.OccasionCode,
            })
            .ToList();
    }

    private static Order CreateNewOrderByUnDeliveredOrder(
        Order existingOrder,
        decimal orderTotal,
        OrderType orderType
    )
    {
        return new Order
        {
            OrderTotal = orderTotal,
            DeliveryTotal = existingOrder.DeliveryTotal,
            OrderDiscount = existingOrder.OrderDiscount,
            DiscountCodeId = existingOrder.DiscountCodeId,
            IsPartialPaymentAllowed = existingOrder.IsPartialPaymentAllowed,
            TipAmount = existingOrder.TipAmount,
            PaidAmount = existingOrder.PaidAmount,
            TaxAmount = existingOrder.TaxAmount,
            ShopId = existingOrder.ShopId,
            CustomerId = existingOrder.CustomerId,
            OrderType = orderType,
            OrderStatus = OrderStatus.InProgress,
            PaymentStatus = PaymentStatus.Paid,
            DeliveryStatus = OrderDeliveryStatus.ToBeDelivered,
            EmployeeId = existingOrder.EmployeeId,
            IsGiftCardOrder = existingOrder.IsGiftCardOrder,
            ParentOrderId = existingOrder.Id,
            CurrentStoreId = existingOrder.CurrentStoreId,
            CancelSaleReasonValueId = existingOrder.CancelSaleReasonValueId,
            TenantId = existingOrder.TenantId,
            ReviewStatus = existingOrder.ReviewStatus,
            ReviewType = existingOrder.ReviewType,
            IsActive = existingOrder.IsActive,
            TipValueTypeId = existingOrder.TipValueTypeId,
            WireServiceOrderId = existingOrder.WireServiceOrderId,
            WireServiceType = existingOrder.WireServiceType,
            ReplacementReasonValueId = existingOrder.ReplacementReasonValueId,
            AdditionalComment = existingOrder.AdditionalComment,
            CanceledDateTime = existingOrder.CanceledDateTime,
        };
    }

    [Authorize(ClientPortalPermissions.Reports.SalesComparisonByDateRangeReport)]
    public async Task<List<SubOrderControlListDto>> GenerateProductSalesComparisonsReportAsync(
        FilterPagedAndSortedOrderControlListResultRequestDto input
    )
    {
        IQueryable<SubOrderControlListDto> query =
            await BuildProductSalesComparisonsReportQueryAsync(input);

        var orderItems = await query.AsNoTracking().ToListAsync();

        return orderItems
            .GroupBy(c => new { c.DeliveredDate, c.ProductCode })
            .Select(c =>
            {
                var item = c.First();
                decimal totalUnitPrice = Math.Round(c.Sum(d => d.Amount), 2);
                int totalUnits = c.Count();
                decimal avgUnitPrice = Math.Round(totalUnitPrice / totalUnits, 2);

                return new SubOrderControlListDto
                {
                    ProductCode = c.Key.ProductCode,
                    ProductName = item.ProductName,
                    ProductDescription = item.ProductDescription,
                    ProductId = item.ProductId,
                    SalesRepresentative = string.Empty,
                    TotalUnitPrice = totalUnitPrice,
                    TotalUnits = totalUnits,
                    AvgUnitPrice = avgUnitPrice,
                    DeliveredDate = c.Key.DeliveredDate,
                };
            })
            .OrderBy(c => c.ProductCode)
            .ToList();
    }

    private async Task<
        IQueryable<SubOrderControlListDto>
    > BuildProductSalesComparisonsReportQueryAsync(
        FilterPagedAndSortedOrderControlListResultRequestDto input
    )
    {
        var orderQueryable = await Repository.GetQueryableAsync();
        var subOrderQueryable = await _subOrderRepository.GetQueryableAsync();
        var productQueryable = await _productRepository.GetQueryableAsync();
        var storesQueryable = await _storeRepository.GetQueryableAsync();

        return from order in orderQueryable.AsNoTracking()
            join subOrder in subOrderQueryable on order.Id equals subOrder.OrderId
            join product in productQueryable on subOrder.ProductId equals product.Id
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
                    input.ProductTypes.Count <= 0
                    || input.ProductTypes.Contains(product.ProductTypeValueId)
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
                && (
                    input.Stores.Count <= 0
                    || (
                        order.CurrentStoreId.HasValue
                        && input.Stores.Contains(order.CurrentStoreId.Value)
                    )
                )
            select new SubOrderControlListDto
            {
                OrderNumber = order.OrderNumber,
                SalesRepresentative = string.Empty,
                ProductName = product.Name,
                ProductId = product.Id,
                ProductCode = product.ProductCode,
                ProductDescription = product.Description,
                Amount = subOrder.SubTotal,
                OrderDate = order.CreationTime,
                UnitPrice = subOrder.UnitPrice,
                Quantity = subOrder.Qty,
                DeliveredDate = subOrder.DeliveredDate,
            };
    }

    [Authorize(ClientPortalPermissions.Reports.ProductSalesAnalysisReport)]
    public async Task<List<SubOrderControlListDto>> GenerateProductSalesByOrderPlacementReportAsync(
        FilterPagedAndSortedOrderControlListResultRequestDto input
    )
    {
        IQueryable<SubOrderControlListDto> query =
            await BuildProductSalesByOrderPlacementReportQueryAsync(input);

        var orderItems = await query.AsNoTracking().ToListAsync();

        return orderItems
            .GroupBy(c => new
            {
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

                Guid productDepartmentId =
                    input.ReportCategory == ReportCategory.Details
                        ? item.ProductTypeValueId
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
    > BuildProductSalesByOrderPlacementReportQueryAsync(
        FilterPagedAndSortedOrderControlListResultRequestDto input
    )
    {
        var orderTypes = GetOrderTypesBySalesTypes(input.SalesTypes);
        var orderQueryable = await Repository.GetQueryableAsync();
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
                    input.ProductTypes.Count <= 0
                    || input.ProductTypes.Contains(product.ProductTypeValueId)
                )
                && (
                    input.ProductDepartments.Count <= 0
                    || (
                        product.DepartmentValueId.HasValue
                        && input.ProductDepartments.Contains(product.DepartmentValueId.Value)
                    )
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
    public async Task<List<SubOrderControlListDto>> GenerateProductTypeComparisonsReportAsync(
        FilterPagedAndSortedOrderControlListResultRequestDto input
    )
    {
        var query = await BuildProductTypeComparisonsReportQueryAsync(input);

        var orderItems = await query.AsNoTracking().ToListAsync();

        return orderItems
            .GroupBy(c => new
            {
                c.DeliveredDate,
                GroupingKey = input.ReportCategory == ReportCategory.Summary
                    ? c.ProductTypeValueId.ToString()
                    : c.ProductCode,
            })
            .Select(c =>
            {
                var item = c.First();
                string? productCode =
                    input.ReportCategory == ReportCategory.Summary
                        ? string.Empty
                        : c.Key.GroupingKey;

                Guid productTypeId =
                    input.ReportCategory == ReportCategory.Details
                        ? item.ProductTypeValueId
                        : new Guid(c.Key.GroupingKey);

                decimal totalUnitPrice = Math.Round(c.Sum(d => d.Amount), 2);
                int totalUnits = c.Count();
                decimal avgUnitPrice = Math.Round(totalUnitPrice / totalUnits, 2);

                return new SubOrderControlListDto
                {
                    ProductTypeValueId = productTypeId,
                    ProductTypeValueName = item.ProductTypeValueName,
                    ProductCode = productCode ?? string.Empty,
                    ProductName = item.ProductName,
                    ProductDescription = item.ProductDescription,
                    ProductId = item.ProductId,
                    TotalUnitPrice = totalUnitPrice,
                    TotalUnits = totalUnits,
                    AvgUnitPrice = avgUnitPrice,
                    DeliveredDate = c.Key.DeliveredDate,
                };
            })
            .OrderBy(c => c.ProductTypeValueName)
            .ToList();
    }

    private async Task<
        IQueryable<SubOrderControlListDto>
    > BuildProductTypeComparisonsReportQueryAsync(
        FilterPagedAndSortedOrderControlListResultRequestDto input
    )
    {
        var orderQueryable = await Repository.GetQueryableAsync();
        var subOrderQueryable = await _subOrderRepository.GetQueryableAsync();
        var productQueryable = await _productRepository.GetQueryableAsync();
        var valueQueryable = await _valueRepository.GetQueryableAsync();
        var storesQueryable = await _storeRepository.GetQueryableAsync();

        return from order in orderQueryable.AsNoTracking()
            join subOrder in subOrderQueryable on order.Id equals subOrder.OrderId
            join product in productQueryable on subOrder.ProductId equals product.Id
            join productType in valueQueryable on product.ProductTypeValueId equals productType.Id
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
                && (input.Stores.Count <= 0 || input.Stores.Contains(originalStore.Id))
                && (
                    input.ProductTypes.Count <= 0
                    || input.ProductTypes.Contains(product.ProductTypeValueId)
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
            select new SubOrderControlListDto
            {
                OrderNumber = order.OrderNumber,
                ProductName = product.Name,
                ProductId = product.Id,
                ProductCode = product.ProductCode,
                ProductDescription = product.Description,
                Amount = subOrder.SubTotal,
                OrderDate = order.CreationTime,
                UnitPrice = subOrder.SubTotal,
                Quantity = subOrder.Qty,
                DeliveredDate = subOrder.DeliveredDate,
                ProductTypeValueId = productType.Id,
                ProductTypeValueName = productType.Name,
            };
    }

    [Authorize(ClientPortalPermissions.Reports.ProductSalesAnalysisReport)]
    public async Task<List<SubOrderControlListDto>> GenerateCustomerSalePerformanceReportAsync(
        FilterPagedAndSortedOrderControlListResultRequestDto filterParams
    )
    {
        IQueryable<SubOrderControlListDto> query =
            await BuildCustomerSalePerformanceReportQueryAsync(filterParams);

        var orderItems = await query.AsNoTracking().ToListAsync();

        var groupedItems = orderItems
            .GroupBy(c => new { c.DeliveredDate, c.CustomerId })
            .Select(c =>
            {
                var item = c.First();
                decimal totalUnitPrice = Math.Round(c.Sum(d => d.Amount), 2);
                int totalUnits = c.Count();
                decimal avgUnitPrice = Math.Round(totalUnitPrice / totalUnits, 2);

                return new SubOrderControlListDto
                {
                    CustomerId = c.Key.CustomerId,
                    CustomerName = item.CustomerName,
                    TotalUnitPrice = totalUnitPrice,
                    TotalUnits = totalUnits,
                    AvgUnitPrice = avgUnitPrice,
                    DeliveredDate = c.Key.DeliveredDate,
                };
            })
            .ToList();

        if (filterParams.NumberToRank.HasValue)
        {
            var topGroupedCustomers = groupedItems
                .GroupBy(c => c.CustomerId)
                .Select(c =>
                {
                    return new SubOrderControlListDto
                    {
                        TotalUnitPrice = c.Sum(d => d.TotalUnitPrice),
                        CustomerId = c.Key,
                    };
                })
                .OrderByDescending(c => c.TotalUnitPrice)
                .Take(filterParams.NumberToRank.Value)
                .Select(c => c.CustomerId)
                .ToList();

            groupedItems = groupedItems
                .Where(c => topGroupedCustomers.Contains(c.CustomerId))
                .ToList();
        }

        return groupedItems;
    }

    public async Task<bool> UnassignUserFromOrderIfExistsAsync(Guid userId)
    {
        var order = await Repository.FindAsync(e => e.AssignedUserId == userId);

        if (order is null)
        {
            return false;
        }

        order.AssignedUserId = null;
        await Repository.UpdateAsync(order);

        return true;
    }

    public async Task AssignUserToOrderAsync(Guid orderId, Guid userId)
    {
        var order = await Repository.GetAsync(orderId);
        if (order.AssignedUserId == userId)
        {
            return;
        }

        var existingOrder = await Repository.FindAsync(e => e.AssignedUserId == userId);
        if (existingOrder is not null)
        {
            existingOrder.AssignedUserId = null;
            await Repository.UpdateAsync(existingOrder);
        }

        order.AssignedUserId = userId;
        order.AssignedDateTime = _clock.Now;
        await Repository.UpdateAsync(order);
    }

    [Authorize(ClientPortalPermissions.Orders.LockedOrder)]
    public async Task<PagedResultDto<LockedOrderDto>> GetLockedOrdersAsync(
        PagedAndSortedResultRequestDto input
    )
    {
        var sortMapping = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "orderNumber", "OrderNumber" },
            { "storeName", "CurrentStore.StoreName" },
            { "assignedUserName", "AssignedUser.UserName" },
            { "assignedTime", "AssignedDateTime" },
            { "creationTime", "CreationTime" },
        };

        var sortBy = "CreationTime asc";
        if (!string.IsNullOrEmpty(input.Sorting))
        {
            var parts = input.Sorting.Split(' ');
            var dtoProperty = parts[0];
            var direction = parts.Length > 1 ? parts[1] : "asc";

            if (sortMapping.TryGetValue(dtoProperty, out var entityProperty))
            {
                sortBy = $"{entityProperty} {direction}";
            }
        }

        var query = (await Repository.GetQueryableAsync())
            .Where(e => e.AssignedUserId != null)
            .Include(e => e.AssignedUser)
            .Include(e => e.CurrentStore)
            .OrderBy(sortBy)
            .Select(e => new LockedOrderDto
            {
                Id = e.Id,
                OrderNumber = e.OrderNumber,
                AssignedUserName = e.AssignedUser!.UserName,
                AssignedTime = e.AssignedDateTime,
                StoreCode = e.CurrentStore!.StoreCode,
                StoreName = e.CurrentStore.StoreName,
            });

        var totalCount = await query.CountAsync();
        var items = await query
            .AsNoTracking()
            .Skip(input.SkipCount)
            .Take(input.MaxResultCount)
            .ToListAsync();

        return new PagedResultDto<LockedOrderDto>(totalCount, items);
    }

    [Authorize(ClientPortalPermissions.Orders.LockedOrder)]
    public async Task UnassignUserFromOrdersAsync(Guid[] orderIds)
    {
        var orders = await Repository.GetListAsync(e => orderIds.Contains(e.Id));
        orders.ForEach(order =>
        {
            order.AssignedUserId = null;
        });

        await Repository.UpdateManyAsync(orders);
    }

    private async Task<
        IQueryable<SubOrderControlListDto>
    > BuildCustomerSalePerformanceReportQueryAsync(
        FilterPagedAndSortedOrderControlListResultRequestDto filterParams
    )
    {
        var orderQueryable = await Repository.GetQueryableAsync();
        var subOrderQueryable = await _subOrderRepository.GetQueryableAsync();
        var customerQueryable = await _customerRepository.GetQueryableAsync();

        orderQueryable = orderQueryable.ApplyCustomerFilters(filterParams);
        subOrderQueryable = subOrderQueryable.ApplySubOrderDeliveredDateFilters(filterParams);

        return from order in orderQueryable.AsNoTracking()
            join subOrder in subOrderQueryable on order.Id equals subOrder.OrderId
            join customer in customerQueryable
                on order.CustomerId equals customer.Id
                into customerGroup
            from customer in customerGroup.DefaultIfEmpty()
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
            };
    }

    public async Task<OrderDto> PlaceRefundOrderAsync(Guid orderId)
    {
        var orderQuery = await Repository.GetQueryableAsync();
        var order = await orderQuery
            .AsNoTracking()
            .Include(o => o.SubOrders)
            .FirstOrDefaultAsync(o => o.Id == orderId);

        if (order is null)
            throw new UserFriendlyException(_stringLocalizer["Order:NotFoundException"]);

        var refundedOrderDto = await orderQuery
            .Where(o => o.ParentOrderId == orderId)
            .Select(x => ObjectMapper.Map<Order, OrderDto>(x))
            .FirstOrDefaultAsync();

        if (
            refundedOrderDto is not null
            && (
                refundedOrderDto.OrderType == OrderType.IVCR
                || refundedOrderDto.OrderType == OrderType.SWCR
            )
        )
            return refundedOrderDto;

        var anyCashPayment = await _paymentHistoryRepository.AnyAsync(c =>
            c.OrderId == orderId && c.PaymentMethod == PaymentMethod.Cash
        );
        var newCreateUpdateOrderDto = ObjectMapper.Map<Order, CreateUpdateOrderDto>(order);
        newCreateUpdateOrderDto.OrderType =
            (order.OrderType == OrderType.SW && anyCashPayment) ? OrderType.SWCR : OrderType.IVCR;
        newCreateUpdateOrderDto.OrderStatus = OrderStatus.Hold;
        newCreateUpdateOrderDto.ParentOrderId = order.Id;

        var newOrderDto = await CreateAsync(newCreateUpdateOrderDto);
        await _financialTransactionAppService.CreateFinancialTransactionForCROrderAsync(
            newOrderDto
        );

        return newOrderDto;
    }

    [Authorize(ClientPortalPermissions.Orders.CreateAndEdit)]
    public async Task RefundOrderAsync(Guid orderId, RefundPaymentDto refundPaymentDto)
    {
        if (refundPaymentDto.PaymentMethod == PaymentMethod.HouseAccount)
        {
            if (refundPaymentDto.CustomerId is null)
                throw new UserFriendlyException(_stringLocalizer["Customer:NotFoundException"]);

            await _customerHouseAccountAppService.UpdateCustomerHouseAccountUnAppliedBalanceAsync(
                refundPaymentDto.CustomerId.Value,
                Math.Abs(refundPaymentDto.PaidAmount),
                false
            );
        }

        var createPaymentHistoryDto = ObjectMapper.Map<RefundPaymentDto, CreatePaymentHistoryDto>(
            refundPaymentDto
        );

        if (refundPaymentDto.PaymentMethod == PaymentMethod.Card)
        {
            var transaction = await _hpsCreditAppService.RefundAsync(refundPaymentDto);
            createPaymentHistoryDto.TransactionId = transaction.TransactionId;
        }

        await _paymentHistoryAppService.CreateAsync(createPaymentHistoryDto);
        await _paymentHistoryAppService.UpdatePaymentRefundStatusAsync(refundPaymentDto);

        var order = await GetAsync(orderId);
        if (
            refundPaymentDto.PaymentMethod != PaymentMethod.HouseAccount
            && order.DeliveryStatus == OrderDeliveryStatus.Delivered
            && order.OrderStatus == OrderStatus.Complete
        )
        {
            await _financialTransactionAppService.UpdateFinancialTransactionPaidAmountByOrderIdAsync(
                orderId,
                refundPaymentDto.PaidAmount,
                false
            );
        }

        await _orderNoteAppService.InsertOrderNoteForRefundAsync(refundPaymentDto);
    }

    [Authorize(ClientPortalPermissions.Orders.CreateAndEdit)]
    public async Task RefundCROrderAsync(Guid orderId, RefundPaymentDto refundPaymentDto)
    {
        var houseAccountPaymentHistory = await _paymentHistoryRepository.FirstOrDefaultAsync(c =>
            c.OrderId == refundPaymentDto.ParentOrderId
            && c.PaymentMethod == PaymentMethod.HouseAccount
        );
        if (houseAccountPaymentHistory != null)
        {
            if (refundPaymentDto.CustomerId is null)
                throw new UserFriendlyException(_stringLocalizer["Customer:NotFoundException"]);

            await _customerHouseAccountAppService.UpdateCustomerHouseAccountUnAppliedBalanceAsync(
                refundPaymentDto.CustomerId.Value,
                Math.Abs(houseAccountPaymentHistory.AmountCharged),
                false
            );
        }

        var createPaymentHistoryDto = ObjectMapper.Map<RefundPaymentDto, CreatePaymentHistoryDto>(
            refundPaymentDto
        );

        if (refundPaymentDto.OrderType != OrderType.SWCR)
        {
            var cardPaymentHistory = await _paymentHistoryRepository.FirstOrDefaultAsync(c =>
                c.OrderId == refundPaymentDto.ParentOrderId && c.PaymentMethod == PaymentMethod.Card
            );
            if (cardPaymentHistory is null)
                throw new UserFriendlyException(_stringLocalizer["Order:CardPaymentNullException"]);

            refundPaymentDto.PaymentHistoryId = cardPaymentHistory.Id;
            var transaction = await _hpsCreditAppService.RefundAsync(refundPaymentDto);
            createPaymentHistoryDto.TransactionId = transaction.TransactionId;
        }

        await _paymentHistoryAppService.CreateAsync(createPaymentHistoryDto);
        await _paymentHistoryAppService.UpdatePaymentRefundStatusForCROrdersAsync(refundPaymentDto);

        var order = await GetAsync(orderId);
        await _orderNoteAppService.InsertOrderNoteForRefundAsync(refundPaymentDto);
    }

    [Authorize(ClientPortalPermissions.Orders.CancelOrder)]
    public async Task CancelOrderAsync(Guid orderId, CancelOrderDto cancelOrderDto)
    {
        var query = await Repository.GetQueryableAsync();
        var order = await query.FirstOrDefaultAsync(x => x.Id == orderId);
        if (order is null)
            throw new UserFriendlyException(_stringLocalizer["Order:NotFoundException"]);

        order.OrderStatus =
            order.OrderType == OrderType.IVCR ? OrderStatus.Complete : cancelOrderDto.OrderStatus;
        order.CancelSaleReasonValueId = cancelOrderDto.CancelSaleReasonValueId;
        order.AdditionalComment = cancelOrderDto.AdditionalComment;
        if (order.CancelSaleReasonValueId.HasValue)
            order.CanceledDateTime = _clock.Now;

        await Repository.UpdateAsync(order);
    }

    [Authorize(ClientPortalPermissions.Orders.CreateReplacementOrder)]
    public async Task ReplacementOrderAsync(Guid orderId, ReplacementOrderDto replacementOrderDto)
    {
        var query = await Repository.GetQueryableAsync();
        var order = await query.FirstOrDefaultAsync(x => x.Id == orderId);
        if (order is null)
            throw new UserFriendlyException(_stringLocalizer["Order:NotFoundException"]);

        order.OrderStatus = OrderStatus.Cancelled;
        order.ReplacementReasonValueId = replacementOrderDto.ReplacementReasonValueId;
        order.AdditionalComment = replacementOrderDto.AdditionalComment;
        if (order.ReplacementReasonValueId.HasValue)
            order.CanceledDateTime = _clock.Now;

        await Repository.UpdateAsync(order);
    }

    public async Task UpdateOrderStatusForDeliveryProblemAsync(Guid orderId)
    {
        var query = await Repository.GetQueryableAsync();
        var order = await query.Include(x => x.SubOrders).FirstOrDefaultAsync(x => x.Id == orderId);
        if (order is null)
            throw new UserFriendlyException(_stringLocalizer["Order:NotFoundException"]);

        order.OrderStatus = OrderStatus.Cancelled;
        foreach (var item in order.SubOrders)
        {
            item.DeliveryStatus = SubOrderDeliveryStatus.Failed;
        }

        await Repository.UpdateAsync(order);
    }

    public async Task UpdateOrderPaymentStatusAsync(Guid orderId)
    {
        var order = await Repository.FirstOrDefaultAsync(x => x.Id == orderId);
        if (order is null)
            throw new UserFriendlyException(_stringLocalizer["Order:NotFoundException"]);

        var financialTransaction = await _financialTransactionRepository.GetAsync(f =>
            f.OrderId == orderId
        );
        if (financialTransaction is null)
        {
            throw new UserFriendlyException(
                _stringLocalizer["BatchHouseAccountPayment:FinancialTransactionNotFound"]
            );
        }

        var paymentHistory = new PaymentHistory
        {
            PaymentMethod = PaymentMethod.Cash,
            AmountCharged = order.OrderTotal,
            OrderId = order.Id,
        };

        order.PaymentStatus = PaymentStatus.Paid;
        financialTransaction.PaidAmount = order.OrderTotal;

        await Repository.UpdateAsync(order);
        await _paymentHistoryRepository.InsertAsync(paymentHistory);
        await _financialTransactionRepository.UpdateAsync(financialTransaction);
    }

    private async Task UpdateOrderAndReviewStatus(Order order)
    {
        var deliveryDetail = await GetDeliveryDetailForSubOrder(order);
        var employee = await _employeeAppService.GetEmployeeByEmployeeIdAsync(order.EmployeeId);

        var isEmployeeReviewOrder = false;
        if (employee is not null)
            isEmployeeReviewOrder = employee.IsEmployeeOrderReview;

        var hasFilteredSubOrder = false;
        order.SubOrders.ForEach(s =>
        {
            if (s.OccasionCode == OccasionCode.Hospital || s.OccasionCode == OccasionCode.Funeral)
            {
                s.DesignStatus = DesignStatus.Review;
            }
            if (
                s.OccasionCode == OccasionCode.Hospital
                || s.OccasionCode == OccasionCode.Funeral
                || deliveryDetail?.DeliveryType == Deliveries.DeliveryType.Fringe
                || isEmployeeReviewOrder
            )
            {
                hasFilteredSubOrder = true;
            }
        });

        var isReviewRequired =
            order.ReviewType == ReviewType.SpecialHandling
            || order.ReviewType == ReviewType.FraudCheck;

        var hasWillCallOrRecipientOrder = order.SubOrders.Any(x =>
            x.DeliveryCategory != DeliveryCategory.CarryOut
        );
        if (hasWillCallOrRecipientOrder && (hasFilteredSubOrder || isReviewRequired))
        {
            order.OrderStatus = OrderStatus.Review;
            order.ReviewStatus = ReviewStatus.Pending;
        }
    }

    private async Task<DeliveryDetail?> GetDeliveryDetailForSubOrder(Order order)
    {
        var subOrderWithDeliveryDetail = order.SubOrders.FirstOrDefault(x =>
            x.DeliveryDetailId.HasValue
        );

        if (subOrderWithDeliveryDetail is not null)
        {
            return await _deliveryDetailRepository.FirstOrDefaultAsync(d =>
                d.Id == subOrderWithDeliveryDetail.DeliveryDetailId
            );
        }

        return null;
    }

    public async Task ReleaseOrdersAsync(List<Guid> orderIds, CategoryType categoryType)
    {
        if (categoryType == CategoryType.UnapprovedCreditCards)
        {
            await HandleUnapprovedCreditCardsAsync(orderIds);
            return;
        }

        var orders = await LoadOrdersWithSubOrdersAsync(orderIds);

        foreach (var order in orders)
        {
            if (
                categoryType is CategoryType.DeliveryProblems or CategoryType.CustomerServiceProblem
            )
            {
                await ReOrderForCancelledOrderAsync(order.Id, order.OrderType);
            }
            else
            {
                UpdateOrderStatusBasedOnSubOrders(order);
                SetReviewStatusIfApplicable(order, categoryType);

                var updateDto = CreateUpdateOrderStatusDto(order);
                await UpdateOrderStatusAsync(order.Id, updateDto, isOrderReleased: true);
            }
        }
    }

    [Authorize(ClientPortalPermissions.Orders.Default)]
    public async Task UpdateOrderStatusToRejectAsync(Guid orderId, string message)
    {
        await _wireServiceSyncOrderService.RejectWireServiceOrderAsync(orderId, message);
    }

    private async Task HandleUnapprovedCreditCardsAsync(List<Guid> orderIds)
    {
        var creditCardOrders = await _unApprovedCCOrderRepository.GetListAsync(cc =>
            orderIds.Contains(cc.OrderId)
        );
        if (creditCardOrders.Any())
        {
            await _unApprovedCCOrderRepository.DeleteManyAsync(
                creditCardOrders.Select(c => c.Id).ToList()
            );
        }
    }

    private async Task<List<Order>> LoadOrdersWithSubOrdersAsync(List<Guid> orderIds)
    {
        var query = await Repository.GetQueryableAsync();
        return await query
            .Include(x => x.SubOrders)
            .Where(x => orderIds.Contains(x.Id))
            .ToListAsync();
    }

    private static void UpdateOrderStatusBasedOnSubOrders(Order order)
    {
        foreach (var subOrder in order.SubOrders)
        {
            order.OrderStatus =
                subOrder.DeliveryCategory == DeliveryCategory.CarryOut
                    ? OrderStatus.Complete
                    : OrderStatus.InProgress;
        }
    }

    private static void SetReviewStatusIfApplicable(Order order, CategoryType categoryType)
    {
        if (
            categoryType
            is CategoryType.HospitalOrdersForRoomVerification
                or CategoryType.FuneralTimeVerification
                or CategoryType.FringeOrders
                or CategoryType.SpecialHandlingOrders
                or CategoryType.FraudCheck
        )
        {
            order.ReviewStatus = ReviewStatus.Approved;
        }
    }

    private UpdateOrderStatusDto CreateUpdateOrderStatusDto(Order order) =>
        new()
        {
            OrderStatus = order.OrderStatus,
            DeliveryStatus = order.DeliveryStatus,
            PaymentStatus = order.PaymentStatus,
        };
}
