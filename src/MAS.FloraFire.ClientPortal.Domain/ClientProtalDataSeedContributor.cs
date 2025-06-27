using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Customers;
using MAS.FloraFire.ClientPortal.Defaults;
using MAS.FloraFire.ClientPortal.Deliveries;
using MAS.FloraFire.ClientPortal.MessageShortCuts;
using MAS.FloraFire.ClientPortal.Settings;
using MAS.FloraFire.ClientPortal.Values;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.SettingManagement;
using ValueType = MAS.FloraFire.ClientPortal.Values.ValueType;

namespace MAS.FloraFire.ClientPortal;

public class ClientPortalDataSeedContributor : IDataSeedContributor, ITransientDependency
{
    private readonly IRepository<ValueType, Guid> _valueTypeRepository;
    private readonly IRepository<MessageShortCut, Guid> _messageShortCutRepository;
    private readonly IRepository<DeliveryCode, Guid> _deliveryCodeRepository;
    private readonly IRepository<Value, Guid> _valueRepository;
    private readonly ISettingManager _settingManager;
    private readonly Dictionary<string, (string, int)[]> _valueTypeValueListMap;
    private readonly Dictionary<string, string> _preselectedValueListMap;
    private readonly Dictionary<string, string> _valueTypeValueValueSettingMap;
    private readonly Dictionary<string, string> _valueListDescriptionMap;

