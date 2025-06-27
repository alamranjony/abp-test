namespace MAS.FloraFire.ClientPortal.Permissions;

public static class ClientPortalPermissions
{
    public const string GroupName = "ClientPortal";

    public const string Host = GroupName + ".Host";

    public static class Values
    {
        public const string Default = GroupName + ".Values";
    }

    public static class Customers
    {
        public const string Default = GroupName + ".Customers";
        public const string CreateAndEdit = Default + ".CreateAndEdit";
        public const string View = Default + ".View";
        public const string Delete = Default + ".Delete";
        public const string Export = Default + ".Export";
        public const string Import = Default + ".Import";
        public const string OrderHistory = Default + ".OrderHistory";
        public const string BalanceDetails = Default + ".BalanceDetails";
        public const string CustomerComments = Default + ".CustomerComments";
    }

    public static class CorporateSettings
    {
        public const string Default = GroupName + ".CorporateSettings";
    }

    public static class TenantEmailSettings
    {
        public const string Default = GroupName + ".TenantEmailSettings";
        public const string Edit = Default + ".Edit";
    }

    public static class Vehicles
    {
        public const string Default = GroupName + ".Vehicles";
        public const string CreateAndEdit = Default + ".CreateAndEdit";
        public const string Delete = Default + ".Delete";
        public const string Export = Default + ".Export";
    }

    public static class Shops
    {
        public const string Default = GroupName + ".Shops";
        public const string CreateAndEdit = Default + ".CreateAndEdit";
        public const string Delete = Default + ".Delete";
    }

    public static class Stores
    {
        public const string Default = GroupName + ".Stores";
    }

    public static class MessageShortcuts
    {
        public const string Default = GroupName + ".MessageShortcuts";
        public const string CreateAndEdit = Default + ".CreateAndEdit";
        public const string Delete = Default + ".Delete";
        public const string Export = Default + ".Export";
    }

    public static class CreditCardSettings
    {
        public const string Default = GroupName + ".CreditCardSettings";
    }

    public static class Products
    {
        public const string Default = GroupName + ".Products";
        public const string CreateAndEdit = Default + ".CreateAndEdit";
        public const string Delete = Default + ".Delete";
        public const string Export = Default + ".Export";
        public const string Import = Default + ".Import";
    }

    public static class Logs
    {
        public const string Default = GroupName + ".Logs";
        public const string View = Default + ".View";
    }

    public static class GiftCards
    {
        public const string Default = GroupName + ".GiftCards";
        public const string CreateAndEdit = Default + ".CreateAndEdit";
        public const string Delete = Default + ".Delete";
        public const string Export = Default + ".Export";
    }

    public static class Deliveries
    {
        public const string Default = GroupName + ".Deliveries";
    }

    public static class DeliveryZones
    {
        public const string Default = GroupName + ".DeliveryZones";
        public const string CreateAndEdit = Default + ".CreateAndEdit";
        public const string Delete = Default + ".Delete";
    }

    public static class AccountSettings
    {
        public const string Default = GroupName + ".AccountSettings";
    }

    public static class EmployeeSettings
    {
        public const string Default = GroupName + ".EmployeeSettings";
    }

    public static class Employees
    {
        public const string Default = GroupName + ".Employees";
        public const string CreateAndEdit = Default + ".CreateAndEdit";
        public const string Delete = Default + ".Delete";
        public const string Export = Default + ".Export";
    }

    public static class SmsTemplates
    {
        public const string Default = GroupName + ".SmsTemplates";
        public const string CreateAndEdit = Default + ".CreateAndEdit";
        public const string Delete = Default + ".Delete";
    }

    public static class TwilioSmsSettings
    {
        public const string Default = GroupName + ".TwilioSmsSettings";
        public const string Update = Default + ".Update";
    }

    public static class DeliveryModeDateMap
    {
        public const string Default = GroupName + ".DeliveryModeDateMap";
        public const string Edit = Default + ".Edit";
    }

    public static class QueuedEmails
    {
        public const string Default = GroupName + ".QueuedEmails";
    }

    public static class SchedulerSettings
    {
        public const string Default = GroupName + ".SchedulerSettings";
    }

