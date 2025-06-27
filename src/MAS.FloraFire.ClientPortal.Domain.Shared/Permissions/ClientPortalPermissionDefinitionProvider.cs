using MAS.FloraFire.ClientPortal.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Features;
using Volo.Abp.Localization;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.Permissions;

public class ClientPortalPermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var clientProtalGroup = context.AddGroup(
            ClientPortalPermissions.GroupName,
            L("Permission:ClientProtal")
        );

        clientProtalGroup.AddPermission(
            ClientPortalPermissions.Host,
            L("Permission:Host"),
            multiTenancySide: MultiTenancySides.Host
        );

        var customersPermission = clientProtalGroup.AddPermission(
            ClientPortalPermissions.Customers.Default,
            L("Permission:Customers")
        );

        customersPermission.AddChild(
            ClientPortalPermissions.Customers.CreateAndEdit,
            L("Permission:Customers.CreateAndEdit")
        );
        customersPermission.AddChild(
            ClientPortalPermissions.Customers.Delete,
            L("Permission:Customers.Delete")
        );
        customersPermission.AddChild(
            ClientPortalPermissions.Customers.View,
            L("Permission:Customers.View")
        );
        customersPermission.AddChild(
            ClientPortalPermissions.Customers.Export,
            L("Permission:Customers.Export")
        );
        customersPermission.AddChild(
            ClientPortalPermissions.Customers.Import,
            L("Permission:Customers.Import")
        );
        customersPermission.AddChild(
            ClientPortalPermissions.Customers.OrderHistory,
            L("Permission:Customers.OrderHistory")
        );
        customersPermission.AddChild(
            ClientPortalPermissions.Customers.BalanceDetails,
            L("Permission:Customers.BalanceDetails")
        );
        customersPermission.AddChild(
            ClientPortalPermissions.Customers.CustomerComments,
            L("Permission:Customers.CustomerComments")
        );

        var logsPermission = clientProtalGroup.AddPermission(
            ClientPortalPermissions.Logs.Default,
            L("Permission:Logs")
        );
        logsPermission.AddChild(ClientPortalPermissions.Logs.View, L("Permission:Logs.View"));

        var giftCardsPermission = clientProtalGroup.AddPermission(
            ClientPortalPermissions.GiftCards.Default,
            L("Permission:GiftCards")
        );

        giftCardsPermission.AddChild(
            ClientPortalPermissions.GiftCards.CreateAndEdit,
            L("Permission:GiftCards.CreateAndEdit")
        );
        giftCardsPermission.AddChild(
            ClientPortalPermissions.GiftCards.Export,
            L("Permission:GiftCards.Export")
        );
        giftCardsPermission.AddChild(
            ClientPortalPermissions.GiftCards.Delete,
            L("Permission:GiftCards.Delete")
        );

        var productPermission = clientProtalGroup.AddPermission(
            ClientPortalPermissions.Products.Default,
            L("Permission:Products")
        );

        productPermission.AddChild(
            ClientPortalPermissions.Products.CreateAndEdit,
            L("Permission:Products.CreateAndEdit")
        );
        productPermission.AddChild(
            ClientPortalPermissions.Products.Delete,
            L("Permission:Products.Delete")
        );
        productPermission.AddChild(
            ClientPortalPermissions.Products.Export,
            L("Permission:Products.Export")
        );
        productPermission.AddChild(
            ClientPortalPermissions.Products.Import,
            L("Permission:Products.Import")
        );

        var employeesPermission = clientProtalGroup.AddPermission(
            ClientPortalPermissions.Employees.Default,
            L("Permission:Employees")
        );

        employeesPermission.AddChild(
            ClientPortalPermissions.Employees.CreateAndEdit,
            L("Permission:Employees.CreateAndEdit")
        );
        employeesPermission.AddChild(
            ClientPortalPermissions.Employees.Export,
            L("Permission:Employees.Export")
        );
        employeesPermission.AddChild(
            ClientPortalPermissions.Employees.Delete,
            L("Permission:Employees.Delete")
        );

        var settingsPermission = clientProtalGroup.AddPermission(
            ClientPortalPermissions.Settings.Default,
            L("Permission:Settings")
        );
        var paymentTransactionCodePermissions = settingsPermission.AddChild(
            ClientPortalPermissions.PaymentTransactionCodes.Default,
            L("Permission:PaymentTransactionCodes")
        );
        paymentTransactionCodePermissions.AddChild(
            ClientPortalPermissions.PaymentTransactionCodes.CreateAndEdit,
            L("Permission:PaymentTransactionCodes.CreateAndEdit")
        );
        paymentTransactionCodePermissions.AddChild(
            ClientPortalPermissions.PaymentTransactionCodes.Delete,
            L("Permission:PaymentTransactionCodes.Delete")
        );
        var valuePermission = settingsPermission.AddChild(
            ClientPortalPermissions.Values.Default,
            L("Permission:Values")
        );
        var corporateSettingsPermission = settingsPermission.AddChild(
            ClientPortalPermissions.CorporateSettings.Default,
            L("Permission:CorporateSettings")
        );
        var accountSettingsPermission = settingsPermission.AddChild(
            ClientPortalPermissions.AccountSettings.Default,
            L("Permission:AccountSettings")
        );
        var storesPermission = settingsPermission.AddChild(
            ClientPortalPermissions.Stores.Default,
            L("Permission:Stores")
        );
        var employeeSettingPermission = settingsPermission.AddChild(
            ClientPortalPermissions.EmployeeSettings.Default,
            L("Permission:EmployeeSettings")
        );
        var deliveriesPermission = settingsPermission.AddChild(
            ClientPortalPermissions.Deliveries.Default,
            L("Permission:Deliveries")
        );
        var deliveryZonesPermission = deliveriesPermission.AddChild(
            ClientPortalPermissions.DeliveryZones.Default,
            L("Permission:DeliveryZones")
        );
        deliveryZonesPermission.AddChild(
            ClientPortalPermissions.DeliveryZones.CreateAndEdit,
            L("Permission:DeliveryZones.CreateAndEdit")
        );
        deliveryZonesPermission.AddChild(
            ClientPortalPermissions.DeliveryZones.Delete,
            L("Permission:DeliveryZones.Delete")
        );
        var deliveryModesPermission = deliveriesPermission.AddChild(
            ClientPortalPermissions.DeliveryModes.Default,
            L("Permission:DeliveryModes")
        );
        var deliveryModeDateMapPermission = deliveriesPermission.AddChild(
            ClientPortalPermissions.DeliveryModeDateMap.Default,
            L("Permission:DeliveryModeDateMap")
        );
        deliveryModeDateMapPermission.AddChild(
            ClientPortalPermissions.DeliveryModeDateMap.Edit,
            L("Permission:DeliveryModeDateMap.Edit")
        );
        var deliverySlotsPermission = deliveriesPermission.AddChild(
            ClientPortalPermissions.DeliverySlots.Default,
            L("Permission:DeliverySlots")
        );

        var deliveryCodePermission = deliveriesPermission.AddChild(
            ClientPortalPermissions.DeliveryCodes.Default,
            L("Permission:DeliveryCodes")
        );
        deliveryCodePermission.AddChild(
            ClientPortalPermissions.DeliveryCodes.CreateAndEdit,
            L("Permission:DeliveryCodes.CreateAndEdit")
        );
        deliveryCodePermission.AddChild(
            ClientPortalPermissions.DeliveryCodes.Delete,
            L("Permission:DeliveryCodes.Delete")
        );
        var shippingServicesPermission = deliveriesPermission.AddChild(
            ClientPortalPermissions.ShippingServices.Default,
            L("Permission:ShippingServices")
        );
        var deliveryChargeAdjustmentSettingsPermission = deliveriesPermission.AddChild(
            ClientPortalPermissions.DeliveryChargeAdjustmentSettings.Default,
            L("Permission:DeliveryChargeAdjustmentSettings")
        );
        var deliveryShortCodePermission = deliveriesPermission.AddChild(
            ClientPortalPermissions.DeliveryShortCodes.Default,
            L("Permission:DeliveryShortCodes")
        );
        deliveryShortCodePermission.AddChild(
            ClientPortalPermissions.DeliveryShortCodes.CreateAndEdit,
            L("Permission:DeliveryShortCodes.CreateAndEdit")
        );
        deliveryShortCodePermission.AddChild(
            ClientPortalPermissions.DeliveryShortCodes.Delete,
            L("Permission:DeliveryShortCodes.Delete")
        );
        deliveryShortCodePermission.AddChild(
            ClientPortalPermissions.DeliveryShortCodes.Export,
            L("Permission:DeliveryShortCodes.Export")
        );
        deliveryShortCodePermission.AddChild(
            ClientPortalPermissions.DeliveryShortCodes.Import,
            L("Permission:DeliveryShortCodes.Import")
        );
        var deliveryMapOptionsSettingsPermission = deliveriesPermission.AddChild(
            ClientPortalPermissions.DeliveryMapOptionsSettings.Default,
            L("Permission:DeliveryMapOptionsSettings")
        );
        var vehiclesPermission = settingsPermission.AddChild(
            ClientPortalPermissions.Vehicles.Default,
            L("Permission:Vehicles")
        );

        vehiclesPermission.AddChild(
            ClientPortalPermissions.Vehicles.CreateAndEdit,
            L("Permission:Vehicles.CreateAndEdit")
        );
        vehiclesPermission.AddChild(
            ClientPortalPermissions.Vehicles.Delete,
            L("Permission:Vehicles.Delete")
        );
        vehiclesPermission.AddChild(
            ClientPortalPermissions.Vehicles.Export,
            L("Permission:Vehicles.Export")
        );
        var messageShortcutPermission = settingsPermission.AddChild(
            ClientPortalPermissions.MessageShortcuts.Default,
            L("Permission:MessageShortcuts")
        );
        messageShortcutPermission.AddChild(
            ClientPortalPermissions.MessageShortcuts.CreateAndEdit,
            L("Permission:MessageShortcuts.CreateAndEdit")
        );
        messageShortcutPermission.AddChild(
            ClientPortalPermissions.MessageShortcuts.Delete,
            L("Permission:MessageShortcuts.Delete")
        );
        messageShortcutPermission.AddChild(
            ClientPortalPermissions.MessageShortcuts.Export,
            L("Permission:MessageShortcuts.Export")
        );
        var creditCardSettingsPermission = settingsPermission.AddChild(
            ClientPortalPermissions.CreditCardSettings.Default,
            L("Permission:CreditCardSettings")
        );
        var commissionPermission = settingsPermission.AddChild(
            ClientPortalPermissions.Commissions.Default,
            L("Permission:Commissions")
        );
        commissionPermission.AddChild(
            ClientPortalPermissions.Commissions.Edit,
            L("Permission:Commissions.Edit")
        );
        var shopsPermission = settingsPermission.AddChild(
            ClientPortalPermissions.Shops.Default,
            L("Permission:Shops")
        );
        shopsPermission.AddChild(
            ClientPortalPermissions.Shops.CreateAndEdit,
            L("Permission:Shops.CreateAndEdit")
        );
        shopsPermission.AddChild(
            ClientPortalPermissions.Shops.Delete,
            L("Permission:Shops.Delete")
        );
        var messagesPermission = settingsPermission.AddChild(
            ClientPortalPermissions.Messages.Default,
            L("Permission:Messages")
        );
        var twilioSmsSettingsPermission = messagesPermission.AddChild(
            ClientPortalPermissions.TwilioSmsSettings.Default,
            L("Permission:TwilioSmsSettings")
        );
        twilioSmsSettingsPermission.AddChild(
            ClientPortalPermissions.TwilioSmsSettings.Update,
            L("Permission:TwilioSmsSettings.Update")
        );
        var smsTemplatePermission = messagesPermission.AddChild(
            ClientPortalPermissions.SmsTemplates.Default,
            L("Permission:SmsTemplates")
        );
        smsTemplatePermission.AddChild(
            ClientPortalPermissions.SmsTemplates.CreateAndEdit,
            L("Permission:SmsTemplate.CreateAndEdit")
        );
        smsTemplatePermission.AddChild(
            ClientPortalPermissions.SmsTemplates.Delete,
            L("Permission:SmsTemplate.Delete")
        );
        var twilioSmsHistoriesPermission = messagesPermission.AddChild(
            ClientPortalPermissions.SmsHistories.Default,
            L("Permission:TwilioSmsHistories")
        );
        var emailPermission = settingsPermission.AddChild(
            ClientPortalPermissions.Email.Default,
            L("Permission:Email")
        );
        var tenantEmailSettingsPermission = emailPermission.AddChild(
            ClientPortalPermissions.TenantEmailSettings.Default,
            L("Permission:TenantEmailSettings")
        );

        tenantEmailSettingsPermission.AddChild(
            ClientPortalPermissions.TenantEmailSettings.Edit,
            L("Permission:TenantEmailSettings.Edit")
        );
        var messageTemplatePermission = emailPermission.AddChild(
            ClientPortalPermissions.MessageTemplates.Default,
            L("Permission:MessageTemplates")
        );
        messageTemplatePermission.AddChild(
            ClientPortalPermissions.MessageTemplates.CreateAndEdit,
            L("Permission:MessageTemplates.CreateAndEdit")
        );
        messageTemplatePermission.AddChild(
            ClientPortalPermissions.MessageTemplates.Delete,
            L("Permission:MessageTemplates.Delete")
        );
        var queuedEmailsPermission = emailPermission.AddChild(
            ClientPortalPermissions.QueuedEmails.Default,
            L("Permission:QueuedEmails")
        );
        var schedulerSettingsPermission = settingsPermission.AddChild(
            ClientPortalPermissions.SchedulerSettings.Default,
            L("Permission:SchedulerSettings")
        );
        var wireShopsPermission = settingsPermission.AddChild(
            ClientPortalPermissions.WireServiceShops.Default,
            L("Permission:WireServiceShops")
        );
        wireShopsPermission.AddChild(
            ClientPortalPermissions.WireServiceShops.CreateAndEdit,
            L("Permission:WireServiceShops.CreateAndEdit")
        );
        wireShopsPermission.AddChild(
            ClientPortalPermissions.WireServiceShops.Delete,
            L("Permission:WireServiceShops.Delete")
        );
        var storeSpecificSettingsPermission = settingsPermission.AddChild(
            ClientPortalPermissions.StoreSpecificSettings.Default,
            L("Permission:StoreSpecificSettings")
        );
        var storeSpecifiCreditCardSetupPermission = storeSpecificSettingsPermission.AddChild(
            ClientPortalPermissions.StoreSpecificCreditCardSetups.Default,
            L("Permission:StoreSpecificCreditCardSetups")
        );
        var wireServiceSetup = storeSpecificSettingsPermission.AddChild(
            ClientPortalPermissions.WireServiceSetup.Default,
            L("Permission:WireServiceSetup")
        );
        var storeSpecifiwireServiceAllocationSettingPermission =
            storeSpecificSettingsPermission.AddChild(
                ClientPortalPermissions.StoreSpecificWireServiceAllocationSettings.Default,
                L("Permission:StoreSpecificWireServiceAllocationSettings")
            );
        var wireServiceMessagePermission = storeSpecificSettingsPermission.AddChild(
            ClientPortalPermissions.WireServiceMessage.Default,
            L("Permission:WireServiceMessage")
        );
        wireServiceMessagePermission.AddChild(
            ClientPortalPermissions.WireServiceMessage.CreateAndEdit,
            L("Permission:WireServiceMessage.CreateAndEdit")
        );
        wireServiceMessagePermission.AddChild(
            ClientPortalPermissions.WireServiceMessage.Delete,
            L("Permission:WireServiceMessage.Delete")
        );
        var printingPermission = storeSpecificSettingsPermission.AddChild(
            ClientPortalPermissions.Printing.Default,
            L("Permission:Printing")
        );
        printingPermission.AddChild(
            ClientPortalPermissions.Printing.CreateAccount,
            L("Permission:Printing:CreateAccount")
        );

        var payrollsPermission = clientProtalGroup.AddPermission(
            ClientPortalPermissions.Payrolls.Default,
            L("Permission:Payrolls")
        );
        payrollsPermission.AddChild(
            ClientPortalPermissions.Payrolls.ClockOthersInOut,
            L("Permission:Payrolls.ClockOthersInOut")
        );
        payrollsPermission.AddChild(
            ClientPortalPermissions.Payrolls.TimeCardSelfReport,
            L("Permission:Payrolls.TimeCardSelfReport")
        );
        payrollsPermission.AddChild(
            ClientPortalPermissions.Payrolls.TimeCardSelfReportEdit,
            L("Permission:Payrolls.TimeCardSelfReportEdit")
        );
        payrollsPermission.AddChild(
            ClientPortalPermissions.Payrolls.TimeCardOtherReport,
            L("Permission:Payrolls.TimeCardOtherReport")
        );
        payrollsPermission.AddChild(
            ClientPortalPermissions.Payrolls.TimeCardOtherReportEdit,
            L("Permission:Payrolls.TimeCardOtherReportEdit")
        );
        payrollsPermission.AddChild(
            ClientPortalPermissions.Payrolls.ClosePayPeriod,
            L("Permission:Payrolls.ClosePayPeriod")
        );
        payrollsPermission.AddChild(
            ClientPortalPermissions.Payrolls.Export,
            L("Permission:Payrolls.Export")
        );
        payrollsPermission.AddChild(
            ClientPortalPermissions.Payrolls.Import,
            L("Permission:Payrolls.Import")
        );

        var ecommercePermission = clientProtalGroup.AddPermission(
            ClientPortalPermissions.Ecommerce.Default,
            L("Permission:Ecommerce")
        );

        ecommercePermission.AddChild(
            ClientPortalPermissions.Ecommerce.Login,
            L("Permission:Ecommerce.Login")
        );

        var discountPermissions = clientProtalGroup.AddPermission(
            ClientPortalPermissions.Discounts.Default,
            L("Permission:Discounts")
        );
        discountPermissions.AddChild(
            ClientPortalPermissions.Discounts.CreateAndEdit,
            L("Permission:Discounts.CreateAndEdit")
        );
        discountPermissions.AddChild(
            ClientPortalPermissions.Discounts.Delete,
            L("Permission:Discounts.Delete")
        );
        discountPermissions.AddChild(
            ClientPortalPermissions.Discounts.Export,
            L("Permission:Discounts.Export")
        );

        var orderPermission = clientProtalGroup.AddPermission(
            ClientPortalPermissions.Orders.Default,
            L("Permission:Orders")
        );
        orderPermission.AddChild(
            ClientPortalPermissions.Orders.CreateAndEdit,
            L("Permission:Orders.CreateAndEdit")
        );
        orderPermission.AddChild(
            ClientPortalPermissions.Orders.OrderDetails,
            L("Permission:Orders.OrderDetails")
        );
        orderPermission.AddChild(
            ClientPortalPermissions.Orders.LockedOrder,
            L("Permission:Orders.LockedOrder")
        );
        orderPermission.AddChild(
            ClientPortalPermissions.Orders.CancelOrder,
            L("Permission:Orders.CancelOrder")
        );
        orderPermission.AddChild(
            ClientPortalPermissions.Orders.HoldOrder,
            L("Permission:Orders.HoldOrder")
        );
        orderPermission.AddChild(
            ClientPortalPermissions.Orders.RejectOrder,
            L("Permission:Orders.RejectOrder")
        );
        orderPermission.AddChild(
            ClientPortalPermissions.Orders.ConfirmDelivery,
            L("Permission:Orders.ConfirmDelivery")
        );
        orderPermission.AddChild(
            ClientPortalPermissions.Orders.CheckGiftCardBalance,
            L("Permission:Orders.CheckGiftCardBalance")
        );
        orderPermission.AddChild(
            ClientPortalPermissions.Orders.ViewNotepad,
            L("Permission:Orders.ViewNotepad")
        );
        orderPermission.AddChild(
            ClientPortalPermissions.Orders.CreateReplacementOrder,
            L("Permission:Orders.CreateReplacementOrder")
        );
        orderPermission.AddChild(
            ClientPortalPermissions.Orders.CreateRedeliveryOrder,
            L("Permission:Orders.CreateRedeliveryOrder")
        );
        orderPermission.AddChild(
            ClientPortalPermissions.Orders.CreditOrder,
            L("Permission:Orders.CreditOrder")
        );
        orderPermission.AddChild(
            ClientPortalPermissions.Orders.CompleteUnPaidOrder,
            L("Permission:Orders.CompleteUnPaidOrder")
        );
        orderPermission.AddChild(
            ClientPortalPermissions.Orders.CompleteWillCallOrder,
            L("Permission:Orders.CompleteWillCallOrder")
        );
        orderPermission.AddChild(
            ClientPortalPermissions.Orders.PrintOrderAndCards,
            L("Permission:Orders.PrintOrderAndCards")
        );
        orderPermission.AddChild(
            ClientPortalPermissions.Orders.OpeningBalance,
            L("Permission:Orders.OpeningBalance")
        );
        orderPermission.AddChild(
            ClientPortalPermissions.Orders.WillCallQueue,
            L("Permission:Orders.WillCallQueue")
        );
        orderPermission.AddChild(
            ClientPortalPermissions.Orders.MiscOrder,
            L("Permission:Orders.MiscOrder")
        );

        var reportPermissions = clientProtalGroup.AddPermission(
            ClientPortalPermissions.Reports.Default,
            L("Permission:Reports")
        );
        reportPermissions.AddChild(
            ClientPortalPermissions.Reports.SalesJournalReport,
            L("Permission:Reports.SalesJournalReport")
        );

        reportPermissions.AddChild(
            ClientPortalPermissions.Reports.BusinessAnalysisReport,
            L("Permission:Reports.BusinessAnalysisReport")
        );

        reportPermissions.AddChild(
            ClientPortalPermissions.Reports.SalesComparisonByDateRangeReport,
            L("Permission:Reports.SalesComparisonByDateRangeReport")
        );

        reportPermissions.AddChild(
            ClientPortalPermissions.Reports.OrderRequirementsListReport,
            L("Permission:Reports.OrderRequirementsListReport")
        );

        reportPermissions.AddChild(
            ClientPortalPermissions.Reports.HotListReport,
            L("Permission:Reports.HotListReport")
        );

        reportPermissions.AddChild(
            ClientPortalPermissions.Reports.SequenceLogReport,
            L("Permission:Reports.SequenceLogReport")
        );

        reportPermissions.AddChild(
            ClientPortalPermissions.Reports.ProductSalesAnalysisReport,
            L("Permission:Reports.ProductSalesAnalysisReport")
        );

        reportPermissions.AddChild(
            ClientPortalPermissions.Reports.CancellationCreditAndReplacementsReport,
            L("Permission:Reports.CancellationCreditAndReplacementsReport")
        );

        reportPermissions.AddChild(
            ClientPortalPermissions.Reports.EmployeeProductivityReport,
            L("Permission:Reports.EmployeeProductivityReport")
        );

        reportPermissions.AddChild(
            ClientPortalPermissions.Reports.OrderMasterListReport,
            L("Permission:Reports.OrderMasterListReport")
        );

        reportPermissions.AddChild(
            ClientPortalPermissions.Reports.TimeClockReportingAndSummaryReport,
            L("Permission:Reports.TimeClockReportingAndSummaryReport")
        );

        reportPermissions.AddChild(
            ClientPortalPermissions.Reports.OrderControlDataSortReport,
            L("Permission:Reports.OrderControlDataSortReport")
        );

        var deliveryManagementPermission = clientProtalGroup.AddPermission(
            ClientPortalPermissions.DeliveryManagement.Default,
            L("Permission:DeliveryManagement")
        );
        var deliveryControlPermission = deliveryManagementPermission.AddChild(
            ClientPortalPermissions.DeliveryControl.Default,
            L("Permission:DeliveryControl")
        );
        deliveryControlPermission.AddChild(
            ClientPortalPermissions.DeliveryControl.Edit,
            L("Permission:DeliveryControl.Edit")
        );
        deliveryControlPermission.AddChild(
            ClientPortalPermissions.DeliveryControl.BulkChangeOrders,
            L("Permission:DeliveryControl.BulkChangeOrders")
        );
        var deliveryRoutesPermission = deliveryManagementPermission.AddChild(
            ClientPortalPermissions.DeliveryRoutes.Default,
            L("Permission:DeliveryRoutes")
        );
        deliveryRoutesPermission.AddChild(
            ClientPortalPermissions.DeliveryRoutes.CreateAndEdit,
            L("Permission:DeliveryRoutes.CreateAndEdit")
        );
        deliveryRoutesPermission.AddChild(
            ClientPortalPermissions.DeliveryRoutes.Delete,
            L("Permission:DeliveryRoutes.Delete")
        );
        deliveryRoutesPermission.AddChild(
            ClientPortalPermissions.DeliveryRoutes.OptimizeRoute,
            L("Permission:DeliveryRoutes.OptimizeRoute")
        );
        var driverActivityPermission = deliveryManagementPermission.AddChild(
            ClientPortalPermissions.DriversActivity.Default,
            L("Permission:DriversActivity")
        );
        driverActivityPermission.AddChild(
            ClientPortalPermissions.DriversActivity.CheckOut,
            L("Permission:DriversActivity.CheckOut")
        );
        driverActivityPermission.AddChild(
            ClientPortalPermissions.DriversActivity.CheckIn,
            L("Permission:DriversActivity.CheckIn")
        );

        var checkoutboxDetails = clientProtalGroup.AddPermission(
            ClientPortalPermissions.CheckoutBox.Default,
            L("Permission:CheckoutBox")
        );
        checkoutboxDetails.AddChild(
            ClientPortalPermissions.CheckoutBox.Edit,
            L("Permission:CheckoutBox.Edit")
        );
        checkoutboxDetails.AddChild(
            ClientPortalPermissions.CheckoutBox.Delete,
            L("Permission:CheckoutBox.Delete")
        );
        checkoutboxDetails.AddChild(
            ClientPortalPermissions.CheckoutBox.Release,
            L("Permission:CheckoutBox.Release")
        );
        checkoutboxDetails.AddChild(
            ClientPortalPermissions.CheckoutBox.Print,
            L("Permission:CheckoutBox.Print")
        );
        checkoutboxDetails.AddChild(
            ClientPortalPermissions.CheckoutBox.Export,
            L("Permission:CheckoutBox.Export")
        );
        checkoutboxDetails.AddChild(
            ClientPortalPermissions.CheckoutBox.SendOrder,
            L("Permission:CheckoutBox.SendOrder")
        );

        var accountReceivablePermission = clientProtalGroup.AddPermission(
            ClientPortalPermissions.AccountReceivable.Default,
            L("Permission:AccountReceivable")
        );
        var paymentsAndAdjustmentsPermission = accountReceivablePermission.AddChild(
            ClientPortalPermissions.PaymentsAndAdjustments.Default,
            L("Permission:PaymentsAndAdjustments")
        );
        var batchDetailPermissions = paymentsAndAdjustmentsPermission.AddChild(
            ClientPortalPermissions.BatchDetails.Default,
            L("Permission:BatchDetails")
        );
        batchDetailPermissions.AddChild(
            ClientPortalPermissions.BatchDetails.CreateAndEdit,
            L("Permission:BatchDetails.CreateAndEdit")
        );
        batchDetailPermissions.AddChild(
            ClientPortalPermissions.BatchDetails.Delete,
            L("Permission:BatchDetails.Delete")
        );
        var singlePaymentPermissions = paymentsAndAdjustmentsPermission.AddChild(
            ClientPortalPermissions.SinglePayment.Default,
            L("Permission:SinglePayment")
        );
        singlePaymentPermissions.AddChild(
            ClientPortalPermissions.SinglePayment.CreateAndEdit,
            L("Permission:SinglePayment.CreateAndEdit")
        );
        singlePaymentPermissions.AddChild(
            ClientPortalPermissions.SinglePayment.Delete,
            L("Permission:SinglePayment.Delete")
        );
        var termsCodePermission = accountReceivablePermission.AddChild(
            ClientPortalPermissions.TermsCode.Default,
            L("Permission:TermsCode")
        );
        termsCodePermission.AddChild(
            ClientPortalPermissions.TermsCode.CreateAndEdit,
            L("Permission:TermsCode.CreateAndEdit")
        );
        termsCodePermission.AddChild(
            ClientPortalPermissions.TermsCode.Delete,
            L("Permission:TermsCode.Delete")
        );

        var designPermission = clientProtalGroup.AddPermission(
            ClientPortalPermissions.Design.Default,
            L("Permission:Design")
        );
        designPermission.AddChild(
            ClientPortalPermissions.Design.AssignOrder,
            L("Permission:Design.AssignOrder")
        );
        designPermission.AddChild(
            ClientPortalPermissions.Design.Print,
            L("Permission:Design.Print")
        );
        designPermission.AddChild(
            ClientPortalPermissions.Design.UpdateOrderDetails,
            L("Permission:Design.UpdateOrderDetails")
        );

        var invoiceReports = clientProtalGroup.AddPermission(
            ClientPortalPermissions.InvoiceReports.Default,
            L("Permission:InvoiceReports")
        );

        invoiceReports.AddChild(
            ClientPortalPermissions.InvoiceReports.Print,
            L("Permission:InvoiceReports.Print")
        );
        invoiceReports.AddChild(
            ClientPortalPermissions.InvoiceReports.Save,
            L("Permission:InvoiceReports.Save")
        );

        var clientPortalPermissions = context.GetGroup(ClientPortalPermissions.GroupName);

        foreach (var permission in clientPortalPermissions.Permissions)
        {
            if (
                PermissionFeatureMappings.PermissionFeatureMap.TryGetValue(
                    permission.Name,
                    out var requiredFeature
                )
            )
            {
                permission.RequireFeatures(requiredFeature);
            }
        }
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<ClientPortalResource>(name);
    }
}
