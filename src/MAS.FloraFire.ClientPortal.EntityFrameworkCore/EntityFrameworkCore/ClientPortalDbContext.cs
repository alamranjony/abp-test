using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.BatchPayments;
using MAS.FloraFire.ClientPortal.CheckInOuts;
using MAS.FloraFire.ClientPortal.Countries;
using MAS.FloraFire.ClientPortal.CustomerComments;
using MAS.FloraFire.ClientPortal.Customers;
using MAS.FloraFire.ClientPortal.Deliveries;
using MAS.FloraFire.ClientPortal.DeliveryManagement;
using MAS.FloraFire.ClientPortal.Discounts;
using MAS.FloraFire.ClientPortal.Ecom;
using MAS.FloraFire.ClientPortal.EmailDirectories;
using MAS.FloraFire.ClientPortal.Employees;
using MAS.FloraFire.ClientPortal.GiftCards;
using MAS.FloraFire.ClientPortal.Logs;
using MAS.FloraFire.ClientPortal.Media;
using MAS.FloraFire.ClientPortal.Messages;
using MAS.FloraFire.ClientPortal.MessageShortCuts;
using MAS.FloraFire.ClientPortal.MiscOrders;
using MAS.FloraFire.ClientPortal.OpeningBalances;
using MAS.FloraFire.ClientPortal.OrderNotes;
using MAS.FloraFire.ClientPortal.Orders;
using MAS.FloraFire.ClientPortal.PaymentHistories;
using MAS.FloraFire.ClientPortal.PhoneDirectories;
using MAS.FloraFire.ClientPortal.POSPayment;
using MAS.FloraFire.ClientPortal.PrintNode;
using MAS.FloraFire.ClientPortal.ProductRecipes;
using MAS.FloraFire.ClientPortal.Products;
using MAS.FloraFire.ClientPortal.QueuedEmails;
using MAS.FloraFire.ClientPortal.Recipients;
using MAS.FloraFire.ClientPortal.SalesCommissions;
using MAS.FloraFire.ClientPortal.SchedulerSettings;
using MAS.FloraFire.ClientPortal.Settings.StoreSpecificSettings;
using MAS.FloraFire.ClientPortal.ShopDeliveryDetails;
using MAS.FloraFire.ClientPortal.ShopProducts;
using MAS.FloraFire.ClientPortal.Shops;
using MAS.FloraFire.ClientPortal.SmsHistories;
using MAS.FloraFire.ClientPortal.SmsTemplates;
using MAS.FloraFire.ClientPortal.StateProvinces;
using MAS.FloraFire.ClientPortal.Stores;
using MAS.FloraFire.ClientPortal.StoreWorkHours;
using MAS.FloraFire.ClientPortal.TermsCodes;
using MAS.FloraFire.ClientPortal.TomTom;
using MAS.FloraFire.ClientPortal.Transactions;
using MAS.FloraFire.ClientPortal.TransactionTypeCategories;
using MAS.FloraFire.ClientPortal.UnapprovedCreditCardOrders;
using MAS.FloraFire.ClientPortal.Values;
using MAS.FloraFire.ClientPortal.Vehicles;
using MAS.FloraFire.ClientPortal.WireServices;
using MAS.FloraFire.ClientPortal.WireServices.WireServiceMessages;
using MAS.FloraFire.ClientPortal.WireServiceShops;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata;
using Volo.Abp.AuditLogging.EntityFrameworkCore;
using Volo.Abp.BackgroundJobs.EntityFrameworkCore;
using Volo.Abp.BlobStoring.Database.EntityFrameworkCore;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.EntityFrameworkCore.Modeling;
using Volo.Abp.FeatureManagement.EntityFrameworkCore;
using Volo.Abp.Identity;
using Volo.Abp.Identity.EntityFrameworkCore;
using Volo.Abp.MultiTenancy;
using Volo.Abp.OpenIddict.EntityFrameworkCore;
using Volo.Abp.PermissionManagement.EntityFrameworkCore;
using Volo.Abp.SettingManagement.EntityFrameworkCore;
using Volo.Abp.TenantManagement;
using Volo.Abp.TenantManagement.EntityFrameworkCore;
using ValueType = MAS.FloraFire.ClientPortal.Values.ValueType;

namespace MAS.FloraFire.ClientPortal.EntityFrameworkCore;

