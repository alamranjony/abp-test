using MAS.FloraFire.ClientPortal.Defaults;
using Volo.Abp.Features;

namespace MAS.FloraFire.ClientPortal.Features
{
    internal class ClientPortalFeatureDefinitionProvider : FeatureDefinitionProvider
    {
        public override void Define(IFeatureDefinitionContext context)
        {
            var featureGroup = context.AddGroup(FeatureDefaults.Prefix);

            featureGroup.AddFeature(
                FeatureDefaults.Dashboard,
                defaultValue: "false",
                isVisibleToClients: false
            );
            featureGroup.AddFeature(
                FeatureDefaults.Security,
                defaultValue: "false",
                isVisibleToClients: false
            );
            featureGroup.AddFeature(
                FeatureDefaults.CommBox,
                defaultValue: "false",
                isVisibleToClients: false
            );
            featureGroup.AddFeature(
                FeatureDefaults.OrderEntryAndPOS,
                defaultValue: "false",
                isVisibleToClients: false
            );
            featureGroup.AddFeature(
                FeatureDefaults.CheckOutBox,
                defaultValue: "false",
                isVisibleToClients: false
            );
            featureGroup.AddFeature(
                FeatureDefaults.OrderControl,
                defaultValue: "false",
                isVisibleToClients: false
            );
            featureGroup.AddFeature(
                FeatureDefaults.DeliveryManagementTomTom,
                defaultValue: "false",
                isVisibleToClients: false
            );
            featureGroup.AddFeature(
                FeatureDefaults.Reports,
                defaultValue: "false",
                isVisibleToClients: false
            );
            featureGroup.AddFeature(
                FeatureDefaults.Invoicing,
                defaultValue: "false",
                isVisibleToClients: false
            );
            featureGroup.AddFeature(
                FeatureDefaults.TimeClockAndPayroll,
                defaultValue: "false",
                isVisibleToClients: false
            );
            featureGroup.AddFeature(
                FeatureDefaults.CustomerMaintenance,
                defaultValue: "false",
                isVisibleToClients: false
            );
            featureGroup.AddFeature(
                FeatureDefaults.ProductMaintenance,
                defaultValue: "false",
                isVisibleToClients: false
            );
            featureGroup.AddFeature(
                FeatureDefaults.EmployeeMaintenance,
                defaultValue: "false",
                isVisibleToClients: false
            );
            featureGroup.AddFeature(
                FeatureDefaults.VendorMaintenance,
                defaultValue: "false",
                isVisibleToClients: false
            );
            featureGroup.AddFeature(
                FeatureDefaults.GiftCardMaintenance,
                defaultValue: "false",
                isVisibleToClients: false
            );
            featureGroup.AddFeature(
                FeatureDefaults.Settings,
                defaultValue: "false",
                isVisibleToClients: false
            );
            featureGroup.AddFeature(
                FeatureDefaults.HelpAndTutorials,
                defaultValue: "false",
                isVisibleToClients: false
            );
            featureGroup.AddFeature(
                FeatureDefaults.DiscountMaintenance,
                defaultValue: "false",
                isVisibleToClients: false
            );
            featureGroup.AddFeature(
                FeatureDefaults.DesignerWorkFlow,
                defaultValue: "false",
                isVisibleToClients: false
            );
            featureGroup.AddFeature(
                FeatureDefaults.Bloomnet,
                defaultValue: "false",
                isVisibleToClients: false
            );
            featureGroup.AddFeature(
                FeatureDefaults.Teleflora,
                defaultValue: "false",
                isVisibleToClients: false
            );
            featureGroup.AddFeature(
                FeatureDefaults.FTD,
                defaultValue: "false",
                isVisibleToClients: false
            );
            featureGroup.AddFeature(
                FeatureDefaults.MASDirectNetworkInterface,
                defaultValue: "false",
                isVisibleToClients: false
            );
            featureGroup.AddFeature(
                FeatureDefaults.FSN,
                defaultValue: "false",
                isVisibleToClients: false
            );
            featureGroup.AddFeature(
                FeatureDefaults.ComprehensiveOrderSearch,
                defaultValue: "false",
                isVisibleToClients: false
            );
            featureGroup.AddFeature(
                FeatureDefaults.WillCallManagement,
                defaultValue: "false",
                isVisibleToClients: false
            );
            featureGroup.AddFeature(
                FeatureDefaults.ElectronicTripSheets,
                defaultValue: "false",
                isVisibleToClients: false
            );
            featureGroup.AddFeature(
                FeatureDefaults.AccountsReceivable,
                defaultValue: "false",
                isVisibleToClients: false
            );
            featureGroup.AddFeature(
                FeatureDefaults.CreditCardProcessing,
                defaultValue: "false",
                isVisibleToClients: false
            );
            featureGroup.AddFeature(
                FeatureDefaults.OpenAPI,
                defaultValue: "false",
                isVisibleToClients: false
            );
            featureGroup.AddFeature(
                FeatureDefaults.WireServiceReconciliation,
                defaultValue: "false",
                isVisibleToClients: false
            );
            featureGroup.AddFeature(
                FeatureDefaults.Marketing,
                defaultValue: "false",
                isVisibleToClients: false
            );
            featureGroup.AddFeature(
                FeatureDefaults.DeliveryPayPerPackageAndTripSheetAudit,
                defaultValue: "false",
                isVisibleToClients: false
            );
            featureGroup.AddFeature(
                FeatureDefaults.StandingOrderManagement,
                defaultValue: "false",
                isVisibleToClients: false
            );
            featureGroup.AddFeature(
                FeatureDefaults.EmployeeMessagingSystem,
                defaultValue: "false",
                isVisibleToClients: false
            );
            featureGroup.AddFeature(
                FeatureDefaults.InventoryPriceSheets,
                defaultValue: "false",
                isVisibleToClients: false
            );
            featureGroup.AddFeature(
                FeatureDefaults.InventoryReporting,
                defaultValue: "false",
                isVisibleToClients: false
            );
            featureGroup.AddFeature(
                FeatureDefaults.PurchaseOrders,
                defaultValue: "false",
                isVisibleToClients: false
            );
            featureGroup.AddFeature(
                FeatureDefaults.MerchandiseTransfers,
                defaultValue: "false",
                isVisibleToClients: false
            );
            featureGroup.AddFeature(
                FeatureDefaults.DelinquentAccountTracking,
                defaultValue: "false",
                isVisibleToClients: false
            );
            featureGroup.AddFeature(
                FeatureDefaults.VehicleMaintenanceTracking,
                defaultValue: "false",
                isVisibleToClients: false
            );
            featureGroup.AddFeature(
                FeatureDefaults.CustomerService,
                defaultValue: "false",
                isVisibleToClients: false
            );
            featureGroup.AddFeature(
                FeatureDefaults.HumanResources,
                defaultValue: "false",
                isVisibleToClients: false
            );
            featureGroup.AddFeature(
                FeatureDefaults.SpecialEventsAndWedding,
                defaultValue: "false",
                isVisibleToClients: false
            );
            featureGroup.AddFeature(
                FeatureDefaults.PoolManagement,
                defaultValue: "false",
                isVisibleToClients: false
            );
            featureGroup.AddFeature(
                FeatureDefaults.GeneralLedger,
                defaultValue: "false",
                isVisibleToClients: false
            );
            featureGroup.AddFeature(
                FeatureDefaults.PaymentAndAdjustment,
                defaultValue: "false",
                isVisibleToClients: false
            );
        }
    }
}