    public ClientPortalDataSeedContributor(
        IRepository<ValueType, Guid> valueTypeRepository,
        IRepository<Value, Guid> valueRepository,
        ISettingManager settingManager,
        IRepository<MessageShortCut, Guid> messageShortCutRepository,
        IRepository<DeliveryCode, Guid> deliveryCodeRepository
    )
    {
        _valueTypeRepository = valueTypeRepository;
        _valueRepository = valueRepository;
        _settingManager = settingManager;

        _valueTypeValueListMap = new Dictionary<string, (string, int)[]>
        {
            [ValueTypeDefaults.CustomerStatus] =
            [
                ("Active", 0),
                ("Inactive", 1),
                ("Written Off", 2),
                ("Suspended - Credit Hold", 3),
            ],
            [ValueTypeDefaults.AccountClass] =
            [
                ("Business Credit Card", 0),
                ("Business House Account", 1),
                ("Churches", 2),
                ("No Charges", 3),
                ("Personal Credit Card", 4),
                ("Personal House Account", 5),
                ("Schools", 6),
                ("Tax Exempt", 7),
                ("VIP", 8),
                ("Wedding", 9),
                ("Written Off", 10),
                (CustomerAccountClass.Others, 11),
            ],
            [ValueTypeDefaults.ReferredBy] =
            [
                ("Advertisement", 0),
                ("Friends / Colleague", 1),
                ("Newspaper", 2),
                ("Other", 3),
            ],
            [ValueTypeDefaults.AccountManager] = [],
            [ValueTypeDefaults.InvoicePaymentSchedule] =
            [
                ("Throughout the Month", 0),
                ("Month End only", 1),
            ],
            [ValueTypeDefaults.ARStatementInvoiceTypeId] =
            [
                ("Statement Only", 0),
                ("Statement with Invoice Copies", 1),
                ("Email Statement", 2),
                ("Email Statement with Invoice Copies", 3),
                ("No Statement", 4),
            ],
            [ValueTypeDefaults.PriceSheetType] = [("Retail", 0), ("Wholesale", 1)],
            [ValueTypeDefaults.ProductType] =
            [
                ("Fresh Flowers", 0),
                ("Green Plants", 1),
                ("Blooming Plants", 2),
                ("Roses", 3),
                ("Food", 4),
                ("Giftware", 5),
                ("Hard Goods", 6),
                ("Wedding", 7),
                ("Silk & Artificial", 8),
                ("Gift Card", 9),
            ],
            [ValueTypeDefaults.ProductDepartment] =
            [
                ("Apparel", 0),
                ("Arrangements", 1),
                ("Baby", 2),
                ("Balloons", 3),
                ("Blooming Plants", 4),
                ("BMT Item", 5),
                ("Candles", 6),
                ("Cards", 7),
                ("Christmas", 8),
                ("Decor", 9),
                ("Food", 10),
                ("Fruit", 11),
                ("FTD Item", 12),
                ("Furniture", 13),
                ("Garden", 14),
                ("Giftware", 15),
                ("Gourmet", 16),
                ("Green Plants", 17),
                ("Hard Goods", 18),
                ("Jewelry", 19),
                ("Latex", 20),
                ("Loose Flowers", 21),
                ("Mylar", 22),
                ("Personal Care", 23),
                ("Plants", 24),
                ("Plush", 25),
                ("Retail", 26),
                ("Roses", 27),
                ("Silk & Artificial", 28),
                ("TEL Item", 29),
                ("Tropical", 30),
                ("Wedding", 31),
                ("Container", 32),
                ("Gift Card", 33),
            ],
            [ValueTypeDefaults.CareCode] = [("ARR", 0), ("GP", 1)],
            [ValueTypeDefaults.EmployeeStatus] =
            [
                ("Active", 0),
                ("Inactive", 1),
                ("Terminated", 2),
            ],
            [ValueTypeDefaults.EmployeeDepartment] =
            [
                ("Accounting", 0),
                ("Contract Delivery", 1),
                ("Delivery", 2),
                ("Design", 3),
                ("Ecom Admin *", 4),
                ("Facilities", 5),
                ("Management", 6),
                ("Officers", 7),
                ("Processing", 8),
                ("Sales", 9),
            ],
            [ValueTypeDefaults.EmployeeRole] =
            [
                ("Accounting", 0),
                ("Admin", 1),
                ("Delivery", 2),
                ("Design", 3),
                ("Manager", 4),
                ("Other", 5),
                ("Sales", 6),
            ],
            [ValueTypeDefaults.EmployeeContactPersonRelation] =
            [
                ("Aunt", 0),
                ("Child", 1),
                ("Cousin", 2),
                ("Grandchild", 3),
                ("Grandparent", 4),
                ("Guardian", 5),
                ("In-law", 6),
                ("Nephew", 7),
                ("Niece", 8),
                ("Other", 9),
                ("Parent", 10),
                ("Partner", 11),
                ("Sibling", 12),
                ("Spouse", 13),
                ("Stepchild", 14),
                ("Stepparent", 15),
                ("Step-sibling", 16),
                ("Uncle", 17),
            ],
            [ValueTypeDefaults.VehicleStatus] = [("Active", 0), ("Inactive", 1)],
            [ValueTypeDefaults.GiftCardReason] =
            [
                ("Birthday/Anniversary", 0),
                ("Contest Giveaway", 1),
                ("Corporate Gift", 2),
                ("Customer Apology", 3),
                ("Employee Recognition", 4),
                ("Loyalty/Rewards", 5),
                ("New Customer", 6),
                ("Referral Incentive", 7),
                ("Seasonal Sales", 8),
                ("Special Offers", 9),
                ("Store Credit", 10),
            ],
            [ValueTypeDefaults.TipCategory] =
            [
                ("Delivery", 0),
                ("Design", 1),
                ("Sales", 2),
                ("Whole Staff", 3),
            ],
            [ValueTypeDefaults.MiscIncomeReason] =
            [
                ("Additional Drawer Change", 0),
                ("Cash Found", 1),
                ("Cash Over", 2),
                ("Change: Employee Meals", 3),
                ("Change: Fruit Purchase", 4),
                ("Change: Parking", 5),
                ("Change: Tolls", 6),
                ("Donations", 7),
                ("Employee repayment", 8),
                ("Expense reimbursement", 9),
                ("Returned change", 10),
                ("Tips and gratuities", 11),
                ("Vendor refund", 12),
            ],
            [ValueTypeDefaults.PaidOutReason] =
            [
                ("Cash Short", 0),
                ("Employee Meals", 1),
                ("Employee reimbursement", 2),
                ("Fruit Purchase", 3),
                ("Parking", 4),
                ("Refunds or Return", 5),
                ("Repairs and maintenance", 6),
                ("Store Supplies", 7),
                ("Tips for staff", 8),
                ("Tolls", 9),
                ("Vendor payments", 10),
            ],
            [ValueTypeDefaults.CancelSaleReason] =
            [
                ("Can - Ord Entry Prob", 1),
                ("Can - CC Problem", 2),
                ("Can - Non Delivery", 3),
                ("Can - Freshness of Product", 4),
                ("Can - Wrong Product", 5),
                ("Can - Bad Service", 6),
                ("Can - Bogus Order", 7),
                ("Can - No Reason", 8),
                ("Can - Customer changed their mind", 9),
            ],
            [ValueTypeDefaults.ReplacementReason] =
            [
                ("Product Damaged", 1),
                ("Product Wilted", 2),
                ("Delivery Not Made", 3),
                ("Missed Function", 4),
                ("Generally Displeased", 5),
                ("Unhappy with Design", 6),
                ("Wrong Product", 7),
                ("Wrong Color", 8),
                ("Wrong Size", 9),
                ("Not to Value", 10),
            ],
            [ValueTypeDefaults.OrderTypesForPrintingOverride] =
            [
                ("SO - Sales Order", 0),
                ("SW - Sales Walk-In", 1),
                ("ONL - Online Orders", 2),
                ("RE - Redelivery", 3),
                ("RP - Replacement", 4),
                ("PU - Pick Up Order", 5),
                ("DO - Donation", 6),
                ("PR - Promotional", 7),
                ("IVCR - Invoice Credit", 8),
                ("SWCR - In-Store Credit", 9),
                ("ONCR - Online Order Credit", 10),
                ("BMT - Bloomnet", 11),
                ("FM - FTD Mercury", 12),
                ("TD - Teleflora Dove", 13),
                ("DI - MAS Direct", 14),
                ("BI - Bloomnet Phone In", 15),
                ("FI - FTD Phone In", 16),
                ("TI - Teleflora Phone In", 17),
            ],
        };

        _preselectedValueListMap = new Dictionary<string, string>
        {
            [ValueTypeDefaults.CustomerStatus] = "Active",
            [ValueTypeDefaults.EmployeeStatus] = "Active",
            [ValueTypeDefaults.VehicleStatus] = "Active",
        };

        _valueTypeValueValueSettingMap = new Dictionary<string, string>
        {
            [ValueTypeDefaults.CustomerStatus] = ValueTypeSettings.Customers.Status,
            [ValueTypeDefaults.AccountClass] = ValueTypeSettings.Customers.AcctClass,
            [ValueTypeDefaults.ReferredBy] = ValueTypeSettings.Customers.ReferredBy,
            [ValueTypeDefaults.AccountManager] = ValueTypeSettings.Customers.AcctManager,
            [ValueTypeDefaults.InvoicePaymentSchedule] = ValueTypeSettings
                .Customers
                .InvoicePaymentSchedule,
            [ValueTypeDefaults.ARStatementInvoiceTypeId] = ValueTypeSettings
                .Customers
                .ARStatementInvoiceType,
            [ValueTypeDefaults.PriceSheetType] = ValueTypeSettings.Customers.PriceSheetCode,
            [ValueTypeDefaults.ProductType] = ValueTypeSettings.Products.ProductType,
            [ValueTypeDefaults.ProductDepartment] = ValueTypeSettings.Products.Department,
            [ValueTypeDefaults.CareCode] = ValueTypeSettings.Products.CareCode,
            [ValueTypeDefaults.EmployeeStatus] = ValueTypeSettings.Employees.Status,
            [ValueTypeDefaults.EmployeeDepartment] = ValueTypeSettings.Employees.Department,
            [ValueTypeDefaults.EmployeeRole] = ValueTypeSettings.Employees.Role,
            [ValueTypeDefaults.EmployeeContactPersonRelation] = ValueTypeSettings
                .Employees
                .ContactPersonRelation,
            [ValueTypeDefaults.VehicleStatus] = ValueTypeSettings.Vehicles.Status,
            [ValueTypeDefaults.GiftCardReason] = ValueTypeSettings.GiftCards.Reason,
            [ValueTypeDefaults.TipCategory] = ValueTypeSettings.Orders.Tip,
            [ValueTypeDefaults.MiscIncomeReason] = ValueTypeSettings.Orders.MiscIncomeReason,
            [ValueTypeDefaults.PaidOutReason] = ValueTypeSettings.Orders.PaidOutReason,
            [ValueTypeDefaults.CancelSaleReason] = ValueTypeSettings.Orders.CancelSaleReason,
            [ValueTypeDefaults.ReplacementReason] = ValueTypeSettings.Orders.ReplacementReason,
            [ValueTypeDefaults.OrderTypesForPrintingOverride] = ValueTypeSettings
                .Orders
                .OrderTypesForPrintingOverride,
        };

        _valueListDescriptionMap = new Dictionary<string, string>
        {
            [$"{ValueTypeDefaults.CareCode}.ARR"] =
                "Place on a water safe area away from direct sunlight. Do not place atop electronic equipment. Change water every 24 hours.",
            [$"{ValueTypeDefaults.CareCode}.GP"] =
                "Place in an area receiving indirect sunlight. Add water when soil is minimally moist. If leaves yellow, you have added too much water.",
        };

        _messageShortCutRepository = messageShortCutRepository;
        _deliveryCodeRepository = deliveryCodeRepository;
    }