[ReplaceDbContext(typeof(IIdentityDbContext))]
[ReplaceDbContext(typeof(ITenantManagementDbContext))]
[ConnectionStringName("Default")]
public class ClientPortalDbContext
    : AbpDbContext<ClientPortalDbContext>,
        ITenantManagementDbContext,
        IIdentityDbContext
{
    /* Add DbSet properties for your Aggregate Roots / Entities here. */

    #region Entities from the modules

    /* Notice: We only implemented IIdentityProDbContext
     * and replaced them for this DbContext. This allows you to perform JOIN
     * queries for the entities of these modules over the repositories easily. You
     * typically don't need that for other modules. But, if you need, you can
     * implement the DbContext interface of the needed module and use ReplaceDbContext
     * attribute just like IIdentityProDbContext .
     *
     * More info: Replacing a DbContext of a module ensures that the related module
     * uses this DbContext on runtime. Otherwise, it will use its own DbContext class.
     */

    // Identity
    public DbSet<IdentityUser> Users { get; set; }
    public DbSet<IdentityRole> Roles { get; set; }
    public DbSet<IdentityClaimType> ClaimTypes { get; set; }
    public DbSet<OrganizationUnit> OrganizationUnits { get; set; }
    public DbSet<IdentitySecurityLog> SecurityLogs { get; set; }
    public DbSet<IdentityLinkUser> LinkUsers { get; set; }
    public DbSet<IdentityUserDelegation> UserDelegations { get; set; }
    public DbSet<ValueType> ValueTypes { get; set; }
    public DbSet<Value> Value { get; set; }
    public DbSet<Shop> Shops { get; set; }
    public DbSet<IdentitySession> Sessions { get; set; }

    // Tenant Management
    public DbSet<Tenant> Tenants { get; set; }
    public DbSet<TenantConnectionString> TenantConnectionStrings { get; set; }

    //Client Portal
    public DbSet<Country> Countries { get; set; }
    public DbSet<StateProvince> StateProvince { get; set; }

    public DbSet<CustomerComment> CustomerComments { get; set; }

    public DbSet<Customer> Customers { get; set; }
    public DbSet<CustomerHouseAccount> CustomerHouseAccounts { get; set; }
    public DbSet<TermsCode> TermsCodes { get; set; }

    public DbSet<Store> Stores { get; set; }
    public DbSet<StoreWorkHour> StoreWorkHours { get; set; }
    public DbSet<ShopDeliveryDetail> ShopDeliveryDetails { get; set; }
    public DbSet<ShopProduct> ShopProducts { get; set; }

    //Email and Phone Directory
    public DbSet<EmailDirectory> EmailDirectories { get; set; }
    public DbSet<PhoneDirectory> PhoneDirectories { get; set; }

    public DbSet<Vehicle> Vehicles { get; set; }
    public DbSet<MessageShortCut> MessageShortCuts { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Picture> Pictures { get; set; }
    public DbSet<PictureBinary> PictureBinaries { get; set; }
    public DbSet<ProductPicture> ProductPictures { get; set; }

    //Logs
    public DbSet<AuditType> AuditTypes { get; set; }
    public DbSet<AuditLog> AuditLogs { get; set; }
    public DbSet<ErrorLog> ErrorLogs { get; set; }
    public DbSet<SmsTemplate> SmsTemplates { get; set; }

    public DbSet<GiftCard> GiftCards { get; set; }

    public DbSet<GiftCardTransaction> GiftCardTransactions { get; set; }

    //Deliveries
    public DbSet<ShippingService> ShippingServices { get; set; }
    public DbSet<DeliveryCode> DeliveryCodes { get; set; }
    public DbSet<DeliveryModeDateMap> DeliveryModeDateMappings { get; set; }
    public DbSet<DeliveryShortCode> DeliveryShortCodes { get; set; }

    //Delivery Zone
    public DbSet<DeliveryZone> DeliveryZones { get; set; }

    public DbSet<DeliverySlot> DeliverySlots { get; set; }
    public DbSet<DeliverySlotCutOff> DeliverySlotCutOffs { get; set; }
    public DbSet<DeliveryMode> DeliveryModes { get; set; }
    public DbSet<DeliverySlotModeMap> DeliverySlotModeMaps { get; set; }

    //Employees
    public DbSet<Employee> Employees { get; set; }

    public DbSet<DeliverySlotZoneMap> DeliverySlotZoneMaps { get; set; }
    public DbSet<DeliveryZoneCoordinate> DeliveryZoneCoordinates { get; set; }

    // Scheduler Setting
    public DbSet<SchedulerSetting> SchedulerSettings { get; set; }

    //Queued Email
    public DbSet<QueuedEmail> QueuedEmails { get; set; }

    public DbSet<MessageTemplate> MessageTemplates { get; set; }

    //Sms Histories
    public DbSet<SmsHistory> SmsHistories { get; set; }

    public DbSet<CheckInOut> CheckInOuts { get; set; }

    public DbSet<ProductRecipe> ProductRecipes { get; set; }

    //Discounts
    public DbSet<Discount> Discounts { get; set; }

    //Sales Commissions
    public DbSet<Commission> Commissions { get; set; }
    public DbSet<CommissionOnLocalOrder> CommissionOnLocalOrders { get; set; }
    public DbSet<CommissionOnWireOrder> CommissionOnWireOrders { get; set; }

    public DbSet<WireServiceShop> WireServiceShops { get; set; }

    //Orders
    public DbSet<Order> Orders { get; set; }
    public DbSet<SubOrder> SubOrders { get; set; }

    public DbSet<EcomLogin> EcomLogins { get; set; }

    public DbSet<PaymentHistory> PaymentHistories { get; set; }
    public DbSet<CustomerCardHistory> CustomerCardHistories { get; set; }

    public DbSet<Recipient> Recipients { get; set; }
    public DbSet<DeliveryDetail> RecipientDeliveryDetails { get; set; }
    public DbSet<RecipientPersonalization> RecipientPersonalizations { get; set; }
    public DbSet<OpeningBalance> OpeningBalances { get; set; }
    public DbSet<OrderNote> OrderNotes { get; set; }

    public DbSet<UserCurrentStoreMap> UserCurrentStoreMaps { get; set; }

    // Transactions
    public DbSet<FinancialTransaction> FinancialTransactions { get; set; }
    public DbSet<PaymentTransactionCode> PaymentTransactionCodes { get; set; }
    public DbSet<CreditCardSetup> CreditCardSetups { get; set; }
    public DbSet<WireServiceAllocationSetting> WireServiceAllocationSettings { get; set; }

    //Wire Service
    public DbSet<WireServiceSetup> WireServiceSetups { get; set; }
    public DbSet<BatchDetail> BatchDetails { get; set; }
    public DbSet<BatchAccount> BatchAccounts { get; set; }
    public DbSet<BatchInvoice> BatchedInvoices { get; set; }
    public DbSet<WireServiceSender> WireServiceSenders { get; set; }
    public DbSet<WireServiceMessage> WireServiceMessages { get; set; }
    public DbSet<WireServiceOrderAdditionalData> WireServiceOrderAdditionalDatas { get; set; }

    // POS payment
    public DbSet<PaymentMaster> PaymentMasters { get; set; }
    public DbSet<PaymentDetail> PaymentDetails { get; set; }

    // misc order
    public DbSet<MiscOrder> MiscOrders { get; set; }

    //DeliveryManagement
    public DbSet<Trip> Trips { get; set; }
    public DbSet<TripSubOrderMap> TripSubOrderMaps { get; set; }
    public DbSet<DriverStatusTracker> DriverStatusTrackers { get; set; }
    public DbSet<DeliverySlotSubOrderMap> DeliverySlotSubOrderMaps { get; set; }

    //Tomtom
    public DbSet<TomTomApiKeySettings> TomTomApiKeySettings { get; set; }
    public DbSet<HouseAccountBillingHistory> HouseAccountBillingHistories { get; set; }
    public DbSet<ProductStoreMap> ProductStoreMaps { get; set; }

    //PrintNode
    public DbSet<PrinterSetup> PrinterSetups { get; set; }
    public DbSet<Printer> Printers { get; set; }
    public DbSet<Computer> Computers { get; set; }

    //Unapproved Credit Card Order
    public DbSet<UnapprovedCreditCardOrder> UnapprovedCreditCardOrders { get; set; }

    //Message
    public DbSet<Message> Messages { get; set; }
    public DbSet<MessageDelivery> MessageDeliveries { get; set; }

    //Card Design Setting
    public DbSet<CardDesignSetting> CardDesignSettings { get; set; }

    #endregion

    #region Ctor

    public ClientPortalDbContext(DbContextOptions<ClientPortalDbContext> options)
        : base(options) { }

    #endregion

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        /* Include modules to your migration db context */

        builder.ConfigurePermissionManagement();
        builder.ConfigureSettingManagement();
        builder.ConfigureBackgroundJobs();
        builder.ConfigureAuditLogging();
        builder.ConfigureFeatureManagement();
        builder.ConfigureIdentity();
        builder.ConfigureOpenIddict();
        builder.ConfigureTenantManagement();
        builder.ConfigureBlobStoring();

        builder.Entity<Country>(b =>
        {
            b.ToTable(ClientPortalConsts.DbTablePrefix + "Country", ClientPortalConsts.DbSchema);
            b.ConfigureByConvention();
            b.Property(x => x.Name).IsRequired().HasMaxLength(100);
            b.Property(x => x.TwoLetterIsoCode).HasMaxLength(2);
            b.Property(x => x.ThreeLetterIsoCode).HasMaxLength(3);
        });

        builder.Entity<StateProvince>(b =>
        {
            b.ToTable(
                ClientPortalConsts.DbTablePrefix + "StateProvince",
                ClientPortalConsts.DbSchema
            );
            b.ConfigureByConvention();
            b.Property(x => x.Name).IsRequired().HasMaxLength(100);
            b.Property(x => x.Abbreviation).HasMaxLength(100);
            b.Property(x => x.CountryId).IsRequired();
            b.HasOne<Country>()
                .WithMany()
                .HasForeignKey(x => x.CountryId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<CustomerComment>(b =>
        {
            b.ToTable(
                ClientPortalConsts.DbTablePrefix + "CustomerComments",
                ClientPortalConsts.DbSchema
            );
            b.ConfigureByConvention(); //auto configure for the base class props
            b.Property(x => x.Comment).IsRequired();
        });

        builder.Entity<ValueType>(b =>
        {
            b.ToTable(ClientPortalConsts.DbTablePrefix + "ValueType", ClientPortalConsts.DbSchema);
            b.HasIndex(x => x.Name);
            b.ConfigureByConvention();
            b.ConfigureSoftDelete();
            b.Property(x => x.Name).IsRequired().HasMaxLength(200);
        });

        builder.Entity<Value>(b =>
        {
            b.ToTable(ClientPortalConsts.DbTablePrefix + "Value", ClientPortalConsts.DbSchema);
            b.HasIndex(x => x.Name);
            b.ConfigureByConvention();
            b.ConfigureSoftDelete();
            b.Property(x => x.Name).IsRequired().HasMaxLength(200);
            b.HasOne<ValueType>().WithMany().HasForeignKey(x => x.ValueTypeId).IsRequired();
        });

        builder.Entity<Shop>(b =>
        {
            b.ToTable(ClientPortalConsts.DbTablePrefix + "Shop", ClientPortalConsts.DbSchema);
            b.HasIndex(x => x.Name);
            b.ConfigureByConvention();
            b.ConfigureSoftDelete();
            b.Property(x => x.Name).IsRequired().HasMaxLength(500);
            b.Property(x => x.ShopCode).IsRequired().HasMaxLength(50);
            b.Property(x => x.ZipCode).IsRequired().HasMaxLength(50);
            b.Property(x => x.Phone).IsRequired(false).HasMaxLength(20);
            b.Property(x => x.Email).IsRequired(false).HasMaxLength(500);
            b.Property(x => x.MasDirectId).HasMaxLength(50);
            b.Property(x => x.MinOrderAmount).HasColumnType("decimal(18,4)");
        });

        builder.Entity<Customer>(b =>
        {
            b.ToTable(ClientPortalConsts.DbTablePrefix + "Customer", ClientPortalConsts.DbSchema);
            b.HasIndex(x => x.Name);
            b.HasIndex(x => x.CustomerId).IsUnique();
            b.ConfigureByConvention();
            b.ConfigureSoftDelete();
            b.ConfigureAuditedAggregateRoot();
            b.Property(x => x.CustomerId).IsRequired();
            b.Property(x => x.Name).IsRequired().HasMaxLength(200);
            b.Property(x => x.Address1).IsRequired().HasMaxLength(500);
            b.Property(x => x.Address2).IsRequired(false).HasMaxLength(200);
            b.Property(x => x.CountryId).IsRequired();
            b.Property(x => x.StateProvinceId).IsRequired();
            b.Property(x => x.City).IsRequired().HasMaxLength(100);
            b.Property(x => x.Zip).HasMaxLength(100);
            b.Property(x => x.Fax).IsRequired(false).HasMaxLength(200);
            b.Property(x => x.StatusValueId).IsRequired();
            b.Property(x => x.AcctClassValueId).IsRequired();
            b.Property(x => x.StoreId).IsRequired();
            b.Property(x => x.TermValueId).IsRequired();
            b.Property(x => x.InvoicePaymentSchedulerValueId).IsRequired();
            b.Property(x => x.CustomerReference).IsRequired(false).HasMaxLength(200);
            b.Property(x => x.Discount).HasColumnType("decimal(18,4)");
            b.Property(x => x.DiscountOnWireout).HasColumnType("decimal(18,4)");
            b.Property(x => x.YTDPayments).HasColumnType("decimal(18,4)");
            b.Property(x => x.LYTDPayments).HasColumnType("decimal(18,4)");
            b.Property(x => x.LifetimePayments).HasColumnType("decimal(18,4)");
            b.Property(x => x.LifetimeCreditLimit).HasColumnType("decimal(18,4)");
            b.Property(x => x.YTDAmount).HasColumnType("decimal(18,4)");
            b.Property(x => x.LYTDsalesAmount).HasColumnType("decimal(18,4)");
            b.Property(x => x.LifetimeSalesAmount).HasColumnType("decimal(18,4)");
            b.Property(x => x.Comment).IsRequired(false);
            b.Property(x => x.TaxCertificate).HasMaxLength(200);
            b.Property(x => x.DeliveryCharge).HasColumnType("decimal(18,4)");
        });

        builder.Entity<StoreWorkHour>(b =>
        {
            b.ToTable(
                ClientPortalConsts.DbTablePrefix + "StoreWorkHours",
                ClientPortalConsts.DbSchema
            );
            b.ConfigureByConvention();
            b.Property(x => x.StartTime).IsRequired(false).HasMaxLength(8);
            b.Property(x => x.EndTime).IsRequired(false).HasMaxLength(8);
        });

        builder.Entity<EmailDirectory>(b =>
        {
            b.ToTable(
                ClientPortalConsts.DbTablePrefix + "EmailDirectory",
                ClientPortalConsts.DbSchema
            );
            b.HasIndex(x => x.Email);
            b.ConfigureByConvention();
            b.Property(x => x.Email).IsRequired().HasMaxLength(200);
        });

        builder.Entity<PhoneDirectory>(b =>
        {
            b.ToTable(
                ClientPortalConsts.DbTablePrefix + "PhoneDirectory",
                ClientPortalConsts.DbSchema
            );
            b.HasIndex(x => x.PhoneNumber);
            b.ConfigureByConvention();
            b.Property(x => x.PhoneNumber).IsRequired().HasMaxLength(50);
        });

        builder.Entity<Vehicle>(b =>
        {
            b.ToTable(ClientPortalConsts.DbTablePrefix + "Vehicles", ClientPortalConsts.DbSchema);
            b.ConfigureByConvention();
            b.Property(x => x.LicensePlate).IsRequired().HasMaxLength(30);
            b.Property(x => x.Name).IsRequired().HasMaxLength(50);
            b.Property(x => x.VIN).IsRequired().HasMaxLength(200);
            b.Property(x => x.Model).IsRequired(false).HasMaxLength(200);
            b.Property(x => x.StatusValueId).IsRequired();
            b.HasIndex(x => x.VehicleNo);
        });

        builder.Entity<Store>(b =>
        {
            b.ToTable(ClientPortalConsts.DbTablePrefix + "Store", ClientPortalConsts.DbSchema);
            b.HasIndex(x => x.StoreCode);
            b.ConfigureByConvention();
            b.ConfigureSoftDelete();
            b.Property(x => x.StoreCode).HasMaxLength(50);
            b.Property(x => x.ContactName).IsRequired(false).HasMaxLength(500);
            b.Property(x => x.Email).HasMaxLength(500);
            b.Property(x => x.AddressLine1).HasMaxLength(500);
            b.Property(x => x.AddressLine2).IsRequired(false).HasMaxLength(500);
            b.Property(x => x.City).HasMaxLength(200);
            b.Property(x => x.ZipCode).HasMaxLength(50);
            b.Property(x => x.Phone).HasMaxLength(20);
            b.Property(x => x.FaxNumber).IsRequired(false).HasMaxLength(50);
            b.Property(x => x.DateTimeFormate).IsRequired(false).HasMaxLength(10);
            b.Property(x => x.FacebookUrl).IsRequired(false).HasMaxLength(500);
            b.Property(x => x.TwitterUrl).IsRequired(false).HasMaxLength(500);
            b.Property(x => x.PinterestUrl).IsRequired(false).HasMaxLength(500);
            b.Property(x => x.SalesTax).HasColumnType("decimal(18,4)");
            b.Property(x => x.Latitude).HasColumnType("decimal(9, 6)");
            b.Property(x => x.Longitude).HasColumnType("decimal(9, 6)");
            b.Property(x => x.ReceiptFooterNote).IsRequired(false);
        });

        builder.Entity<MessageShortCut>(b =>
        {
            b.ToTable(
                ClientPortalConsts.DbTablePrefix + "MessageShortCut",
                ClientPortalConsts.DbSchema
            );
            b.HasIndex(x => x.ShortCut);
            b.ConfigureByConvention();
            b.Property(x => x.ShortCut).IsRequired().HasMaxLength(20);
            b.Property(x => x.Description).IsRequired();
        });

        builder.Entity<Product>(b =>
        {
            b.ToTable(ClientPortalConsts.DbTablePrefix + "Product", ClientPortalConsts.DbSchema);
            b.HasIndex(x => x.ProductCode);
            b.HasIndex(x => x.Sku);
            b.ConfigureByConvention();
            b.ConfigureSoftDelete();
            b.Property(x => x.ProductCode).HasMaxLength(50);
            b.Property(x => x.Name).HasMaxLength(500);
            b.Property(x => x.Sku).HasMaxLength(50);
            b.Property(x => x.DepartmentValueId).IsRequired(false);
            b.Property(x => x.CareCodeValueId).IsRequired(false);
            b.Property(x => x.BinLocation).IsRequired(false).HasMaxLength(200);
            b.Property(x => x.WireServiceId).IsRequired(false);
            b.Property(x => x.CommitQuantityLeadTime).IsRequired(false).HasMaxLength(200);
            b.Property(x => x.Committed).IsRequired(false).HasMaxLength(200);
            b.Property(x => x.ReOrderLevel).IsRequired(false).HasMaxLength(200);
            b.Property(x => x.SeasonalAvailabilityStartDate).IsRequired(false);
            b.Property(x => x.SeasonalAvailabilityEndDate).IsRequired(false);
            b.Property(x => x.WireServiceId).IsRequired(false);
            b.Property(x => x.BasePrice).HasColumnType("decimal(18,4)");
            b.Property(x => x.MidPrice).HasColumnType("decimal(18,4)");
            b.Property(x => x.HighPrice).HasColumnType("decimal(18,4)");
            b.Property(x => x.UnitCost).HasColumnType("decimal(18,4)");
            b.Property(x => x.AverageCost).HasColumnType("decimal(18,4)");
            b.Property(x => x.LaborCost).HasColumnType("decimal(18,4)");
            b.Property(x => x.SeasonalPrice).HasColumnType("decimal(18,4)");
            b.Property(x => x.ProductCategoryType).IsRequired(false);
            b.Property(x => x.WireOut).HasColumnType("decimal(18,4)");
        });

        builder.Entity<Picture>(b =>
        {
            b.ToTable(ClientPortalConsts.DbTablePrefix + "Picture", ClientPortalConsts.DbSchema);
            b.ConfigureByConvention();
            b.Property(x => x.MimeType).HasMaxLength(40);
            b.Property(x => x.AltAttribute).IsRequired(false);
            b.Property(x => x.TitleAttribute).IsRequired(false);
        });

        builder.Entity<PictureBinary>(b =>
        {
            b.ToTable(
                ClientPortalConsts.DbTablePrefix + "PictureBinary",
                ClientPortalConsts.DbSchema
            );
            b.ConfigureByConvention();
            b.HasOne<Picture>().WithMany().HasForeignKey(x => x.PictureId).IsRequired();
        });

        builder.Entity<ProductPicture>(b =>
        {
            b.ToTable(
                ClientPortalConsts.DbTablePrefix + "Product_Picture_Mapping",
                ClientPortalConsts.DbSchema
            );
            b.ConfigureByConvention();
            b.HasOne<Picture>().WithMany().HasForeignKey(x => x.PictureId).IsRequired();
            b.HasOne<Product>().WithMany().HasForeignKey(x => x.ProductId).IsRequired();
        });

        builder.Entity<AuditType>(b =>
        {
            b.ToTable(
                ClientPortalConsts.DbTablePrefix + nameof(AuditType),
                ClientPortalConsts.DbSchema
            );
            b.ConfigureByConvention();
            b.Property(x => x.SystemKeyWord).IsRequired().HasMaxLength(100);
            b.Property(x => x.Name).IsRequired().HasMaxLength(200);
            b.Property(x => x.IsActive).IsRequired();
        });

        builder.Entity<AuditLog>(b =>
        {
            b.ToTable(
                ClientPortalConsts.DbTablePrefix + nameof(AuditLog),
                ClientPortalConsts.DbSchema
            );
            b.ConfigureByConvention();
            b.HasOne(x => x.AuditType)
                .WithMany()
                .HasForeignKey(x => x.AuditTypeId)
                .IsRequired()
                .OnDelete(DeleteBehavior.NoAction);
            b.Property(x => x.Comment).IsRequired();
            b.Property(x => x.IpAddress).IsRequired().HasMaxLength(100);
            b.Property(x => x.EntityName).IsRequired(false).HasMaxLength(400);
            b.Property(x => x.EntityId).IsRequired(false);
        });

        builder.Entity<ErrorLog>(b =>
        {
            b.ToTable(
                ClientPortalConsts.DbTablePrefix + nameof(ErrorLog),
                ClientPortalConsts.DbSchema
            );
            b.Property(x => x.IpAddress).HasMaxLength(100);
            b.Property(x => x.TenantName).HasMaxLength(100);
        });

        builder.Entity<SmsTemplate>(b =>
        {
            b.ToTable(
                ClientPortalConsts.DbTablePrefix + nameof(SmsTemplate),
                ClientPortalConsts.DbSchema
            );
            b.ConfigureByConvention();
            b.Property(x => x.SystemName).IsRequired().HasMaxLength(100);
            b.Property(x => x.DisplayName).IsRequired().HasMaxLength(200);
            b.Property(x => x.TemplateContent).IsRequired();
        });

        builder.Entity<GiftCard>(b =>
        {
            b.ToTable(ClientPortalConsts.DbTablePrefix + "GiftCards", ClientPortalConsts.DbSchema);
            b.ConfigureByConvention();
            b.ConfigureSoftDelete();
            b.Property(x => x.CardNumber).IsRequired().HasMaxLength(50);
            b.Property(x => x.CustomerName).IsRequired(false);
            b.Property(x => x.Balance).IsRequired().HasColumnType("decimal(18,2)");
            b.Property(x => x.StartingAmount).IsRequired().HasColumnType("decimal(18,2)");
        });

        builder.Entity<GiftCardTransaction>(b =>
        {
            b.ToTable(
                ClientPortalConsts.DbTablePrefix + "GiftCardTransactions",
                ClientPortalConsts.DbSchema
            );
            b.ConfigureByConvention();
            b.Property(x => x.UsedAmount).IsRequired().HasColumnType("decimal(18,2)");
            b.Property(x => x.StartingAmount).IsRequired().HasColumnType("decimal(18,2)");
            b.Property(x => x.Balance).IsRequired().HasColumnType("decimal(18,2)");
            b.HasOne<GiftCard>().WithMany().HasForeignKey(x => x.GiftCardId).IsRequired(false);
        });

        builder.Entity<ShippingService>(b =>
        {
            b.ToTable(
                ClientPortalConsts.DbTablePrefix + nameof(ShippingService),
                ClientPortalConsts.DbSchema
            );
            b.ConfigureByConvention();
            b.Property(x => x.Name).IsRequired().HasMaxLength(200);
            b.Property(x => x.Status).IsRequired();
        });

        builder.Entity<DeliveryZone>(b =>
        {
            b.ToTable(
                ClientPortalConsts.DbTablePrefix + $"{nameof(DeliveryZone)}s",
                ClientPortalConsts.DbSchema
            );
            b.ConfigureByConvention();
            b.ConfigureFullAuditedAggregateRoot();
            b.HasIndex(x => x.Name);
            b.Property(x => x.Name).IsRequired().HasMaxLength(200);
            b.Property(x => x.ZipCode).HasMaxLength(20);
            b.Property(x => x.DeliveryFee).HasColumnType("decimal(18,4)");
            b.Property(x => x.Within2HrDeliveryFee).HasColumnType("decimal(18,4)");
            b.Property(x => x.Within3HrDeliveryFee).HasColumnType("decimal(18,4)");
            b.Property(x => x.Within4HrDeliveryFee).HasColumnType("decimal(18,4)");
            b.Property(x => x.ExpressDeliveryFee).HasColumnType("decimal(18,4)");
            b.Property(x => x.SundayDeliveryFee).HasColumnType("decimal(18,4)");
            b.Property(x => x.WeddingDayDeliveryFee).HasColumnType("decimal(18,4)");
            b.Property(x => x.FutureDeliveryFee).HasColumnType("decimal(18,4)");
            b.Property(x => x.FutureWithin2HrDeliveryFee).HasColumnType("decimal(18,4)");
            b.Property(x => x.FutureWithin3HrDeliveryFee).HasColumnType("decimal(18,4)");
            b.Property(x => x.FutureWithin4HrDeliveryFee).HasColumnType("decimal(18,4)");
            b.Property(x => x.SalesTax).HasColumnType("decimal(18,4)");
        });

        builder.Entity<DeliveryCode>(b =>
        {
            b.ToTable(
                ClientPortalConsts.DbTablePrefix + nameof(DeliveryCode),
                ClientPortalConsts.DbSchema
            );
            b.ConfigureByConvention();
            b.Property(x => x.Code).IsRequired().HasMaxLength(20);
            b.Property(x => x.ShortDescription);
            b.Property(x => x.LongDescription);
            b.Property(x => x.StatusCategory).IsRequired();
            b.Property(x => x.SendProblemBox).IsRequired();
            b.Property(x => x.ForceSignByEntry).IsRequired();
            b.Property(x => x.LeftAtAddressEntry).IsRequired();
            b.Property(x => x.PhoneSystemCode).HasMaxLength(200);
            b.Property(x => x.PhoneSystemMsgCode).HasMaxLength(200);
            b.Property(x => x.DepartmentResponse);
            b.Property(x => x.WsmCode1).HasMaxLength(200);
            b.Property(x => x.WsmCode2).HasMaxLength(200);
            b.Property(x => x.EmailFileName).HasMaxLength(500);
            b.Property(x => x.EmailSubject).HasMaxLength(500);
        });

        builder.Entity<DeliverySlot>(b =>
        {
            b.ToTable(
                ClientPortalConsts.DbTablePrefix + "DeliverySlots",
                ClientPortalConsts.DbSchema
            );
            b.ConfigureByConvention();
            b.HasIndex(x => x.Name);
            b.Property(x => x.Name).HasMaxLength(200);
            b.HasOne<DeliveryMode>()
                .WithMany(x => x.DeliverySlots)
                .HasForeignKey(e => e.DeliveryModeId);
        });

        builder.Entity<DeliverySlotCutOff>(b =>
        {
            b.ToTable(
                ClientPortalConsts.DbTablePrefix + "DeliverySlotCutOffs",
                ClientPortalConsts.DbSchema
            );
            b.ConfigureByConvention();
            b.HasOne<DeliverySlot>().WithMany().HasForeignKey(x => x.DeliverySlotId).IsRequired();
        });

        builder.Entity<DeliveryMode>(b =>
        {
            b.ToTable(
                ClientPortalConsts.DbTablePrefix + "DeliveryModes",
                ClientPortalConsts.DbSchema
            );
            b.HasIndex(x => x.Name);
            b.Property(x => x.Name).IsRequired().HasMaxLength(200);
        });

        builder.Entity<DeliverySlotModeMap>(b =>
        {
            b.ToTable(
                ClientPortalConsts.DbTablePrefix + "DeliverySlotModeMaps",
                ClientPortalConsts.DbSchema
            );
        });

        builder.Entity<DeliveryModeDateMap>(b =>
        {
            b.ToTable(
                ClientPortalConsts.DbTablePrefix + "DeliveryModeDateMaps",
                ClientPortalConsts.DbSchema
            );
        });

        builder.Entity<Employee>(b =>
        {
            b.ToTable(ClientPortalConsts.DbTablePrefix + "Employees", ClientPortalConsts.DbSchema);
            b.HasIndex(x => x.EmployeeId);
            b.ConfigureByConvention();
            b.Property(x => x.FirstName).IsRequired().HasMaxLength(200);
            b.Property(x => x.MiddleName).IsRequired(false).HasMaxLength(200);
            b.Property(x => x.LastName).IsRequired().HasMaxLength(200);
            b.Property(x => x.DisplayName).IsRequired().HasMaxLength(500);
            b.Property(x => x.Address1).IsRequired().HasMaxLength(500);
            b.Property(x => x.Address2).IsRequired(false).HasMaxLength(500);
            b.Property(x => x.City).IsRequired().HasMaxLength(500);
            b.Property(x => x.Zipcode).IsRequired().HasMaxLength(20);
            b.Property(x => x.UserName).IsRequired().HasMaxLength(500);
            b.Property(x => x.Password).IsRequired().HasMaxLength(500);
            b.Property(x => x.Pin).IsRequired().HasMaxLength(500);
            b.Property(x => x.Email).IsRequired(false).HasMaxLength(500);
            b.Property(x => x.EmployeeId).IsRequired().HasMaxLength(20);
            b.Property(x => x.ContactPersonName).IsRequired().HasMaxLength(200);
            b.Property(x => x.ContactPersonPhone).IsRequired().HasMaxLength(50);
            b.Property(x => x.PayoutAmount).HasColumnType("decimal(18,4)");
        });

        builder.Entity<QueuedEmail>(b =>
        {
            b.ToTable(
                ClientPortalConsts.DbTablePrefix + nameof(QueuedEmail),
                ClientPortalConsts.DbSchema
            );
            b.ConfigureByConvention();
        });

        builder.Entity<DeliverySlotZoneMap>(b =>
        {
            b.ToTable(
                ClientPortalConsts.DbTablePrefix + "DeliverySlotZoneMaps",
                ClientPortalConsts.DbSchema
            );
        });

        builder.Entity<DeliveryZoneCoordinate>(b =>
        {
            b.ToTable(
                ClientPortalConsts.DbTablePrefix + "DeliveryZoneCoordinates",
                ClientPortalConsts.DbSchema
            );
            b.HasIndex(x => x.DeliveryZoneId);
            b.Property(x => x.Latitude).HasColumnType("decimal(18,4)");
            b.Property(x => x.Longitude).HasColumnType("decimal(18,4)");
        });

        builder.Entity<SchedulerSetting>(b =>
        {
            b.ToTable(
                ClientPortalConsts.DbTablePrefix + "SchedulerSettings",
                ClientPortalConsts.DbSchema
            );
            b.HasIndex(x => x.Name);
            b.ConfigureByConvention();
            b.ConfigureAuditedAggregateRoot();
            b.ConfigureSoftDelete();
            b.Property(x => x.Name).IsRequired().HasMaxLength(500);
        });

        builder.Entity<MessageTemplate>(b =>
        {
            b.ToTable(
                ClientPortalConsts.DbTablePrefix + nameof(MessageTemplate),
                ClientPortalConsts.DbSchema
            );
            b.ConfigureByConvention();
        });

        builder.Entity<CheckInOut>(b =>
        {
            b.ToTable(ClientPortalConsts.DbTablePrefix + "CheckInOut", ClientPortalConsts.DbSchema);
            b.ConfigureByConvention();
            b.Property(x => x.EmployeeId).HasMaxLength(50);
        });

        builder.Entity<SmsHistory>(b =>
        {
            b.ToTable(
                ClientPortalConsts.DbTablePrefix + "SmsHistories",
                ClientPortalConsts.DbSchema
            );
            b.ConfigureByConvention();
            b.Property(x => x.RecipientNumber).IsRequired().HasMaxLength(30);
            b.Property(x => x.Message).IsRequired().HasMaxLength(2000);
        });

        builder.Entity<ProductRecipe>(b =>
        {
            b.ToTable(
                $"{ClientPortalConsts.DbTablePrefix}ProductRecipes",
                ClientPortalConsts.DbSchema
            );
            b.HasIndex(x => x.MasterProductId);
            b.ConfigureByConvention();
            b.Property(x => x.BasePrice).HasColumnType("decimal(18,4)");
            b.Property(x => x.TotalPrice).HasColumnType("decimal(18,4)");
        });

        builder.Entity<Discount>(b =>
        {
            b.ToTable(ClientPortalConsts.DbTablePrefix + "Discounts", ClientPortalConsts.DbSchema);
            b.HasIndex(x => x.DiscountCode);
            b.Property(x => x.DiscountCode).HasMaxLength(50);
            b.Property(x => x.DiscountAmount).HasColumnType("decimal(18,4)");
        });

        builder.Entity<Commission>(b =>
        {
            b.ToTable(
                ClientPortalConsts.DbTablePrefix + $"{nameof(Commission)}s",
                ClientPortalConsts.DbSchema
            );
            b.ConfigureByConvention();
            b.Property(x => x.PickupOrderAboveLimit).IsRequired().HasColumnType("decimal(18,2)");
            b.Property(x => x.PickupOrderBelowLimit).IsRequired().HasColumnType("decimal(18,2)");
            b.Property(x => x.OutgoingWireOrderBonusOver100Order)
                .IsRequired()
                .HasColumnType("decimal(18,2)");
        });

        builder.Entity<CommissionOnLocalOrder>(b =>
        {
            b.ToTable(
                ClientPortalConsts.DbTablePrefix + $"{nameof(CommissionOnLocalOrder)}s",
                ClientPortalConsts.DbSchema
            );
            b.ConfigureByConvention();
            b.HasOne<Commission>()
                .WithMany()
                .HasForeignKey(clo => clo.CommissionId)
                .OnDelete(DeleteBehavior.Cascade);
            b.Property(x => x.LocalOrderMinValue).IsRequired().HasColumnType("decimal(18,2)");
            b.Property(x => x.LocalOrderMaxValue).IsRequired().HasColumnType("decimal(18,2)");
            b.Property(x => x.PayoutAmount).IsRequired().HasColumnType("decimal(18,2)");
        });

        builder.Entity<CommissionOnWireOrder>(b =>
        {
            b.ToTable(
                ClientPortalConsts.DbTablePrefix + $"{nameof(CommissionOnWireOrder)}s",
                ClientPortalConsts.DbSchema
            );
            b.ConfigureByConvention();
            b.HasOne<Commission>()
                .WithMany()
                .HasForeignKey(cwo => cwo.CommissionId)
                .OnDelete(DeleteBehavior.Cascade);
            b.Property(x => x.WireOrderMinValue).IsRequired().HasColumnType("decimal(18,2)");
            b.Property(x => x.WireOrderMaxValue).IsRequired().HasColumnType("decimal(18,2)");
            b.Property(x => x.Commission).IsRequired().HasColumnType("decimal(18,2)");
        });

        builder.Entity<WireServiceShop>(b =>
        {
            b.ToTable(
                $"{ClientPortalConsts.DbTablePrefix}WireServiceShop",
                ClientPortalConsts.DbSchema
            );
            b.ConfigureByConvention();
            b.ConfigureSoftDelete();
            b.Property(x => x.Account).HasMaxLength(200);
            b.Property(x => x.HeadquarterCode).HasMaxLength(100);
            b.Property(x => x.UserId).HasMaxLength(100);
            b.Property(x => x.Password).HasMaxLength(100);
            b.Property(x => x.MemberCode).HasMaxLength(100);
            b.Property(x => x.InterfaceId).HasMaxLength(200);
            b.Property(x => x.ApiUrl).HasMaxLength(500);
            b.Property(x => x.CrossRefShopCode).HasMaxLength(200);
            b.Property(x => x.FloristAuthShopCode).HasMaxLength(200);
        });

        builder.Entity<DeliveryShortCode>(b =>
        {
            b.ToTable(
                ClientPortalConsts.DbTablePrefix + "DeliveryShortCodes",
                ClientPortalConsts.DbSchema
            );
            b.ConfigureByConvention();
            b.Property(x => x.Code).HasMaxLength(50);
            b.Property(x => x.Name).HasMaxLength(500);
            b.Property(x => x.Address1).HasMaxLength(500);
            b.Property(x => x.Address2).HasMaxLength(500);
            b.Property(x => x.City).HasMaxLength(100);
            b.Property(x => x.CountryId).HasColumnType("uniqueidentifier");
            b.Property(x => x.StateProvinceId).HasColumnType("uniqueidentifier");
            b.Property(x => x.ZipCode).HasMaxLength(50);
            b.Property(x => x.StoreId).HasColumnType("uniqueidentifier");
            b.Property(x => x.ZoneId).HasColumnType("uniqueidentifier");
            b.Property(x => x.PhoneNumber).HasMaxLength(20);
            b.Property(x => x.DeliveryType);
            b.Property(x => x.SpecialDeliveryCharge).HasColumnType("decimal(18,4)");
            b.Property(x => x.SpecialInstruction);
        });

        builder.Entity<Order>(b =>
        {
            b.ToTable(ClientPortalConsts.DbTablePrefix + "Orders", ClientPortalConsts.DbSchema);
            b.ConfigureByConvention();
            b.ConfigureAuditedAggregateRoot();
            b.ConfigureSoftDelete();
            b.Property(x => x.OrderTotal).HasColumnType("decimal(18,4)");
            b.Property(x => x.DeliveryTotal).HasColumnType("decimal(18,4)");
            b.Property(x => x.OrderDiscount).HasColumnType("decimal(18,4)");
            b.Property(x => x.TipAmount).HasColumnType("decimal(18,4)");
            b.Property(x => x.PaidAmount).HasColumnType("decimal(18,4)");
            b.Property(x => x.TaxAmount).HasColumnType("decimal(18,4)");
            b.Property(x => x.EmployeeId).HasMaxLength(20).HasDefaultValue(string.Empty);
            b.Property(x => x.OrderNumber)
                .Metadata.SetAfterSaveBehavior(PropertySaveBehavior.Ignore);
            b.Property(x => x.ChangeDueAmount).HasColumnType("decimal(18,4)");

            b.HasOne(o => o.AssignedUser)
                .WithOne()
                .HasForeignKey<Order>(o => o.AssignedUserId)
                .OnDelete(DeleteBehavior.SetNull);

            b.HasIndex(e => new
                {
                    e.TenantId,
                    e.WireServiceType,
                    e.WireServiceOrderId,
                })
                .IsUnique()
                .HasFilter("[WireServiceOrderId] IS NOT NULL");
        });

        builder.Entity<SubOrder>(b =>
        {
            b.ToTable(ClientPortalConsts.DbTablePrefix + "SubOrders", ClientPortalConsts.DbSchema);
            b.ConfigureByConvention();
            b.ConfigureAuditedAggregateRoot();
            b.ConfigureSoftDelete();
            b.HasOne<Order>().WithMany(x => x.SubOrders).HasForeignKey(x => x.OrderId);
            b.Property(e => e.SubOrderNumber)
                .Metadata.SetAfterSaveBehavior(PropertySaveBehavior.Ignore);
            b.HasOne(x => x.DeliveryDetail)
                .WithOne()
                .HasForeignKey<SubOrder>(x => x.DeliveryDetailId)
                .OnDelete(DeleteBehavior.Cascade);

            b.HasOne(x => x.Product)
                .WithMany()
                .HasForeignKey(x => x.ProductId)
                .OnDelete(DeleteBehavior.NoAction);

            b.Property(x => x.UnitPrice).HasColumnType("decimal(18,4)");
            b.Property(x => x.SubTotal).HasColumnType("decimal(18,4)");
            b.Property(x => x.DeliveryFee).HasColumnType("decimal(18,4)");
            b.Property(x => x.DiscountAmount).HasColumnType("decimal(18,4)");
            b.Property(x => x.RelayFee).HasColumnType("decimal(18,4)");
            b.Property(x => x.CutOffFee).HasColumnType("decimal(18,4)");
            b.Property(x => x.ExpressFee).HasColumnType("decimal(18,4)");
            b.Property(x => x.WireOutFee).HasColumnType("decimal(18,4)");
            b.Property(x => x.TimeReqFee).HasColumnType("decimal(18,4)");
            b.Property(x => x.SundryFee).HasColumnType("decimal(18,4)");
            b.Property(x => x.WeddingFee).HasColumnType("decimal(18,4)");
            b.Property(x => x.OrderDetails).HasMaxLength(500);
            b.Property(x => x.SalesTax).HasColumnType("decimal(18,4)");

            b.HasIndex(x => x.OrderId);
            b.HasIndex(x => x.DeliveryDetailId);
            b.HasIndex(x => x.RecipientId);
        });

        builder.Entity<EcomLogin>(b =>
        {
            b.ToTable(ClientPortalConsts.DbTablePrefix + "EcomLogins", ClientPortalConsts.DbSchema);
            b.ConfigureByConvention();
        });

        builder.Entity<PaymentHistory>(b =>
        {
            b.ToTable(
                ClientPortalConsts.DbTablePrefix + "PaymentHistories",
                ClientPortalConsts.DbSchema
            );
            b.ConfigureByConvention();
            b.ConfigureSoftDelete();
            b.Property(x => x.AuthorizedAmount).HasColumnType("decimal(18,4)");
            b.Property(x => x.AmountCharged).HasColumnType("decimal(18,4)");
            b.Property(x => x.PaymentMethodAdditionalFee).HasColumnType("decimal(18,4)");
        });

        builder.Entity<CustomerCardHistory>(b =>
        {
            b.ToTable(
                ClientPortalConsts.DbTablePrefix + "CustomerCardHistories",
                ClientPortalConsts.DbSchema
            );
            b.ConfigureByConvention();
            b.ConfigureSoftDelete();
        });

        builder.Entity<Recipient>(b =>
        {
            b.ToTable(ClientPortalConsts.DbTablePrefix + "Recipients", ClientPortalConsts.DbSchema);
            b.HasIndex(x => x.FirstName);
            b.ConfigureByConvention();

            b.Property(x => x.FirstName).HasMaxLength(500);
            b.Property(x => x.LastName).HasMaxLength(500);
            b.Property(x => x.Attention).HasMaxLength(500);
            b.Property(x => x.Address1).HasMaxLength(500);
            b.Property(x => x.Address2).HasMaxLength(500);
            b.Property(x => x.City).HasMaxLength(100);
            b.Property(x => x.ZipCode).HasMaxLength(50);
            b.Property(x => x.StateProvinceId);
            b.Property(x => x.CountryId);
        });

        builder.Entity<DeliveryDetail>(b =>
        {
            b.ToTable(
                ClientPortalConsts.DbTablePrefix + "DeliveryDetails",
                ClientPortalConsts.DbSchema
            );
            b.ConfigureByConvention();
            b.Property(x => x.DeliveryFee).HasColumnType("decimal(18,4)");
            b.Property(x => x.RelayFee).HasColumnType("decimal(18,4)");

            b.HasOne<Recipient>()
                .WithMany()
                .HasForeignKey(x => x.RecipientId)
                .OnDelete(DeleteBehavior.Cascade);

            b.HasIndex(x => x.RecipientId);
        });

        builder.Entity<RecipientPersonalization>(b =>
        {
            b.ToTable(
                ClientPortalConsts.DbTablePrefix + "RecipientPersonalizations",
                ClientPortalConsts.DbSchema
            );
            b.ConfigureByConvention();

            b.HasOne<SubOrder>()
                .WithMany(x => x.Personalizations)
                .HasForeignKey(x => x.SubOrderId)
                .OnDelete(DeleteBehavior.Cascade);

            b.HasIndex(b => b.SubOrderId);
        });

        builder.Entity<CustomerHouseAccount>(b =>
        {
            b.ToTable(
                ClientPortalConsts.DbTablePrefix + "CustomerHouseAccounts",
                ClientPortalConsts.DbSchema
            );
            b.HasIndex(e => e.CustomerId);
            b.ConfigureByConvention();
            b.HasOne<Customer>().WithOne().HasForeignKey<CustomerHouseAccount>(e => e.CustomerId);
            b.HasOne<TermsCode>().WithMany().HasForeignKey(e => e.TermsCodeId);

            b.Property(e => e.PreviousMonthBilledAmount).HasColumnType("decimal(18,4)");
            b.Property(e => e.PreviousMonthUnappliedAmount).HasColumnType("decimal(18,4)");
            b.Property(e => e.UnBilledCharge).HasColumnType("decimal(18,4)");
            b.Property(e => e.BilledCharge).HasColumnType("decimal(18,4)");
            b.Property(e => e.Payment).HasColumnType("decimal(18,4)");
            b.Property(e => e.Credit).HasColumnType("decimal(18,4)");
            b.Property(e => e.UnAppliedAmount).HasColumnType("decimal(18,4)");
            b.Property(e => e.RemainingCreditAmount).HasColumnType("decimal(18,4)");
            b.Property(e => e.Balance).HasColumnType("decimal(18,4)");
            b.Property(e => e.CreditLimit).HasColumnType("decimal(18,4)");
            b.Property(e => e.UnBilledCharge).HasColumnType("decimal(18,4)");
            b.Property(e => e.Balance30Days).HasColumnType("decimal(18,4)");
            b.Property(e => e.Balance60Days).HasColumnType("decimal(18,4)");
            b.Property(e => e.Balance90Days).HasColumnType("decimal(18,4)");
            b.Property(e => e.Balance120Days).HasColumnType("decimal(18,4)");
            b.Property(e => e.BalanceOver120Days).HasColumnType("decimal(18,4)");
        });

        builder.Entity<HouseAccountBillingHistory>(b =>
        {
            b.ToTable(
                ClientPortalConsts.DbTablePrefix + "HouseAccountBillingHistories",
                ClientPortalConsts.DbSchema
            );
            b.HasIndex(e => e.CustomerHouseAccountId);
            b.ConfigureByConvention();
            b.Property(e => e.PreviousMonthBilledAmount).HasColumnType("decimal(18,4)");
            b.Property(e => e.PreviousMonthUnappliedAmount).HasColumnType("decimal(18,4)");
            b.Property(e => e.BilledCharge).HasColumnType("decimal(18,4)");
            b.Property(e => e.CurrentAmount).HasColumnType("decimal(18,4)");
            b.Property(e => e.Balance).HasColumnType("decimal(18,4)");
            b.Property(e => e.Balance30Days).HasColumnType("decimal(18,4)");
            b.Property(e => e.Balance60Days).HasColumnType("decimal(18,4)");
            b.Property(e => e.Balance90Days).HasColumnType("decimal(18,4)");
            b.Property(e => e.Balance120Days).HasColumnType("decimal(18,4)");
            b.Property(e => e.BalanceOver120Days).HasColumnType("decimal(18,4)");
            b.HasIndex(e => e.CustomerHouseAccountId);
        });

        builder.Entity<TermsCode>(b =>
        {
            b.ToTable(ClientPortalConsts.DbTablePrefix + "TermsCodes", ClientPortalConsts.DbSchema);
            b.ConfigureByConvention();
            b.Property(x => x.MinimumLateChargeAmount).HasColumnType("decimal(18,4)");
            b.Property(x => x.LateChargePercentage).HasColumnType("decimal(18,4)");
        });

        builder.Entity<OpeningBalance>(b =>
        {
            b.ToTable(
                ClientPortalConsts.DbTablePrefix + "OpeningBalances",
                ClientPortalConsts.DbSchema
            );
            b.ConfigureByConvention();

            b.Property(e => e.Balance).HasColumnType("decimal(18,4)");
            b.Property(e => e.Note).HasMaxLength(500);
        });

        builder.Entity<OrderNote>(b =>
        {
            b.ToTable(ClientPortalConsts.DbTablePrefix + "OrderNotes", ClientPortalConsts.DbSchema);
            b.ConfigureByConvention();

            b.Property(o => o.Note).HasMaxLength(1000);
        });

        builder.Entity<UserCurrentStoreMap>(b =>
        {
            b.ToTable(
                ClientPortalConsts.DbTablePrefix + "UserCurrentStoreMaps",
                ClientPortalConsts.DbSchema
            );
            b.ConfigureByConvention();
            b.HasOne<Store>().WithMany().HasForeignKey(e => e.StoreId).IsRequired(false);
            b.HasIndex(e => e.UserId).IsUnique();
        });

        builder.Entity<FinancialTransaction>(b =>
        {
            b.ToTable(
                ClientPortalConsts.DbTablePrefix + "FinancialTransactions",
                ClientPortalConsts.DbSchema
            );
            b.ConfigureByConvention();

            b.Property(e => e.TotalAmount).HasColumnType("decimal(18,4)");
            b.Property(e => e.PaidAmount).HasColumnType("decimal(18,4)");
            b.Property(e => e.DueAmount).HasColumnType("decimal(18,4)");
            b.Property(e => e.TotalAmount).HasColumnType("decimal(18,4)");

            b.HasOne(e => e.Customer)
                .WithMany()
                .HasForeignKey(e => e.CustomerId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.NoAction);

            b.HasOne(e => e.Order)
                .WithMany()
                .HasForeignKey(e => e.OrderId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.NoAction);

            b.Property(e => e.ReferenceNumber).ValueGeneratedOnAdd().UseIdentityColumn(1);
            b.Property(e => e.ReferenceNumber)
                .Metadata.SetAfterSaveBehavior(PropertySaveBehavior.Ignore);
            b.HasIndex(e => e.ReferenceNumber).IsUnique();
            b.HasIndex(e => e.TransactionNumber).IsUnique();

            b.Property(e => e.TotalAmount).HasColumnType("decimal(18,4)");
            b.Property(e => e.DueAmount).HasColumnType("decimal(18,4)");
        });

        builder.Entity<PaymentTransactionCode>(b =>
        {
            b.ToTable(
                ClientPortalConsts.DbTablePrefix + "PaymentTransactionCodes",
                ClientPortalConsts.DbSchema
            );
            b.ConfigureByConvention();
        });

        builder.Entity<CreditCardSetup>(b =>
        {
            b.ToTable(
                ClientPortalConsts.DbTablePrefix + "CreditCardSetups",
                ClientPortalConsts.DbSchema
            );
            b.ConfigureByConvention();
            b.HasIndex(e => e.StoreId);
        });

        builder.Entity<WireServiceAllocationSetting>(b =>
        {
            b.ToTable(
                ClientPortalConsts.DbTablePrefix + "WireServiceAllocationSettings",
                ClientPortalConsts.DbSchema
            );
            b.ConfigureByConvention();

            b.Property(e => e.IncomingDeliveryCharge).HasColumnType("decimal(18,4)");
            b.Property(e => e.WireInCommission).HasColumnType("decimal(18,4)");
            b.Property(e => e.WireOutCommission).HasColumnType("decimal(18,4)");
            b.Property(e => e.ClearingFees).HasColumnType("decimal(18,4)");
            b.Property(e => e.ExchangeRate).HasColumnType("decimal(18,4)");
            b.HasIndex(e => e.StoreId);
        });

        builder.Entity<PaymentMaster>(c =>
        {
            c.ToTable(
                ClientPortalConsts.DbTablePrefix + $"{nameof(PaymentMaster)}s",
                ClientPortalConsts.DbSchema
            );
            c.ConfigureByConvention();
            c.Property(x => x.TotalPaidAmount).HasColumnType("decimal(18,4)");
            c.Property(x => x.LeftAmount).HasColumnType("decimal(18,4)");
            c.Property(x => x.Note).HasMaxLength(500);
            c.Property(x => x.CheckNo).HasMaxLength(20).IsRequired(false);
        });

        builder.Entity<PaymentDetail>(c =>
        {
            c.ToTable(
                ClientPortalConsts.DbTablePrefix + $"{nameof(PaymentDetail)}s",
                ClientPortalConsts.DbSchema
            );
            c.ConfigureByConvention();
            c.Property(x => x.Amount).HasColumnType("decimal(18,4)");
            c.HasOne<PaymentMaster>()
                .WithMany()
                .HasForeignKey(x => x.PaymentMasterId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<WireServiceSetup>(b =>
        {
            b.ToTable(
                ClientPortalConsts.DbTablePrefix + "WireServiceSetups",
                ClientPortalConsts.DbSchema
            );
            b.ConfigureByConvention();
            b.HasIndex(e => e.StoreId);
        });

        builder.Entity<BatchDetail>(b =>
        {
            b.ToTable(
                ClientPortalConsts.DbTablePrefix + "BatchDetails",
                ClientPortalConsts.DbSchema
            );
            b.ConfigureByConvention();

            b.Property(e => e.BatchTotalAmount).HasColumnType("decimal(18,4)");
            b.Property(e => e.FulfilledAmount).HasColumnType("decimal(18,4)");
            b.Property(e => e.DueAmount).HasColumnType("decimal(18,4)");
            b.HasIndex(x => x.BatchNo).IsUnique();
        });

        builder.Entity<BatchAccount>(b =>
        {
            b.ToTable(
                ClientPortalConsts.DbTablePrefix + "BatchAccounts",
                ClientPortalConsts.DbSchema
            );
            b.ConfigureByConvention();

            b.Property(x => x.PaymentAmount).HasColumnType("decimal(18,4)");
            b.Property(x => x.TotalAppliedAmount).HasColumnType("decimal(18,4)");
            b.Property(x => x.LeftOverAmount).HasColumnType("decimal(18,4)");

            b.HasOne<BatchDetail>()
                .WithMany(x => x.BatchAccounts)
                .HasForeignKey(x => x.BatchDetailId);

            b.HasIndex(x => x.CustomerNo);
        });

        builder.Entity<BatchInvoice>(b =>
        {
            b.ToTable(
                ClientPortalConsts.DbTablePrefix + "BatchInvoices",
                ClientPortalConsts.DbSchema
            );
            b.ConfigureByConvention();

            b.Property(x => x.TotalAmount).HasColumnType("decimal(18,4)");
            b.Property(x => x.AppliedAmount).HasColumnType("decimal(18,4)");

            b.HasOne<BatchAccount>()
                .WithMany(x => x.BatchInvoices)
                .HasForeignKey(x => x.BatchAccountId);
        });

        builder.Entity<MiscOrder>(b =>
        {
            b.ToTable(
                ClientPortalConsts.DbTablePrefix + $"{nameof(MiscOrder)}s",
                ClientPortalConsts.DbSchema
            );
            b.ConfigureByConvention();
            b.HasOne<Store>()
                .WithMany()
                .HasForeignKey(e => e.StoreId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.NoAction);
            b.Property(e => e.Amount).HasColumnType("decimal(18,4)");
        });

        builder.Entity<ShopDeliveryDetail>(b =>
        {
            b.ToTable(
                ClientPortalConsts.DbTablePrefix + "ShopDeliveryDetails",
                ClientPortalConsts.DbSchema
            );
            b.ConfigureByConvention();
            b.HasOne<Shop>()
                .WithMany(x => x.ShopDeliveryDetails)
                .HasForeignKey(x => x.ShopId)
                .OnDelete(DeleteBehavior.Cascade);

            b.HasIndex(x => x.ShopId);
        });

        builder.Entity<ShopProduct>(b =>
        {
            b.ToTable(
                ClientPortalConsts.DbTablePrefix + "ShopProducts",
                ClientPortalConsts.DbSchema
            );
            b.ConfigureByConvention();
            b.HasOne<Shop>()
                .WithMany(x => x.ShopProducts)
                .HasForeignKey(x => x.ShopId)
                .OnDelete(DeleteBehavior.Cascade);

            b.HasIndex(x => x.ShopId);
            b.HasIndex(x => x.ProductId);
            b.Property(x => x.ProductMinPrice).HasColumnType("decimal(18,4)");
        });

        builder.Entity<WireServiceSender>(b =>
        {
            b.ToTable(
                ClientPortalConsts.DbTablePrefix + "WireServiceSenders",
                ClientPortalConsts.DbSchema
            );
            b.ConfigureByConvention();
        });

        builder.Entity<Trip>(b =>
        {
            b.ToTable(ClientPortalConsts.DbTablePrefix + "Trips", ClientPortalConsts.DbSchema);
            b.ConfigureByConvention();
            b.HasIndex(e => e.CustomTripId);
        });

        builder.Entity<TripSubOrderMap>(b =>
        {
            b.ToTable(
                ClientPortalConsts.DbTablePrefix + "TripSubOrderMaps",
                ClientPortalConsts.DbSchema
            );
            b.ConfigureByConvention();
            b.HasIndex(e => e.SubOrderId);
        });

        builder.Entity<DriverStatusTracker>(b =>
        {
            b.ToTable(
                ClientPortalConsts.DbTablePrefix + "DriverStatusTrackers",
                ClientPortalConsts.DbSchema
            );
            b.ConfigureByConvention();
            b.HasIndex(e => e.DriverId);
        });

        builder.Entity<TomTomApiKeySettings>(b =>
        {
            b.ToTable(
                ClientPortalConsts.DbTablePrefix + "TomTomApiKeySettings",
                ClientPortalConsts.DbSchema
            );
            b.ConfigureByConvention();
        });

        builder.Entity<DeliverySlotSubOrderMap>(b =>
        {
            b.ToTable(
                ClientPortalConsts.DbTablePrefix + "DeliverySlotSubOrderMaps",
                ClientPortalConsts.DbSchema
            );
            b.ConfigureByConvention();
            b.HasIndex(e => e.SubOrderId);
        });

        builder.Entity<Trip>(b =>
        {
            b.ToTable(ClientPortalConsts.DbTablePrefix + "Trips", ClientPortalConsts.DbSchema);
            b.ConfigureByConvention();
            b.HasIndex(e => e.CustomTripId);
        });

        builder.Entity<TripSubOrderMap>(b =>
        {
            b.ToTable(
                ClientPortalConsts.DbTablePrefix + "TripSubOrderMaps",
                ClientPortalConsts.DbSchema
            );
            b.ConfigureByConvention();
            b.HasIndex(e => e.SubOrderId);
        });

        builder.Entity<WireServiceOrderAdditionalData>(b =>
        {
            b.ToTable(
                ClientPortalConsts.DbTablePrefix + "WireServiceOrderAdditionalData",
                ClientPortalConsts.DbSchema
            );
            b.ConfigureByConvention();
            b.HasOne(w => w.ReceiverShop)
                .WithMany()
                .HasForeignKey(w => w.ReceiverShopId)
                .IsRequired(false);
        });

        builder.Entity<WireServiceMessage>(b =>
        {
            b.ToTable(
                ClientPortalConsts.DbTablePrefix + "WireServiceMessages",
                ClientPortalConsts.DbSchema
            );
            b.ConfigureByConvention();

            b.Property(e => e.ShopCodes)
                .HasConversion(
                    e => JsonSerializer.Serialize(e, (JsonSerializerOptions?)null),
                    e =>
                        JsonSerializer.Deserialize<List<string>>(e, (JsonSerializerOptions?)null)
                        ?? new List<string>()
                )
                .Metadata.SetValueComparer(
                    new ValueComparer<List<string>>(
                        (c1, c2) => c1!.SequenceEqual(c2!),
                        c => c.Aggregate(0, (a, v) => HashCode.Combine(c, v.GetHashCode())),
                        c => c.ToList()
                    )
                );

            b.Property(e => e.MinAmount).HasColumnType("decimal(18,4)");
            b.Property(e => e.MaxAmount).HasColumnType("decimal(18,4)");
        });

        builder.Entity<ProductStoreMap>(b =>
        {
            b.ToTable(
                ClientPortalConsts.DbTablePrefix + "ProductStoreMaps",
                ClientPortalConsts.DbSchema
            );
            b.ConfigureByConvention();
            b.HasOne<Product>().WithMany().HasForeignKey(e => e.ProductId);
            b.HasOne<Store>().WithMany().HasForeignKey(e => e.StoreId);
        });

        builder.Entity<Printer>(b =>
        {
            b.ToTable(ClientPortalConsts.DbTablePrefix + "Printers", ClientPortalConsts.DbSchema);
            b.ConfigureByConvention();

            b.Ignore(e => e.Capabilities);
            b.Property(e => e.CapabilitiesJson)
                .HasColumnName("Capabilities")
                .HasColumnType("nvarchar(max)");

            b.HasOne(p => p.Computer).WithMany(c => c.Printers).HasForeignKey(p => p.ComputerId);
        });

        builder.Entity<Computer>(b =>
        {
            b.ToTable(ClientPortalConsts.DbTablePrefix + "Computers", ClientPortalConsts.DbSchema);
            b.ConfigureByConvention();
        });

        builder.Entity<PrinterSetup>(b =>
        {
            b.ToTable(
                ClientPortalConsts.DbTablePrefix + "PrinterSetups",
                ClientPortalConsts.DbSchema
            );
            b.ConfigureByConvention();
        });

        builder.Entity<UnapprovedCreditCardOrder>(b =>
        {
            b.ToTable(
                ClientPortalConsts.DbTablePrefix + "UnapprovedCreditCardOrders",
                ClientPortalConsts.DbSchema
            );
            b.ConfigureByConvention();
        });

        builder.Entity<Message>(b =>
        {
            b.ToTable(ClientPortalConsts.DbTablePrefix + "Messages", ClientPortalConsts.DbSchema);
            b.ConfigureByConvention();

            b.HasOne(e => e.Store)
                .WithMany()
                .HasForeignKey(e => e.StoreId)
                .OnDelete(DeleteBehavior.Restrict);

            b.HasOne(e => e.SendingUser)
                .WithMany()
                .HasForeignKey(e => e.SendingUserId)
                .OnDelete(DeleteBehavior.Restrict);

            b.HasMany(e => e.MessageDeliveries)
                .WithOne(d => d.Message)
                .HasForeignKey(e => e.MessageId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<MessageDelivery>(b =>
        {
            b.ToTable(
                ClientPortalConsts.DbTablePrefix + "MessageDeliveries",
                ClientPortalConsts.DbSchema
            );
            b.ConfigureByConvention();

            b.HasOne(e => e.Shop)
                .WithMany()
                .HasForeignKey(e => e.ShopId)
                .OnDelete(DeleteBehavior.Restrict);

            b.HasIndex(e => new { e.MessageId, e.ShopId }).IsUnique();
        });

        builder.Entity<CardDesignSetting>(b =>
        {
            b.ToTable(
                ClientPortalConsts.DbTablePrefix + "CardDesignSettings",
                ClientPortalConsts.DbSchema
            );
            b.ConfigureByConvention();
            b.HasIndex(e => e.StoreId);
        });
    }

    public override Task<int> SaveChangesAsync(
        bool acceptAllChangesOnSuccess,
        CancellationToken cancellationToken = default
    )
    {
        SetTenantId();
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        SetTenantId();
        return base.SaveChangesAsync(cancellationToken);
    }

    private void SetTenantId()
    {
        var entries = ChangeTracker
            .Entries<IMultiTenant>()
            .Where(entry => entry.State is EntityState.Added);

        foreach (var entry in entries)
        {
            if (
                entry.Entity is IMultiTenant entity
                && entry.Metadata.FindProperty("TenantId") != null
            )
            {
                entry.CurrentValues["TenantId"] = CurrentTenant.Id;
            }
        }
    }
}