    public static class Orders
    {
        public const string Default = GroupName + ".Orders";
        public const string CreateAndEdit = Default + ".CreateAndEdit";
        public const string OrderDetails = Default + ".OrderDetails";
        public const string LockedOrder = Default + ".LockedOrder";
        public const string CancelOrder = Default + ".CancelOrder";
        public const string HoldOrder = Default + ".HoldOrder";
        public const string RejectOrder = Default + ".RejectOrder";
        public const string ConfirmDelivery = Default + ".ConfirmDelivery";
        public const string CheckGiftCardBalance = Default + ".CheckGiftCardBalance";
        public const string ViewNotepad = Default + ".ViewNotepad";
        public const string CreateReplacementOrder = Default + ".CreateReplacementOrder";
        public const string CreateRedeliveryOrder = Default + ".CreateRedeliveryOrder";
        public const string CreditOrder = Default + ".CreditOrder";
        public const string CompleteUnPaidOrder = Default + ".CompleteUnPaidOrder";
        public const string CompleteWillCallOrder = Default + ".CompleteWillCallOrder";
        public const string PrintOrderAndCards = Default + ".PrintOrderAndCards";
        public const string OpeningBalance = Default + ".OpeningBalance";
        public const string WillCallQueue = Default + ".WillCallQueue";
        public const string MiscOrder = Default + ".MiscOrder";
    }

    public static class MessageTemplates
    {
        public const string Default = GroupName + ".MessageTemplates";
        public const string CreateAndEdit = Default + ".CreateAndEdit";
        public const string Delete = Default + ".Delete";
    }

    public static class SmsHistories
    {
        public const string Default = GroupName + ".SmsHistories";
    }

    public static class Settings
    {
        public const string Default = GroupName + ".Settings";
    }

    public static class Payrolls
    {
        public const string Default = GroupName + ".Payrolls";
        public const string ClockOthersInOut = Default + ".ClockOthersInOut";
        public const string TimeCardSelfReport = Default + ".TimeCardSelfReport";
        public const string TimeCardSelfReportEdit = Default + ".TimeCardSelfReportEdit";
        public const string TimeCardOtherReport = Default + ".TimeCardOtherReport";
        public const string TimeCardOtherReportEdit = Default + ".TimeCardOtherReportEdit";
        public const string ClosePayPeriod = Default + ".ClosePayPeriod";
        public const string Export = Default + ".Export";
        public const string Import = Default + ".Import";
    }

    public static class Discounts
    {
        public const string Default = GroupName + ".Discounts";
        public const string CreateAndEdit = Default + ".CreateAndEdit";
        public const string Delete = Default + ".Delete";
        public const string Export = Default + ".Export";
    }

    public static class Commissions
    {
        public const string Default = GroupName + ".Commissions";
        public const string Edit = Default + ".Edit";
    }

    public static class WireServiceShops
    {
        public const string Default = GroupName + ".WireServiceShops";
        public const string CreateAndEdit = Default + ".CreateAndEdit";
        public const string Delete = Default + ".Delete";
    }

    public static class Ecommerce
    {
        public const string Default = GroupName + ".Ecommerce";
        public const string Login = Default + ".Login";
    }

    public static class PaymentTransactionCodes
    {
        public const string Default = GroupName + ".PaymentTransactionCodes";
        public const string CreateAndEdit = Default + ".CreateAndEdit";
        public const string Delete = Default + ".Delete";
    }

    public static class StoreSpecificCreditCardSetups
    {
        public const string Default = GroupName + ".StoreSpecificCreditCardSetups";
    }

    public static class StoreSpecificWireServiceAllocationSettings
    {
        public const string Default = GroupName + ".StoreSpecificWireServiceAllocationSettings";
    }

    public static class WireServiceSetup
    {
        public const string Default = GroupName + ".WireServiceSetup";
    }

    public static class DeliveryManagement
    {
        public const string Default = GroupName + ".DeliveryManagement";
    }

    public static class BatchDetails
    {
        public const string Default = GroupName + ".BatchDetails";
        public const string CreateAndEdit = Default + ".CreateAndEdit";
        public const string Delete = Default + ".Delete";
    }

    public static class Reports
    {
        public const string Default = GroupName + ".Reports";

        public const string SalesJournalReport = Default + ".SalesJournalReport";

        public const string BusinessAnalysisReport = Default + ".BusinessAnalysisReport";

        public const string SalesComparisonByDateRangeReport =
            Default + ".SalesComparisonByDateRangeReport";

        public const string OrderRequirementsListReport = Default + ".OrderRequirementsListReport";

        public const string HotListReport = Default + ".HotListReport";

        public const string SequenceLogReport = Default + ".SequenceLogReport";

        public const string ProductSalesAnalysisReport = Default + ".ProductSalesAnalysisReport";

        public const string CancellationCreditAndReplacementsReport =
            Default + ".CancellationCreditAndReplacementsReport";

        public const string EmployeeProductivityReport = Default + ".EmployeeProductivityReport";

        public const string OrderMasterListReport = Default + ".OrderMasterListReport";

        public const string TimeClockReportingAndSummaryReport =
            Default + ".TimeClockReportingAndSummaryReport";

        public const string OrderControlDataSortReport = Default + ".OrderControlDataSortReport";
    }