    public async Task SeedAsync(DataSeedContext context)
    {
        await SeedValueTypeWithValuesAsync();
        await SeedMessageShortCutsAsync();
        await SeedDeliveryCodesAsync();
    }

    private async Task SeedValueTypeWithValuesAsync()
    {
        var valueTypes = await _valueTypeRepository.GetListAsync();

        foreach (var (key, value) in _valueTypeValueListMap)
        {
            if (valueTypes.Any(v => v.Name == key))
                continue;

            _preselectedValueListMap.TryGetValue(key, out var preselectedValue);
            await InsertValueTypeWithValuesAsync(key, value, preselectedValue);
        }
    }

    private async Task InsertValueTypeWithValuesAsync(
        string valueTypeName,
        (string, int)[] values,
        string? preselectedValue
    )
    {
        var valueType = await _valueTypeRepository.InsertAsync(
            new ValueType { Name = valueTypeName, IsActive = true },
            autoSave: true
        );

        await _valueRepository.InsertManyAsync(
            values.Select(item =>
            {
                _ = _valueListDescriptionMap.TryGetValue(
                    $"{valueTypeName}.{item.Item1}",
                    out var description
                );

                return new Value
                {
                    Name = item.Item1,
                    ValueTypeId = valueType.Id,
                    IsPreSelect = item.Item1 == preselectedValue,
                    Description = description,
                    DisplayOrder = item.Item2,
                };
            }),
            autoSave: true
        );

        await MapValueTypeWithValueSettingsAsync(valueTypeName, valueType.Id);
    }

