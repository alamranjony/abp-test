namespace MAS.FloraFire.ClientPortal.Settings;

public static class ValueTypeSettings
{
    private const string Prefix = "ClientPortal";

    public static class Customers
    {
        private const string Default = Prefix + ".Customers";
        public const string Status = Default + ".Status";
        public const string AcctClass = Default + ".AcctClass";
        public const string AcctManager = Default + ".AcctManager";
        public const string InvoicePaymentSchedule = Default + ".InvoicePaymentSchedule";
        public const string ARStatementInvoiceType = Default + ".ARStatementInvoiceType";
        public const string PriceSheetCode = Default + ".PriceSheetCode";
        public const string ReferredBy = Default + ".ReferredBy";
    }

    public static class Products
    {
        private const string Default = Prefix + ".Products";
        public const string ProductType = Default + ".ProductType";
        public const string Department = Default + ".Department";
        public const string CareCode = Default + ".CareCode";
    }

    public static class Employees
    {
        private const string Default = Prefix + ".Employees";
        public const string Status = Default + ".Status";
        public const string Department = Default + ".Department";
        public const string Role = Default + ".Role";
        public const string ContactPersonRelation = Default + ".ContactPersonRelation";
    }

    public static class Vehicles
    {
        private const string Default = Prefix + ".Vehicles";
        public const string Status = Default + ".Status";
    }

    public static class GiftCards
    {
        private const string Default = Prefix + ".GiftCards";
        public const string Reason = Default + ".Reason";
    }

    public static class Orders
    {
        private const string Default = Prefix + ".Orders";
        public const string Tip = Default + ".Tip";
        public const string MiscIncomeReason = Default + ".MiscIncomeReason";
        public const string PaidOutReason = Default + ".PaidOutReason";
        public const string CancelSaleReason = Default + ".CancelSaleReason";
        public const string ReplacementReason = Default + ".ReplacementReason";
        public const string OrderTypesForPrintingOverride =
            Default + ".OrderTypeForPrintingOverride";
    }
}