    public static class SinglePayment
    {
        public const string Default = GroupName + ".SinglePayment";
        public const string CreateAndEdit = Default + ".CreateAndEdit";
        public const string Delete = Default + ".Delete";
    }

    public static class DriversActivity
    {
        public const string Default = GroupName + ".DriversActivity";
        public const string CheckOut = Default + ".CheckOut";
        public const string CheckIn = Default + ".CheckIn";
    }

    public static class CheckoutBox
    {
        public const string Default = GroupName + ".CheckoutBox";
        public const string Edit = Default + ".Edit";
        public const string Delete = Default + ".Delete";
        public const string Release = Default + ".Release";
        public const string Print = Default + ".Print";
        public const string Export = Default + ".Export";
        public const string SendOrder = Default + ".SendOrder";
    }

    public static class Printing
    {
        public const string Default = GroupName + ".Printing";
        public const string CreateAccount = Default + ".CreateAccount";
    }

    public static class WireServiceMessage
    {
        public const string Default = GroupName + ".WireServiceMessage";
        public const string CreateAndEdit = Default + ".CreateAndEdit";
        public const string Delete = Default + ".Delete";
    }

    public static class TermsCode
    {
        public const string Default = GroupName + ".TermsCode";
        public const string CreateAndEdit = Default + ".CreateAndEdit";
        public const string Delete = Default + ".Delete";
    }

    public static class ShippingServices
    {
        public const string Default = GroupName + ".ShippingServices";
    }

    public static class DeliverySlots
    {
        public const string Default = GroupName + ".DeliverySlots";
    }

    public static class DeliveryModes
    {
        public const string Default = GroupName + ".DeliveryModes";
    }

    public static class DeliveryCodes
    {
        public const string Default = GroupName + ".DeliveryCodes";
        public const string CreateAndEdit = Default + ".CreateAndEdit";
        public const string Delete = Default + ".Delete";
    }

    public static class DeliveryChargeAdjustmentSettings
    {
        public const string Default = GroupName + ".DeliveryChargeAdjustmentSettings";
    }

    public static class DeliveryShortCodes
    {
        public const string Default = GroupName + ".DeliveryShortCodes";
        public const string CreateAndEdit = Default + ".CreateAndEdit";
        public const string Delete = Default + ".Delete";
        public const string Export = Default + ".Export";
        public const string Import = Default + ".Import";
    }

    public static class DeliveryMapOptionsSettings
    {
        public const string Default = GroupName + ".DeliveryMapOptionsSettings";
    }

    public static class DeliveryControl
    {
        public const string Default = GroupName + ".DeliveryControl";
        public const string Edit = Default + ".Edit";
        public const string BulkChangeOrders = Default + ".BulkChangeOrders";
    }

    public static class DeliveryRoutes
    {
        public const string Default = GroupName + ".DeliveryRoutes";
        public const string CreateAndEdit = Default + ".CreateAndEdit";
        public const string Delete = Default + ".Delete";
        public const string OptimizeRoute = Default + ".OptimizeRoute";
    }

    public static class AccountReceivable
    {
        public const string Default = GroupName + ".AccountReceivable";
    }

    public static class PaymentsAndAdjustments
    {
        public const string Default = GroupName + ".PaymentsAndAdjustments";
    }

    public static class Design
    {
        public const string Default = GroupName + ".Design";
        public const string AssignOrder = Default + ".AssignOrder";
        public const string Print = Default + ".Print";
        public const string UpdateOrderDetails = Default + ".UpdateOrderDetails";
    }

    public static class Messages
    {
        public const string Default = GroupName + ".Messages";
    }

    public static class Email
    {
        public const string Default = GroupName + ".Email";
    }

    public static class StoreSpecificSettings
    {
        public const string Default = GroupName + ".StoreSpecificSettings";
    }

    public static class IdentityPermissions
    {
        public const string GroupName = "AbpIdentity";

        public static class Roles
        {
            public const string Default = GroupName + ".Roles";
            public const string Create = Default + ".Create";
            public const string Update = Default + ".Update";
            public const string Delete = Default + ".Delete";
            public const string ManagePermissions = Default + ".ManagePermissions";
        }

        public static class Users
        {
            public const string Default = GroupName + ".Users";
            public const string Create = Default + ".Create";
            public const string Update = Default + ".Update";
            public const string Delete = Default + ".Delete";
            public const string ManagePermissions = Default + ".ManagePermissions";
            public const string ManageRoles = Update + ".ManageRoles";
        }

        public static class UserLookup
        {
            public const string Default = GroupName + ".UserLookup";
        }
    }

    public static class InvoiceReports
    {
        public const string Default = GroupName + ".InvoiceReports";
        public const string Print = Default + ".Print";
        public const string Save = Default + ".Save";
    }
}
