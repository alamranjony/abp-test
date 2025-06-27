using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Common;
using MAS.FloraFire.ClientPortal.Countries;
using MAS.FloraFire.ClientPortal.Customers;
using MAS.FloraFire.ClientPortal.Defaults;
using MAS.FloraFire.ClientPortal.Discounts;
using MAS.FloraFire.ClientPortal.EmailDirectories;
using MAS.FloraFire.ClientPortal.Employees;
using MAS.FloraFire.ClientPortal.OrderNotes;
using MAS.FloraFire.ClientPortal.Orders;
using MAS.FloraFire.ClientPortal.PaymentHistories;
using MAS.FloraFire.ClientPortal.PhoneDirectories;
using MAS.FloraFire.ClientPortal.PrintNode;
using MAS.FloraFire.ClientPortal.ProductRecipes;
using MAS.FloraFire.ClientPortal.Products;
using MAS.FloraFire.ClientPortal.QueuedEmails;
using MAS.FloraFire.ClientPortal.Recipients;
using MAS.FloraFire.ClientPortal.StateProvinces;
using MAS.FloraFire.ClientPortal.Stores;
using MAS.FloraFire.ClientPortal.StoreSpecificSettings.CardDesignSettings;
using MAS.FloraFire.ClientPortal.Transactions;
using MAS.FloraFire.ClientPortal.Values;
using Microsoft.EntityFrameworkCore;
using Volo.Abp;
using Volo.Abp.Data;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Emailing;
using Volo.Abp.SettingManagement;

namespace MAS.FloraFire.ClientPortal.PosPrinting;

