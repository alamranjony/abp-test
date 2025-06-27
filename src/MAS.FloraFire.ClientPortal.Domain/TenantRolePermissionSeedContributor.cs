using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Permissions;
using MAS.FloraFire.ClientPortal.Roles;
using Microsoft.AspNetCore.Identity;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Guids;
using Volo.Abp.Identity;
using Volo.Abp.MultiTenancy;
using Volo.Abp.PermissionManagement;

namespace MAS.FloraFire.ClientPortal;

public class TenantRolePermissionSeedContributor : IDataSeedContributor, ITransientDependency
{
    private readonly IIdentityRoleRepository _roleRepository;
    private readonly IGuidGenerator _guidGenerator;
    private readonly ICurrentTenant _currentTenant;
    protected readonly ILookupNormalizer _lookupNormalizer;
    protected readonly IPermissionDefinitionManager _permissionDefinitionManager;
    protected readonly IPermissionDataSeeder _permissionDataSeeder;
    protected readonly IdentityRoleManager _roleManager;

    public TenantRolePermissionSeedContributor(
        IIdentityRoleRepository roleRepository,
        IGuidGenerator guidGenerator,
        ICurrentTenant currentTenant,
        ILookupNormalizer lookupNormalizer,
        IPermissionDefinitionManager permissionDefinitionManager,
        IPermissionDataSeeder permissionDataSeeder,
        IdentityRoleManager roleManager
    )
    {
        _roleRepository = roleRepository;
        _guidGenerator = guidGenerator;
        _currentTenant = currentTenant;
        _lookupNormalizer = lookupNormalizer;
        _permissionDefinitionManager = permissionDefinitionManager;
        _permissionDataSeeder = permissionDataSeeder;
        _roleManager = roleManager;
    }