    private async Task MapValueTypeWithValueSettingsAsync(string valueTypeName, Guid valueTypeId)
    {
        if (_valueTypeValueValueSettingMap.TryGetValue(valueTypeName, out var settingName))
        {
            await _settingManager.SetForCurrentTenantAsync(settingName, valueTypeId.ToString());
        }
    }

    private async Task SeedMessageShortCutsAsync()
    {
        if (await _messageShortCutRepository.AnyAsync())
            return;

        var messageShortcuts = new List<MessageShortCut>
        {
            new() { ShortCut = "BW", Description = "Best Wishes" },
            new() { ShortCut = "GWS", Description = "Get Well Soon" },
            new() { ShortCut = "CG", Description = "Congratulations" },
            new() { ShortCut = "AML", Description = "All My Love" },
            new() { ShortCut = "AOL", Description = "All Our Love" },
            new() { ShortCut = "AB", Description = "All the Best" },
            new() { ShortCut = "BR", Description = "Best Regards" },
            new() { ShortCut = "CE", Description = "Card Enclosed" },
            new() { ShortCut = "DS", Description = "Deepest Sympathy" },
            new() { ShortCut = "FBS", Description = "Feel Better Soon" },
            new() { ShortCut = "GBY", Description = "God Bless You" },
            new() { ShortCut = "GL", Description = "Good Luck" },
            new() { ShortCut = "HA", Description = "Happy Anniversary" },
            new() { ShortCut = "HB", Description = "Happy Birthday" },
            new() { ShortCut = "HK", Description = "Hugs and Kisses" },
            new() { ShortCut = "IS", Description = "I'm Sorry" },
            new() { ShortCut = "IDS", Description = "In Deepest Sympathy" },
            new() { ShortCut = "ILM", Description = "In Loving Memory" },
            new() { ShortCut = "ILY", Description = "I Love You" },
            new() { ShortCut = "LA", Description = "Love Always" },
            new() { ShortCut = "LY", Description = "Love You" },
            new() { ShortCut = "NSR", Description = "No Signature Requested" },
            new() { ShortCut = "OTP", Description = "Our Thoughts and Prayers" },
            new() { ShortCut = "S", Description = "Sincerely" },
            new() { ShortCut = "SC", Description = "Sincere Condolences" },
            new() { ShortCut = "TY", Description = "Thinking of You" },
            new() { ShortCut = "TY", Description = "Thank You" },
            new() { ShortCut = "WDS", Description = "With Deepest Sympathy" },
            new() { ShortCut = "WL", Description = "With Love" },
        };

        await _messageShortCutRepository.InsertManyAsync(messageShortcuts);
    }

