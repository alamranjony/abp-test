using System.Collections.Generic;
using MAS.FloraFire.ClientPortal.Defaults;

namespace MAS.FloraFire.ClientPortal.Permissions
{
    public static class PermissionFeatureMappings
    {
        public static readonly Dictionary<string, string> PermissionFeatureMap =
            new()
            {
                { ClientPortalPermissions.Customers.Default, FeatureDefaults.CustomerMaintenance },
                { ClientPortalPermissions.Discounts.Default, FeatureDefaults.DiscountMaintenance },
                {
                    ClientPortalPermissions.Vehicles.Default,
                    FeatureDefaults.VehicleMaintenanceTracking
                },
                { ClientPortalPermissions.GiftCards.Default, FeatureDefaults.GiftCardMaintenance },
                { ClientPortalPermissions.Products.Default, FeatureDefaults.ProductMaintenance },
                {
                    ClientPortalPermissions.Deliveries.Default,
                    FeatureDefaults.DeliveryManagementTomTom
                },
                { ClientPortalPermissions.Employees.Default, FeatureDefaults.EmployeeMaintenance },
                { ClientPortalPermissions.Payrolls.Default, FeatureDefaults.TimeClockAndPayroll },
                { ClientPortalPermissions.Settings.Default, FeatureDefaults.Settings },
                { ClientPortalPermissions.Orders.Default, FeatureDefaults.OrderEntryAndPOS },
                { ClientPortalPermissions.Reports.Default, FeatureDefaults.Reports },
                { ClientPortalPermissions.Design.Default, FeatureDefaults.DesignerWorkFlow },
            };
    }
}