    public async Task SeedAsync(DataSeedContext context)
    {
        var tenantId = context.TenantId;
        using (_currentTenant.Change(tenantId))
        {
            Dictionary<string, string[]> rolePermissionMaps =
                new()
                {
                    {
                        ClientPortalRoles.Manager,
                        new[]
                        {
                            ClientPortalPermissions.Orders.Default,
                            ClientPortalPermissions.Orders.CreateAndEdit,
                            ClientPortalPermissions.Orders.OrderDetails,
                            ClientPortalPermissions.Orders.CancelOrder,
                            ClientPortalPermissions.Orders.HoldOrder,
                            ClientPortalPermissions.Orders.RejectOrder,
                            ClientPortalPermissions.Orders.ConfirmDelivery,
                            ClientPortalPermissions.Orders.CheckGiftCardBalance,
                            ClientPortalPermissions.Orders.ViewNotepad,
                            ClientPortalPermissions.Orders.CreateReplacementOrder,
                            ClientPortalPermissions.Orders.CreateRedeliveryOrder,
                            ClientPortalPermissions.Orders.CreditOrder,
                            ClientPortalPermissions.Orders.CompleteUnPaidOrder,
                            ClientPortalPermissions.Orders.CompleteWillCallOrder,
                            ClientPortalPermissions.Orders.PrintOrderAndCards,
                            ClientPortalPermissions.Orders.OpeningBalance,
                            ClientPortalPermissions.Orders.WillCallQueue,
                            ClientPortalPermissions.Orders.MiscOrder,
                            ClientPortalPermissions.Orders.LockedOrder,
                            ClientPortalPermissions.Customers.Default,
                            ClientPortalPermissions.Customers.View,
                            ClientPortalPermissions.Customers.CreateAndEdit,
                            ClientPortalPermissions.Customers.Delete,
                            ClientPortalPermissions.Customers.Export,
                            ClientPortalPermissions.Customers.Import,
                            ClientPortalPermissions.Customers.OrderHistory,
                            ClientPortalPermissions.Customers.BalanceDetails,
                            ClientPortalPermissions.Customers.CustomerComments,
                            ClientPortalPermissions.Products.Default,
                            ClientPortalPermissions.Products.CreateAndEdit,
                            ClientPortalPermissions.Products.Delete,
                            ClientPortalPermissions.Products.Export,
                            ClientPortalPermissions.Products.Import,
                            ClientPortalPermissions.Reports.Default,
                            ClientPortalPermissions.Reports.OrderRequirementsListReport,
                            ClientPortalPermissions.Reports.HotListReport,
                            ClientPortalPermissions.Reports.SequenceLogReport,
                            ClientPortalPermissions.Reports.ProductSalesAnalysisReport,
                            ClientPortalPermissions.Reports.CancellationCreditAndReplacementsReport,
                            ClientPortalPermissions.Reports.EmployeeProductivityReport,
                            ClientPortalPermissions.Reports.OrderMasterListReport,
                            ClientPortalPermissions.Reports.TimeClockReportingAndSummaryReport,
                            ClientPortalPermissions.Reports.OrderControlDataSortReport,
                            ClientPortalPermissions.Discounts.Default,
                            ClientPortalPermissions.Discounts.CreateAndEdit,
                            ClientPortalPermissions.Discounts.Delete,
                            ClientPortalPermissions.Discounts.Export,
                            ClientPortalPermissions.GiftCards.Default,
                            ClientPortalPermissions.GiftCards.CreateAndEdit,
                            ClientPortalPermissions.GiftCards.Delete,
                            ClientPortalPermissions.GiftCards.Export,
                            ClientPortalPermissions.Employees.Default,
                            ClientPortalPermissions.Employees.CreateAndEdit,
                            ClientPortalPermissions.Employees.Delete,
                            ClientPortalPermissions.Employees.Export,
                            ClientPortalPermissions.CheckoutBox.Default,
                            ClientPortalPermissions.CheckoutBox.Edit,
                            ClientPortalPermissions.CheckoutBox.Delete,
                            ClientPortalPermissions.CheckoutBox.Export,
                            ClientPortalPermissions.CheckoutBox.Print,
                            ClientPortalPermissions.CheckoutBox.Release,
                            ClientPortalPermissions.CheckoutBox.SendOrder,
                            ClientPortalPermissions.Settings.Default,
                            ClientPortalPermissions.Payrolls.Default,
                            ClientPortalPermissions.Payrolls.ClockOthersInOut,
                            ClientPortalPermissions.Payrolls.TimeCardSelfReport,
                            ClientPortalPermissions.Payrolls.TimeCardSelfReportEdit,
                            ClientPortalPermissions.Payrolls.TimeCardOtherReport,
                            ClientPortalPermissions.Payrolls.TimeCardOtherReportEdit,
                            ClientPortalPermissions.Payrolls.ClosePayPeriod,
                            ClientPortalPermissions.Payrolls.Export,
                            ClientPortalPermissions.Payrolls.Import,
                            ClientPortalPermissions.Vehicles.Default,
                            ClientPortalPermissions.Vehicles.CreateAndEdit,
                            ClientPortalPermissions.Vehicles.Delete,
                            ClientPortalPermissions.Vehicles.Export,
                            ClientPortalPermissions.MessageShortcuts.Default,
                            ClientPortalPermissions.MessageShortcuts.CreateAndEdit,
                            ClientPortalPermissions.MessageShortcuts.Delete,
                            ClientPortalPermissions.MessageShortcuts.Export,
                            ClientPortalPermissions.Logs.Default,
                            ClientPortalPermissions.Logs.View,
                            ClientPortalPermissions.WireServiceShops.Default,
                            ClientPortalPermissions.WireServiceShops.CreateAndEdit,
                            ClientPortalPermissions.WireServiceShops.Delete,
                            ClientPortalPermissions.ShippingServices.Default,
                            ClientPortalPermissions.StoreSpecificSettings.Default,
                            ClientPortalPermissions.WireServiceMessage.Default,
                            ClientPortalPermissions.WireServiceMessage.CreateAndEdit,
                            ClientPortalPermissions.WireServiceMessage.Delete,
                            ClientPortalPermissions.Deliveries.Default,
                            ClientPortalPermissions.DeliveryZones.Default,
                            ClientPortalPermissions.DeliveryZones.CreateAndEdit,
                            ClientPortalPermissions.DeliveryZones.Delete,
                            ClientPortalPermissions.DeliverySlots.Default,
                            ClientPortalPermissions.DeliveryModes.Default,
                            ClientPortalPermissions.DeliveryCodes.Default,
                            ClientPortalPermissions.DeliveryCodes.CreateAndEdit,
                            ClientPortalPermissions.DeliveryCodes.Delete,
                            ClientPortalPermissions.DeliveryChargeAdjustmentSettings.Default,
                            ClientPortalPermissions.DeliveryShortCodes.Default,
                            ClientPortalPermissions.DeliveryShortCodes.CreateAndEdit,
                            ClientPortalPermissions.DeliveryShortCodes.Delete,
                            ClientPortalPermissions.DeliveryShortCodes.Export,
                            ClientPortalPermissions.DeliveryShortCodes.Import,
                            ClientPortalPermissions.DeliveryManagement.Default,
                            ClientPortalPermissions.DeliveryControl.Default,
                            ClientPortalPermissions.DeliveryControl.Edit,
                            ClientPortalPermissions.DeliveryControl.BulkChangeOrders,
                            ClientPortalPermissions.DeliveryRoutes.Default,
                            ClientPortalPermissions.DeliveryRoutes.CreateAndEdit,
                            ClientPortalPermissions.DeliveryRoutes.Delete,
                            ClientPortalPermissions.DeliveryRoutes.OptimizeRoute,
                            ClientPortalPermissions.DriversActivity.Default,
                            ClientPortalPermissions.DriversActivity.CheckIn,
                            ClientPortalPermissions.DriversActivity.CheckOut,
                            ClientPortalPermissions.IdentityPermissions.Roles.Default,
                            ClientPortalPermissions.IdentityPermissions.Users.Default,
                            ClientPortalPermissions.IdentityPermissions.Users.Create,
                            ClientPortalPermissions.IdentityPermissions.Users.Update,
                            ClientPortalPermissions.IdentityPermissions.Users.Delete,
                            ClientPortalPermissions.Design.Default,
                            ClientPortalPermissions.Design.AssignOrder,
                            ClientPortalPermissions.Design.Print,
                            ClientPortalPermissions.Design.UpdateOrderDetails,
                            ClientPortalPermissions.CorporateSettings.Default,
                            ClientPortalPermissions.AccountSettings.Default,
                            ClientPortalPermissions.AccountReceivable.Default,
                            ClientPortalPermissions.PaymentsAndAdjustments.Default,
                            ClientPortalPermissions.BatchDetails.Default,
                            ClientPortalPermissions.BatchDetails.CreateAndEdit,
                            ClientPortalPermissions.BatchDetails.Delete,
                            ClientPortalPermissions.SinglePayment.Default,
                            ClientPortalPermissions.SinglePayment.CreateAndEdit,
                            ClientPortalPermissions.SinglePayment.Delete,
                            ClientPortalPermissions.TermsCode.Default,
                            ClientPortalPermissions.TermsCode.CreateAndEdit,
                            ClientPortalPermissions.TermsCode.Delete,
                            ClientPortalPermissions.InvoiceReports.Default,
                            ClientPortalPermissions.InvoiceReports.Print,
                            ClientPortalPermissions.InvoiceReports.Save,
                        }
                    },
                    {
                        ClientPortalRoles.Accounting,
                        new[]
                        {
                            ClientPortalPermissions.Orders.Default,
                            ClientPortalPermissions.Orders.CreateAndEdit,
                            ClientPortalPermissions.Orders.OrderDetails,
                            ClientPortalPermissions.Orders.CancelOrder,
                            ClientPortalPermissions.Orders.HoldOrder,
                            ClientPortalPermissions.Orders.ConfirmDelivery,
                            ClientPortalPermissions.Orders.CheckGiftCardBalance,
                            ClientPortalPermissions.Orders.ViewNotepad,
                            ClientPortalPermissions.Orders.CreateReplacementOrder,
                            ClientPortalPermissions.Orders.CreateRedeliveryOrder,
                            ClientPortalPermissions.Orders.CreditOrder,
                            ClientPortalPermissions.Orders.CompleteUnPaidOrder,
                            ClientPortalPermissions.Orders.CompleteWillCallOrder,
                            ClientPortalPermissions.Orders.PrintOrderAndCards,
                            ClientPortalPermissions.Orders.OpeningBalance,
                            ClientPortalPermissions.Orders.WillCallQueue,
                            ClientPortalPermissions.Customers.Default,
                            ClientPortalPermissions.Customers.View,
                            ClientPortalPermissions.Customers.CreateAndEdit,
                            ClientPortalPermissions.Customers.Delete,
                            ClientPortalPermissions.Customers.OrderHistory,
                            ClientPortalPermissions.Customers.BalanceDetails,
                            ClientPortalPermissions.Customers.CustomerComments,
                            ClientPortalPermissions.Reports.Default,
                            ClientPortalPermissions.Reports.SalesJournalReport,
                            ClientPortalPermissions.Reports.BusinessAnalysisReport,
                            ClientPortalPermissions.Reports.SalesComparisonByDateRangeReport,
                            ClientPortalPermissions.Reports.ProductSalesAnalysisReport,
                            ClientPortalPermissions.Reports.CancellationCreditAndReplacementsReport,
                            ClientPortalPermissions.Reports.EmployeeProductivityReport,
                            ClientPortalPermissions.Reports.OrderMasterListReport,
                            ClientPortalPermissions.Reports.TimeClockReportingAndSummaryReport,
                            ClientPortalPermissions.Reports.OrderControlDataSortReport,
                            ClientPortalPermissions.CheckoutBox.Default,
                            ClientPortalPermissions.CheckoutBox.Edit,
                            ClientPortalPermissions.CheckoutBox.Delete,
                            ClientPortalPermissions.CheckoutBox.Export,
                            ClientPortalPermissions.CheckoutBox.Print,
                            ClientPortalPermissions.CheckoutBox.Release,
                            ClientPortalPermissions.CheckoutBox.SendOrder,
                            ClientPortalPermissions.Payrolls.Default,
                            ClientPortalPermissions.Payrolls.TimeCardSelfReport,
                            ClientPortalPermissions.Payrolls.Export,
                            ClientPortalPermissions.Payrolls.Import,
                            ClientPortalPermissions.Logs.Default,
                            ClientPortalPermissions.DeliveryManagement.Default,
                            ClientPortalPermissions.DeliveryRoutes.Default,
                            ClientPortalPermissions.DeliveryRoutes.CreateAndEdit,
                            ClientPortalPermissions.DeliveryRoutes.Delete,
                            ClientPortalPermissions.IdentityPermissions.Roles.Default,
                            ClientPortalPermissions.IdentityPermissions.Users.Default,
                            ClientPortalPermissions.Settings.Default,
                            ClientPortalPermissions.AccountReceivable.Default,
                            ClientPortalPermissions.PaymentsAndAdjustments.Default,
                            ClientPortalPermissions.BatchDetails.Default,
                            ClientPortalPermissions.BatchDetails.CreateAndEdit,
                            ClientPortalPermissions.BatchDetails.Delete,
                            ClientPortalPermissions.SinglePayment.Default,
                            ClientPortalPermissions.SinglePayment.CreateAndEdit,
                            ClientPortalPermissions.SinglePayment.Delete,
                            ClientPortalPermissions.TermsCode.Default,
                            ClientPortalPermissions.TermsCode.CreateAndEdit,
                            ClientPortalPermissions.TermsCode.Delete,
                            ClientPortalPermissions.InvoiceReports.Default,
                            ClientPortalPermissions.InvoiceReports.Print,
                            ClientPortalPermissions.InvoiceReports.Save,
                        }
                    },
                    {
                        ClientPortalRoles.Delivery,
                        new[]
                        {
                            ClientPortalPermissions.Orders.Default,
                            ClientPortalPermissions.Orders.CreateAndEdit,
                            ClientPortalPermissions.Orders.OrderDetails,
                            ClientPortalPermissions.Orders.HoldOrder,
                            ClientPortalPermissions.Orders.ConfirmDelivery,
                            ClientPortalPermissions.Orders.CheckGiftCardBalance,
                            ClientPortalPermissions.Orders.ViewNotepad,
                            ClientPortalPermissions.Orders.CreateReplacementOrder,
                            ClientPortalPermissions.Orders.CreateRedeliveryOrder,
                            ClientPortalPermissions.Orders.CompleteUnPaidOrder,
                            ClientPortalPermissions.Orders.CompleteWillCallOrder,
                            ClientPortalPermissions.Orders.PrintOrderAndCards,
                            ClientPortalPermissions.Reports.Default,
                            ClientPortalPermissions.Reports.HotListReport,
                            ClientPortalPermissions.Payrolls.Default,
                            ClientPortalPermissions.Payrolls.TimeCardSelfReport,
                            ClientPortalPermissions.Logs.Default,
                            ClientPortalPermissions.DeliveryManagement.Default,
                            ClientPortalPermissions.DeliveryControl.Default,
                            ClientPortalPermissions.DeliveryRoutes.Default,
                            ClientPortalPermissions.DeliveryRoutes.CreateAndEdit,
                            ClientPortalPermissions.DeliveryRoutes.Delete,
                            ClientPortalPermissions.DeliveryRoutes.OptimizeRoute,
                            ClientPortalPermissions.DriversActivity.Default,
                            ClientPortalPermissions.DriversActivity.CheckIn,
                            ClientPortalPermissions.DriversActivity.CheckOut,
                            ClientPortalPermissions.IdentityPermissions.Roles.Default,
                            ClientPortalPermissions.IdentityPermissions.Users.Default,
                        }
                    },
                    {
                        ClientPortalRoles.Design,
                        new[]
                        {
                            ClientPortalPermissions.Orders.Default,
                            ClientPortalPermissions.Orders.CreateAndEdit,
                            ClientPortalPermissions.Orders.OrderDetails,
                            ClientPortalPermissions.Orders.HoldOrder,
                            ClientPortalPermissions.Orders.ConfirmDelivery,
                            ClientPortalPermissions.Orders.CheckGiftCardBalance,
                            ClientPortalPermissions.Orders.ViewNotepad,
                            ClientPortalPermissions.Orders.CreateReplacementOrder,
                            ClientPortalPermissions.Orders.CreateRedeliveryOrder,
                            ClientPortalPermissions.Orders.CompleteUnPaidOrder,
                            ClientPortalPermissions.Orders.CompleteWillCallOrder,
                            ClientPortalPermissions.Orders.PrintOrderAndCards,
                            ClientPortalPermissions.Orders.WillCallQueue,
                            ClientPortalPermissions.Reports.Default,
                            ClientPortalPermissions.Reports.HotListReport,
                            ClientPortalPermissions.Payrolls.Default,
                            ClientPortalPermissions.Payrolls.TimeCardSelfReport,
                            ClientPortalPermissions.Logs.Default,
                            ClientPortalPermissions.IdentityPermissions.Roles.Default,
                            ClientPortalPermissions.IdentityPermissions.Users.Default,
                            ClientPortalPermissions.Design.Default,
                            ClientPortalPermissions.Design.AssignOrder,
                            ClientPortalPermissions.Design.Print,
                            ClientPortalPermissions.Design.UpdateOrderDetails,
                        }
                    },
                    {
                        ClientPortalRoles.Sales,
                        new[]
                        {
                            ClientPortalPermissions.Orders.Default,
                            ClientPortalPermissions.Orders.CreateAndEdit,
                            ClientPortalPermissions.Orders.OrderDetails,
                            ClientPortalPermissions.Orders.HoldOrder,
                            ClientPortalPermissions.Orders.RejectOrder,
                            ClientPortalPermissions.Orders.ConfirmDelivery,
                            ClientPortalPermissions.Orders.CheckGiftCardBalance,
                            ClientPortalPermissions.Orders.ViewNotepad,
                            ClientPortalPermissions.Orders.CreateReplacementOrder,
                            ClientPortalPermissions.Orders.CreateRedeliveryOrder,
                            ClientPortalPermissions.Orders.CompleteUnPaidOrder,
                            ClientPortalPermissions.Orders.CompleteWillCallOrder,
                            ClientPortalPermissions.Orders.PrintOrderAndCards,
                            ClientPortalPermissions.Orders.OpeningBalance,
                            ClientPortalPermissions.Orders.WillCallQueue,
                            ClientPortalPermissions.Orders.MiscOrder,
                            ClientPortalPermissions.Customers.Default,
                            ClientPortalPermissions.Customers.View,
                            ClientPortalPermissions.Customers.OrderHistory,
                            ClientPortalPermissions.Customers.BalanceDetails,
                            ClientPortalPermissions.Customers.CustomerComments,
                            ClientPortalPermissions.Reports.Default,
                            ClientPortalPermissions.Reports.HotListReport,
                            ClientPortalPermissions.Reports.TimeClockReportingAndSummaryReport,
                            ClientPortalPermissions.Reports.OrderControlDataSortReport,
                            ClientPortalPermissions.GiftCards.Default,
                            ClientPortalPermissions.GiftCards.CreateAndEdit,
                            ClientPortalPermissions.GiftCards.Delete,
                            ClientPortalPermissions.CheckoutBox.Default,
                            ClientPortalPermissions.CheckoutBox.Edit,
                            ClientPortalPermissions.CheckoutBox.Delete,
                            ClientPortalPermissions.CheckoutBox.Export,
                            ClientPortalPermissions.CheckoutBox.Print,
                            ClientPortalPermissions.CheckoutBox.Release,
                            ClientPortalPermissions.CheckoutBox.SendOrder,
                            ClientPortalPermissions.Payrolls.Default,
                            ClientPortalPermissions.Payrolls.TimeCardSelfReport,
                            ClientPortalPermissions.Logs.Default,
                            ClientPortalPermissions.IdentityPermissions.Roles.Default,
                            ClientPortalPermissions.IdentityPermissions.Users.Default,
                            ClientPortalPermissions.Design.Default,
                            ClientPortalPermissions.Design.AssignOrder,
                            ClientPortalPermissions.Design.Print,
                            ClientPortalPermissions.InvoiceReports.Default,
                            ClientPortalPermissions.InvoiceReports.Print,
                            ClientPortalPermissions.InvoiceReports.Save,
                        }
                    },
                    {
                        ClientPortalRoles.Generic,
                        new[]
                        {
                            ClientPortalPermissions.IdentityPermissions.Roles.Default,
                            ClientPortalPermissions.IdentityPermissions.Users.Default,
                        }
                    },
                    {
                        ClientPortalRoles.Other,

                        [
                            ClientPortalPermissions.Reports.Default,
                            ClientPortalPermissions.Reports.HotListReport,
                            ClientPortalPermissions.Payrolls.Default,
                            ClientPortalPermissions.Payrolls.TimeCardSelfReport,
                            ClientPortalPermissions.Logs.Default,
                            ClientPortalPermissions.IdentityPermissions.Roles.Default,
                            ClientPortalPermissions.IdentityPermissions.Users.Default,
                        ]
                    },
                };

            await CreateRoleWithPermissionsAsync(rolePermissionMaps, tenantId);
        }
    }

    private async Task CreateRoleWithPermissionsAsync(
        Dictionary<string, string[]> rolePermissionMaps,
        Guid? tenantId
    )
    {
        foreach (var rolePermissionMap in rolePermissionMaps)
        {
            var roleName = rolePermissionMap.Key;
            var permissions = rolePermissionMap.Value;

            var role = await _roleRepository.FindByNormalizedNameAsync(
                _lookupNormalizer.NormalizeName(roleName)
            );
            if (role is null)
            {
                role = new IdentityRole(_guidGenerator.Create(), roleName) { IsPublic = true };

                (await _roleManager.CreateAsync(role)).CheckErrors();
            }

            if (permissions.Any())
            {
                await _permissionDataSeeder.SeedAsync(
                    RolePermissionValueProvider.ProviderName,
                    roleName,
                    permissions,
                    tenantId
                );
            }
        }
    }
}