    private async Task SeedDeliveryCodesAsync()
    {
        if (await _deliveryCodeRepository.AnyAsync())
            return;

        var deliveryCodes = new List<DeliveryCode>
        {
            new()
            {
                Code = "DAA",
                LongDescription = "Deliver to alternate address",
                StatusCategory = StatusCategory.Delivered,
            },
            new()
            {
                Code = "DEL",
                LongDescription = "Delivered",
                StatusCategory = StatusCategory.Delivered,
            },
            new()
            {
                Code = "LAD",
                LongDescription = "Left at Door",
                StatusCategory = StatusCategory.Delivered,
            },
            new()
            {
                Code = "LAG",
                LongDescription = "Left at Garage Door",
                StatusCategory = StatusCategory.Delivered,
            },
            new()
            {
                Code = "LAO",
                LongDescription = "Left at Office",
                StatusCategory = StatusCategory.Delivered,
            },
            new()
            {
                Code = "LIF",
                LongDescription = "Left at Flower Room",
                StatusCategory = StatusCategory.Delivered,
            },
            new()
            {
                Code = "LOP",
                LongDescription = "Left on Porch",
                StatusCategory = StatusCategory.Delivered,
            },
            new()
            {
                Code = "LWG",
                LongDescription = "Left with Guard",
                StatusCategory = StatusCategory.Delivered,
            },
            new()
            {
                Code = "LWN",
                LongDescription = "Left with Neighbor",
                StatusCategory = StatusCategory.Delivered,
            },
            new()
            {
                Code = "LWS",
                LongDescription = "Left with Secretary",
                StatusCategory = StatusCategory.Delivered,
            },
            new()
            {
                Code = "PIC",
                LongDescription = "Picked Up",
                StatusCategory = StatusCategory.Delivered,
            },
            new()
            {
                Code = "BAD",
                LongDescription = "Bad Address",
                StatusCategory = StatusCategory.NonDelivered,
            },
            new()
            {
                Code = "CAN",
                LongDescription = "Order Cancelled",
                StatusCategory = StatusCategory.NonDelivered,
            },
            new()
            {
                Code = "PD",
                LongDescription = "Product Damaged",
                StatusCategory = StatusCategory.NonDelivered,
            },
            new()
            {
                Code = "REF",
                LongDescription = "Recipient refused order",
                StatusCategory = StatusCategory.NonDelivered,
            },
            new()
            {
                Code = "BUSY",
                LongDescription = "Attempt to Call- Busy",
                StatusCategory = StatusCategory.ProblemException,
            },
            new()
            {
                Code = "CLE",
                LongDescription = "Clear from Problem Box",
                StatusCategory = StatusCategory.ProblemException,
            },
            new()
            {
                Code = "CLEAR",
                LongDescription = "Clear Order Out",
                StatusCategory = StatusCategory.ProblemException,
            },
            new()
            {
                Code = "CON",
                LongDescription = "Contacted Recipient",
                StatusCategory = StatusCategory.ProblemException,
            },
            new()
            {
                Code = "DAM",
                LongDescription = "Damage Flower",
                StatusCategory = StatusCategory.ProblemException,
            },
            new()
            {
                Code = "INF",
                LongDescription = "Need More Information",
                StatusCategory = StatusCategory.ProblemException,
            },
            new()
            {
                Code = "LEC",
                LongDescription = "Left Message with customer",
                StatusCategory = StatusCategory.ProblemException,
            },
            new()
            {
                Code = "LER",
                LongDescription = "Left message with Recipient",
                StatusCategory = StatusCategory.ProblemException,
            },
            new()
            {
                Code = "NOA",
                LongDescription = "No Answer",
                StatusCategory = StatusCategory.ProblemException,
            },
            new()
            {
                Code = "RED",
                LongDescription = "Redeliver",
                StatusCategory = StatusCategory.ProblemException,
            },
            new()
            {
                Code = "DNT",
                LongDescription = "Deliver Next Trip",
                StatusCategory = StatusCategory.RecycleToDelivery,
            },
            new()
            {
                Code = "CLO",
                LongDescription = "Business Closed",
                StatusCategory = StatusCategory.ToBeRedelivered,
            },
            new()
            {
                Code = "DIS",
                LongDescription = "Patient Discharged",
                StatusCategory = StatusCategory.ToBeRedelivered,
            },
            new()
            {
                Code = "ICU",
                LongDescription = "Intensive Care Unit",
                StatusCategory = StatusCategory.ToBeRedelivered,
            },
            new()
            {
                Code = "LFD",
                LongDescription = "Recipient Left For Day",
                StatusCategory = StatusCategory.ToBeRedelivered,
            },
            new()
            {
                Code = "NAW",
                LongDescription = "Recip Not At Work",
                StatusCategory = StatusCategory.ToBeRedelivered,
            },
            new()
            {
                Code = "NMI",
                LongDescription = "Need More Info To Deliver",
                StatusCategory = StatusCategory.ToBeRedelivered,
            },
            new()
            {
                Code = "NH",
                LongDescription = "Not Home",
                StatusCategory = StatusCategory.ToBeRedelivered,
            },
            new()
            {
                Code = "VAC",
                LongDescription = "Recipient on Vacation",
                StatusCategory = StatusCategory.ToBeRedelivered,
            },
            new()
            {
                Code = "WRO",
                LongDescription = "Delivered Wrong Item",
                StatusCategory = StatusCategory.ToBeRedelivered,
            },
        };

        await _deliveryCodeRepository.InsertManyAsync(deliveryCodes);
    }
}