public class PosPrintAppService(
    IRepository<Order> orderRepository,
    IRepository<Employee> employeeRepository,
    IRepository<Product> productRepository,
    IRepository<SubOrder> subOrderRepository,
    IRepository<Recipient> recipientRepository,
    IRepository<Country> countryRepository,
    IRepository<Customer> customerRepository,
    IRepository<StateProvince> stateProvinceRepository,
    IRepository<DeliveryDetail> deliveryDetailRepository,
    IRepository<Store> storeRepository,
    IRepository<PaymentHistory> paymentHistoryRepository,
    IRepository<PhoneDirectory> phoneDirectoryRepository,
    IRepository<FinancialTransaction> financialTransactionRepository,
    ISettingManager settingManager,
    IDiscountAppService discountAppService,
    IValueAppService valueAppService,
    IRepository<RecipientPersonalization, Guid> recipientPersonalizationRepository,
    IRepository<EmailDirectory> emailDirectoryRepository,
    IRepository<ProductRecipe> recipeProductRepository,
    IRepository<OrderNote> orderNoteRepository,
    ICardDesignSettingAppService cardDesignSettingAppService,
    IPrinterSetupAppService printerSetupAppService,
    IRepository<QueuedEmail> queuedEmailRepository,
    IEmailSender emailSender
) : ClientPortalAppService
{
    private const string MimeTypePng = "image/png";
    private const string MimeTypeJpeg = "image/jpeg";
    private const string MimeTypeGif = "image/gif";
    private const string MimeTypeUnknown = "application/octet-stream";

    private static readonly byte[] PngHeader = { 0x89, 0x50, 0x4E, 0x47 };
    private static readonly byte[] JpegHeader = { 0xFF, 0xD8, 0xFF };
    private static readonly byte[] GifHeader = { 0x47, 0x49, 0x46, 0x38 };

    public async Task<List<SubOrderControlListDto>> GetPosPrintDataListAsync(Guid orderId)
    {
        var query =
            from order in await orderRepository.GetQueryableAsync()
            join subOrder in await subOrderRepository.GetQueryableAsync()
                on order.Id equals subOrder.OrderId
            join employee in await employeeRepository.GetQueryableAsync()
                on order.EmployeeId equals employee.EmployeeId
            join product in await productRepository.GetQueryableAsync()
                on subOrder.ProductId equals product.Id
            join store in await storeRepository.GetQueryableAsync()
                on order.CurrentStoreId equals store.Id
            join storeCountry in await countryRepository.GetQueryableAsync()
                on store.CountryId equals storeCountry.Id
                into storeCountryGroup
            from storeCountry in storeCountryGroup.DefaultIfEmpty()
            join storeState in await stateProvinceRepository.GetQueryableAsync()
                on store.ProvinceId equals storeState.Id
                into storeStateGroup
            from storeState in storeStateGroup.DefaultIfEmpty()
            join transaction in await financialTransactionRepository.GetQueryableAsync()
                on order.Id equals transaction.OrderId
            join recipient in await recipientRepository.GetQueryableAsync()
                on subOrder.RecipientId equals recipient.Id
                into recipientGroup
            from recipient in recipientGroup.DefaultIfEmpty()
            join recipientCountry in await countryRepository.GetQueryableAsync()
                on recipient.CountryId equals recipientCountry.Id
                into recipientCountryGroup
            from recipientCountry in recipientCountryGroup.DefaultIfEmpty()
            join recipientState in await stateProvinceRepository.GetQueryableAsync()
                on recipient.StateProvinceId equals recipientState.Id
                into recipientStateGroup
            from recipientState in recipientStateGroup.DefaultIfEmpty()
            join deliveryDetail in await deliveryDetailRepository.GetQueryableAsync()
                on subOrder.DeliveryDetailId equals deliveryDetail.Id
                into deliveryDetailsGroup
            from deliveryDetail in deliveryDetailsGroup.DefaultIfEmpty()
            join customer in await customerRepository.GetQueryableAsync()
                on order.CustomerId equals customer.Id
                into customerGroup
            from customer in customerGroup.DefaultIfEmpty()
            join customerCountry in await countryRepository.GetQueryableAsync()
                on customer.CountryId equals customerCountry.Id
                into customerCountryGroup
            from customerCountry in customerCountryGroup.DefaultIfEmpty()
            join customerState in await stateProvinceRepository.GetQueryableAsync()
                on customer.StateProvinceId equals customerState.Id
                into customerStateGroup
            from customerState in customerStateGroup.DefaultIfEmpty()
            where order.Id == orderId
            select new SubOrderControlListDto
            {
                TransactionNumber = transaction.TransactionNumber,
                SalesRepresentative = $"{employee.FirstName} {employee.LastName}",
                OrderDate = order.CreationTime,
                StoreAddress = CommonHelper.GetFullAddress(
                    store.AddressLine1,
                    store.AddressLine2,
                    store.City,
                    storeState.Name,
                    storeCountry.Name,
                    store.ZipCode
                ),
                Quantity = subOrder.Qty,
                ProductName = product.Name,
                ProductCode = product.ProductCode,
                ProductDescription = product.Description,
                UnitPrice = subOrder.UnitPrice,
                TotalUnitPrice = subOrder.SubTotal,
                DiscountAmount = order.OrderDiscount,
                TaxAmount = order.TaxAmount,
                TipAmount = order.TipAmount,
                DeliveryFee = order.DeliveryTotal,
                OrderTotal = order.OrderTotal,
                RecipientName =
                    recipient != null ? $"{recipient.FirstName} {recipient.LastName}" : "-",
                OrderNumber = subOrder.SubOrderNumber,
                DeliveryDate = deliveryDetail != null ? deliveryDetail.DeliveryToDate : null,
                CustomerName = customer != null ? customer.Name : string.Empty,
                DiscountId = subOrder.DiscountId,
                TipTypeValueId = order.TipValueTypeId,
                Logo = store.Logo,
                CustomerFullAddress =
                    customer != null
                        ? CommonHelper.GetFullAddress(
                            customer.Address1,
                            customer.Address2,
                            customer.City,
                            customerState.Name,
                            customerCountry.Name,
                            customer.Zip
                        )
                        : string.Empty,
                CustomerPrimaryId = customer != null ? customer.Id : null,
                OriginalStoreName = store.StoreName,
                RecipientFullAddress =
                    recipient != null
                        ? CommonHelper.GetFullAddress(
                            recipient.Address1,
                            recipient.Address2,
                            recipient.City,
                            recipientState.Name,
                            recipientCountry.Name,
                            recipient.ZipCode
                        )
                        : string.Empty,
                RecipientPhoneNo =
                    recipient != null ? recipient.PhoneNumber ?? string.Empty : string.Empty,
                StorePhoneNumber = store.Phone,
                ItemDeliveryFee = subOrder.DeliveryFee,
                ItemTax = subOrder.SalesTax,
                ItemDiscount = subOrder.DiscountAmount,
                SubOrderId = subOrder.Id,
                StoreEmail = store.Email,
                ChangeDueAmount = order.ChangeDueAmount,
                OrderType = order.OrderType,
                DeliveredDate = subOrder.DeliveredDate,
                DeliveryCategory = subOrder.DeliveryCategory,
            };

        var result = await query.AsNoTracking().ToListAsync();
        if (result.Any())
        {
            var paymentDetails = await paymentHistoryRepository.GetListAsync(p =>
                p.OrderId == orderId
            );

            var discountType = await GetDiscountTypeAsync(
                result[0].DiscountAmount,
                result[0].DiscountId
            );

            var tipTypeName = await GetTipTypeNameAsync(result[0].TipTypeValueId);

            result[0].PaymentHistoriesDto = ObjectMapper.Map<
                List<PaymentHistory>,
                List<PaymentHistoryDto>
            >(paymentDetails);
            result[0].TipType = tipTypeName;
            result[0].DiscountType = discountType;

            if (result[0].Logo != null && result[0].Logo?.Length > 0)
            {
                var mimeType = GetMimeType(result[0].Logo!);
                result[0].InvoiceImage =
                    $"data:{mimeType};base64,{Convert.ToBase64String(result[0].Logo!)}";
            }

            var phoneNumber = result[0].CustomerPrimaryId.HasValue
                ? await GetCustomerPhoneNumberAsync(result[0].CustomerPrimaryId!.Value)
                : null;
            var email = result[0].CustomerPrimaryId.HasValue
                ? await GetCustomerEmailAsync(result[0].CustomerPrimaryId!.Value)
                : null;

            result[0].CustomerPhoneNo = phoneNumber ?? string.Empty;
            result[0].CustomerPrimaryEmail = email ?? string.Empty;
            result[0].ReceiptInvoiceMessage = await settingManager.GetOrNullForCurrentTenantAsync(
                Settings.CorporateSettings.PrintInvoiceMessage
            );
            result[0].ReceiptMessage = await settingManager.GetOrNullForCurrentTenantAsync(
                Settings.CorporateSettings.PrintReceiptMessage
            );
            result[0].ReceiptTerms = await settingManager.GetOrNullForCurrentTenantAsync(
                Settings.CorporateSettings.TermsAndConditions
            );
        }

        var recipientPersonalizations = await recipientPersonalizationRepository.GetListAsync();

        foreach (var item in result)
        {
            var cardMessages = recipientPersonalizations
                .Where(r => r.SubOrderId == item.SubOrderId)
                .Select(r => r.CardMessage)
                .ToList();
            item.CardMessage = string.Join(
                ", ",
                cardMessages.Where(msg => !string.IsNullOrWhiteSpace(msg))
            );
        }

        return result;
    }

    public async Task<List<SubOrderControlListDto>> GetSubOrdersWithOptionalNotepadAsync(
        List<Guid> subOrderIds,
        bool isNotepad = true
    )
    {
        var query = await BuildSubOrderQueryAsync(subOrderIds);
        var result = await query.AsNoTracking().ToListAsync();

        if (!result.Any())
            return [];

        var recipeProductIds = result
            .Where(p => p.IsRecipeProduct)
            .Select(p => p.ProductId)
            .ToList();

        var recipeProducts = await recipeProductRepository.GetListAsync(r =>
            recipeProductIds.Contains(r.MasterProductId)
        );

        var allEmployees = await employeeRepository.GetListAsync();
        var allProducts = await productRepository.GetListAsync();

        List<OrderNote> orderNoteList = [];
        if (isNotepad)
        {
            orderNoteList = await orderNoteRepository.GetListAsync(o =>
                o.OrderNumber == result[0].OrderNumber
            );
        }

        var phoneNumber = result[0].CustomerPrimaryId.HasValue
            ? await GetCustomerPhoneNumberAsync(result[0].CustomerPrimaryId!.Value)
            : null;

        var email = result[0].CustomerPrimaryId.HasValue
            ? await GetCustomerEmailAsync(result[0].CustomerPrimaryId!.Value)
            : null;

        var cardDesignSetting = await cardDesignSettingAppService.GetCardDesignSettingAsync();
        var printerSetting = await printerSetupAppService.GetPrintingSettingsAsync();

        foreach (var item in result)
        {
            EnrichWithRecipeDetails(item, recipeProducts, allProducts);
            EnrichWithOrderNotes(item, orderNoteList, allEmployees, isNotepad);

            item.CustomerPhoneNo = phoneNumber ?? string.Empty;
            item.CustomerPrimaryEmail = email ?? string.Empty;
            item.CardDesignSettingDto = cardDesignSetting;
            item.IsPrintCardTemplateWithOrderCopy = printerSetting.IsPrintCardMessageWithOrderCopy;
        }

        return result;
    }

    public async Task<List<SubOrderControlListDto>> GetSubOrdersWithCardTemplateAsync(
        List<Guid> subOrderIds
    )
    {
        var cardDesignSetting = await cardDesignSettingAppService.GetCardDesignSettingAsync();

        var orderQuery = await orderRepository.GetQueryableAsync();
        var subOrderQuery = await subOrderRepository.GetQueryableAsync();
        var recipientQuery = await recipientRepository.GetQueryableAsync();
        var recipientPersonalizationQuery =
            await recipientPersonalizationRepository.GetQueryableAsync();
        var customerQuery = await customerRepository.GetQueryableAsync();

        var query =
            from order in orderQuery
            join subOrder in subOrderQuery on order.Id equals subOrder.OrderId
            join recipientPersonalization in recipientPersonalizationQuery
                on subOrder.Id equals recipientPersonalization.SubOrderId
            join recipient in recipientQuery
                on subOrder.RecipientId equals recipient.Id
                into recipientGroup
            from recipient in recipientGroup.DefaultIfEmpty()
            join customer in customerQuery on order.CustomerId equals customer.Id into customerGroup
            from customer in customerGroup.DefaultIfEmpty()
            where subOrderIds.Contains(subOrder.Id)

            select new SubOrderControlListDto
            {
                CardMessage = recipientPersonalization.CardMessage,
                RecipientName = $"{recipient.FirstName} {recipient.LastName}",
                OccasionCode = subOrder.OccasionCode,
                CardDesignSettingDto = cardDesignSetting,
                CustomerPrimaryId = customer != null ? customer.Id : null,
            };

        var result = await query.AsNoTracking().ToListAsync();

        var email = result[0].CustomerPrimaryId.HasValue
            ? await GetCustomerEmailAsync(result[0].CustomerPrimaryId!.Value)
            : null;

        result.ForEach(item => item.CustomerPrimaryEmail = email ?? string.Empty);

        return result;
    }

    public async Task SendEmailWithPdfAttachmentAsync(
        string customerEmail,
        List<string> pdfList,
        string pdfType
    )
    {
        foreach (var pdf in pdfList)
        {
            var emailSubject = L["PrintOptions:EmailSubject", pdfType];
            var emailBody = L["PrintOptions:EmailBody", pdfType];
            var pdfBytes = Convert.FromBase64String(pdf);
            var queuedEmail = new QueuedEmail
            {
                From =
                    await settingManager.GetOrNullForCurrentTenantAsync(
                        Settings.TenantEmailSettings.DefaultFromAddress
                    ) ?? throw new UserFriendlyException(L["QueuedEmails:EmailNotValid"]),
                FromName = await settingManager.GetOrNullForCurrentTenantAsync(
                    Settings.TenantEmailSettings.DefaultFromDisplayName
                ),
                To = customerEmail,
                Subject = emailSubject,
                Body = emailBody,
            };

            await queuedEmailRepository.InsertAsync(queuedEmail, true);

            var additionalEmailSendingArgs = new AdditionalEmailSendingArgs
            {
                Attachments = [new() { File = pdfBytes, Name = $"{pdfType}.pdf" }],
                ExtraProperties = new ExtraPropertyDictionary
                {
                    { QueuedEmailsDefaults.QueuedEmailIdKeyName, queuedEmail.Id },
                },
            };

            await emailSender.QueueAsync(
                customerEmail,
                emailSubject,
                emailBody,
                additionalEmailSendingArgs: additionalEmailSendingArgs
            );
        }
    }

    private async Task<IQueryable<SubOrderControlListDto>> BuildSubOrderQueryAsync(
        List<Guid> subOrderIds
    )
    {
        var orderQuery = await orderRepository.GetQueryableAsync();
        var subOrderQuery = await subOrderRepository.GetQueryableAsync();
        var employeeQuery = await employeeRepository.GetQueryableAsync();
        var productQuery = await productRepository.GetQueryableAsync();
        var storeQuery = await storeRepository.GetQueryableAsync();
        var stateProvinceQuery = await stateProvinceRepository.GetQueryableAsync();
        var recipientQuery = await recipientRepository.GetQueryableAsync();
        var deliveryDetailQuery = await deliveryDetailRepository.GetQueryableAsync();
        var customerQuery = await customerRepository.GetQueryableAsync();
        var recipientPersonalizationQuery =
            await recipientPersonalizationRepository.GetQueryableAsync();

        var query =
            from order in orderQuery
            join subOrder in subOrderQuery on order.Id equals subOrder.OrderId
            join recipientPersonalization in recipientPersonalizationQuery
                on subOrder.Id equals recipientPersonalization.SubOrderId
            join employee in employeeQuery on order.EmployeeId equals employee.EmployeeId
            join product in productQuery on subOrder.ProductId equals product.Id
            join store in storeQuery on order.CurrentStoreId equals store.Id
            join storeState in stateProvinceQuery
                on store.ProvinceId equals storeState.Id
                into storeStateGroup
            from storeState in storeStateGroup.DefaultIfEmpty()
            join recipient in recipientQuery
                on subOrder.RecipientId equals recipient.Id
                into recipientGroup
            from recipient in recipientGroup.DefaultIfEmpty()
            join recipientState in stateProvinceQuery
                on recipient.StateProvinceId equals recipientState.Id
                into recipientStateGroup
            from recipientState in recipientStateGroup.DefaultIfEmpty()
            join deliveryDetail in deliveryDetailQuery
                on subOrder.DeliveryDetailId equals deliveryDetail.Id
                into deliveryDetailsGroup
            from deliveryDetail in deliveryDetailsGroup.DefaultIfEmpty()
            join customer in customerQuery on order.CustomerId equals customer.Id into customerGroup
            from customer in customerGroup.DefaultIfEmpty()
            join customerState in stateProvinceQuery
                on customer.StateProvinceId equals customerState.Id
                into customerStateGroup
            from customerState in customerStateGroup.DefaultIfEmpty()
            where subOrderIds.Contains(subOrder.Id)
            select new SubOrderControlListDto
            {
                SalesRepresentative = employee.DisplayName,
                StoreStateCode = storeState.Abbreviation,
                StoreCity = store.City,
                StoreZipCode = store.ZipCode,
                Quantity = subOrder.Qty,
                ProductCode = product.ProductCode,
                ProductDescription = product.Description,
                UnitPrice = subOrder.UnitPrice,
                TotalUnitPrice = subOrder.SubTotal,
                RecipientName = $"{recipient.FirstName} {recipient.LastName}",
                SubOrderNumber = subOrder.SubOrderNumber,
                DeliveryDate = deliveryDetail != null ? deliveryDetail.DeliveryToDate : null,
                CustomerName = customer != null ? customer.Name : string.Empty,
                CustomerPrimaryId = customer != null ? customer.Id : null,
                OriginalStoreName = store.StoreName,
                RecipientPhoneNo =
                    recipient != null ? recipient.PhoneNumber ?? string.Empty : string.Empty,
                StorePhoneNumber = store.Phone,
                ItemDeliveryFee = subOrder.DeliveryFee,
                ItemTax = subOrder.SalesTax,
                ItemDiscount = subOrder.DiscountAmount,
                SubOrderId = subOrder.Id,
                StoreEmail = store.Email,
                CustomerId = customer != null ? customer.CustomerId : null,
                OrderType = order.OrderType,
                IsRecipeProduct = product.HasRecipes ?? false,
                ProductId = product.Id,
                OrderNumber = order.OrderNumber,
                DesignStatus = subOrder.DesignStatus,
                RecipientEmail = recipient != null ? recipient.Email : null,
                RecipientStateCode = recipientState != null ? recipientState.Abbreviation : null,
                CustomerStateCode = customerState != null ? customerState.Abbreviation : null,
                LaborCost = product.LaborCost,
                StoreAddress1 = store.AddressLine1,
                RecipientAddress1 = recipient != null ? recipient.Address1 : null,
                RecipientCity = recipient != null ? recipient.City : string.Empty,
                CustomerCity = customer != null ? customer.City : string.Empty,
                RecipientPostalCode = recipient != null ? recipient.ZipCode : null,
                CustomerZipCode = customer != null ? customer.Zip : null,
                CustomerAddress1 = customer != null ? customer.Address1 : null,
                OccasionCode = subOrder.OccasionCode,
                CardMessage = recipientPersonalization.CardMessage,
            };

        return query;
    }

    private void EnrichWithRecipeDetails(
        SubOrderControlListDto item,
        List<ProductRecipe> recipeProducts,
        List<Product> allProducts
    )
    {
        if (!item.IsRecipeProduct)
            return;

        var recipeProductList = recipeProducts
            .Where(rp => rp.MasterProductId == item.ProductId)
            .ToList();

        item.ProductRecipeDtoList = ObjectMapper.Map<List<ProductRecipe>, List<ProductRecipeDto>>(
            recipeProductList
        );

        foreach (var recipeProduct in item.ProductRecipeDtoList)
        {
            var product = allProducts.FirstOrDefault(p => p.Id == recipeProduct.ProductId);
            if (product != null)
            {
                recipeProduct.ProductCode = product.ProductCode;
                recipeProduct.Description = product.Description;
            }
        }
    }

    private void EnrichWithOrderNotes(
        SubOrderControlListDto item,
        List<OrderNote> orderNoteList,
        List<Employee> allEmployees,
        bool isNotepad
    )
    {
        if (!isNotepad)
            return;

        item.OrderNoteList = ObjectMapper.Map<List<OrderNote>, List<OrderNoteDto>>(orderNoteList);

        foreach (var note in item.OrderNoteList)
        {
            var employee = allEmployees.FirstOrDefault(e => e.UserId == note.CreatorId);
            note.UserName = employee?.DisplayName ?? string.Empty;
        }
    }

    private async Task<string?> GetCustomerPhoneNumberAsync(Guid customerId)
    {
        if (customerId == Guid.Empty)
            return null;

        var phoneDirectories = await phoneDirectoryRepository.GetQueryableAsync();
        return await phoneDirectories
            .Where(pd => pd.EntityId == customerId && pd.IsPrimary)
            .Select(pd => pd.PhoneNumber)
            .AsNoTracking()
            .FirstOrDefaultAsync();
    }

    private async Task<string?> GetCustomerEmailAsync(Guid customerId)
    {
        var emailDirectories = await emailDirectoryRepository.GetQueryableAsync();
        return await emailDirectories
            .Where(pd => pd.EntityId == customerId && pd.IsPrimary)
            .Select(pd => pd.Email)
            .AsNoTracking()
            .FirstOrDefaultAsync();
    }

    private async Task<string?> GetDiscountTypeAsync(decimal orderDiscount, Guid? discountId)
    {
        if (orderDiscount <= 0)
            return null;

        if (discountId is null)
            return DiscountApplicationType.Customer.ToString();

        var discount = await discountAppService.GetAsync(discountId.Value);
        return discount.DiscountApplicationType.ToString();
    }

    private async Task<string?> GetTipTypeNameAsync(Guid? tipTypeId)
    {
        if (tipTypeId is null)
            return null;
        var tipValue = await valueAppService.GetAsync(tipTypeId.Value);
        return tipValue.Name;
    }

    private static string GetMimeType(byte[] imageData)
    {
        if (imageData.Take(4).SequenceEqual(PngHeader))
            return MimeTypePng;

        if (imageData.Take(3).SequenceEqual(JpegHeader))
            return MimeTypeJpeg;

        if (imageData.Take(4).SequenceEqual(GifHeader))
            return MimeTypeGif;

        return MimeTypeUnknown;
    }
}
