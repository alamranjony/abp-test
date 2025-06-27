using MAS.FloraFire.ClientPortal.Localization;
using Volo.Abp.Localization;
using Volo.Abp.Settings;

namespace MAS.FloraFire.ClientPortal.Settings;

public class ValueTypeSettingDefinitionProvider : SettingDefinitionProvider
{
    public override void Define(ISettingDefinitionContext context)
    {
        context.Add(
            new SettingDefinition(
                ValueTypeSettings.Customers.Status,
                defaultValue: null,
                displayName: L("DisplayName:ClientPortal.ValueTypeSettings.Customers.Status"),
                description: L("Description:ClientPortal.ValueTypeSettings.Customers.Status")
            ),
            new SettingDefinition(
                ValueTypeSettings.Customers.AcctClass,
                defaultValue: null,
                displayName: L("DisplayName:ClientPortal.ValueTypeSettings.Customers.AcctClass"),
                description: L("Description:ClientPortal.ValueTypeSettings.Customers.AcctClass")
            ),
            new SettingDefinition(
                ValueTypeSettings.Customers.AcctManager,
                defaultValue: null,
                displayName: L("DisplayName:ClientPortal.ValueTypeSettings.Customers.AcctManager"),
                description: L("Description:ClientPortal.ValueTypeSettings.Customers.AcctManager")
            ),
            new SettingDefinition(
                ValueTypeSettings.Customers.InvoicePaymentSchedule,
                defaultValue: null,
                displayName: L(
                    "DisplayName:ClientPortal.ValueTypeSettings.Customers.InvoicePaymentSchedule"
                ),
                description: L(
                    "Description:ClientPortal.ValueTypeSettings.Customers.InvoicePaymentSchedule"
                )
            ),
            new SettingDefinition(
                ValueTypeSettings.Customers.ARStatementInvoiceType,
                defaultValue: null,
                displayName: L(
                    "DisplayName:ClientPortal.ValueTypeSettings.Customers.ARStatementInvoiceType"
                ),
                description: L(
                    "Description:ClientPortal.ValueTypeSettings.Customers.ARStatementInvoiceType"
                )
            ),
            new SettingDefinition(
                ValueTypeSettings.Customers.PriceSheetCode,
                defaultValue: null,
                displayName: L(
                    "DisplayName:ClientPortal.ValueTypeSettings.Customers.PriceSheetCode"
                ),
                description: L(
                    "Description:ClientPortal.ValueTypeSettings.Customers.PriceSheetCode"
                )
            ),
            new SettingDefinition(
                ValueTypeSettings.Customers.ReferredBy,
                defaultValue: null,
                displayName: L("DisplayName:ClientPortal.ValueTypeSettings.Customers.ReferredBy"),
                description: L("Description:ClientPortal.ValueTypeSettings.Customers.ReferredBy")
            ),
            // products
            new SettingDefinition(
                ValueTypeSettings.Products.ProductType,
                defaultValue: null,
                displayName: L("DisplayName:ClientPortal.ValueTypeSettings.Products.ProductType"),
                description: L("Description:ClientPortal.ValueTypeSettings.Products.ProductType")
            ),
            new SettingDefinition(
                ValueTypeSettings.Products.Department,
                defaultValue: null,
                displayName: L("DisplayName:ClientPortal.ValueTypeSettings.Products.Department"),
                description: L("Description:ClientPortal.ValueTypeSettings.Products.Department")
            ),
            new SettingDefinition(
                ValueTypeSettings.Products.CareCode,
                defaultValue: null,
                displayName: L("DisplayName:ClientPortal.ValueTypeSettings.Products.CareCode"),
                description: L("Description:ClientPortal.ValueTypeSettings.Products.CareCode")
            ),
            // employees
            new SettingDefinition(
                ValueTypeSettings.Employees.Status,
                defaultValue: null,
                displayName: L("DisplayName:ClientPortal.ValueTypeSettings.Employees.Status"),
                description: L("DisplayName:ClientPortal.ValueTypeSettings.Employees.Status")
            ),
            new SettingDefinition(
                ValueTypeSettings.Employees.Department,
                defaultValue: null,
                displayName: L("DisplayName:ClientPortal.ValueTypeSettings.Employees.Department"),
                description: L("DisplayName:ClientPortal.ValueTypeSettings.Employees.Department")
            ),
            new SettingDefinition(
                ValueTypeSettings.Employees.Role,
                defaultValue: null,
                displayName: L("DisplayName:ClientPortal.ValueTypeSettings.Employees.Role"),
                description: L("DisplayName:ClientPortal.ValueTypeSettings.Employees.Role")
            ),
            new SettingDefinition(
                ValueTypeSettings.Employees.ContactPersonRelation,
                defaultValue: null,
                displayName: L(
                    "DisplayName:ClientPortal.ValueTypeSettings.Employees.ContactPersonRelation"
                ),
                description: L(
                    "DisplayName:ClientPortal.ValueTypeSettings.Employees.ContactPersonRelation"
                )
            ),
            //vehicles
            new SettingDefinition(
                ValueTypeSettings.Vehicles.Status,
                defaultValue: null,
                displayName: L("DisplayName:ClientPortal.ValueTypeSettings.Vehicles.Status"),
                description: L("DisplayName:ClientPortal.ValueTypeSettings.Vehicles.Status")
            ),
            //GiftCard
            new SettingDefinition(
                ValueTypeSettings.GiftCards.Reason,
                defaultValue: null,
                displayName: L("DisplayName:ClientPortal.ValueTypeSettings.GiftCards.Reason"),
                description: L("DisplayName:ClientPortal.ValueTypeSettings.GiftCards.Reason")
            ),
            //Orders
            new SettingDefinition(
                ValueTypeSettings.Orders.Tip,
                defaultValue: null,
                displayName: L("DisplayName:ClientPortal.ValueTypeSettings.Orders.Tip"),
                description: L("DisplayName:ClientPortal.ValueTypeSettings.Orders.Tip")
            ),
            new SettingDefinition(
                ValueTypeSettings.Orders.MiscIncomeReason,
                defaultValue: null,
                displayName: L(
                    "DisplayName:ClientPortal.ValueTypeSettings.Orders.MiscIncomeReason"
                ),
                description: L("DisplayName:ClientPortal.ValueTypeSettings.Orders.MiscIncomeReason")
            ),
            new SettingDefinition(
                ValueTypeSettings.Orders.PaidOutReason,
                defaultValue: null,
                displayName: L("DisplayName:ClientPortal.ValueTypeSettings.Orders.PaidOutReason"),
                description: L("DisplayName:ClientPortal.ValueTypeSettings.Orders.PaidOutReason")
            ),
            new SettingDefinition(
                ValueTypeSettings.Orders.CancelSaleReason,
                defaultValue: null,
                displayName: L(
                    "DisplayName:ClientPortal.ValueTypeSettings.Orders.CancelSaleReason"
                ),
                description: L("DisplayName:ClientPortal.ValueTypeSettings.Orders.CancelSaleReason")
            ),
            new SettingDefinition(
                ValueTypeSettings.Orders.ReplacementReason,
                defaultValue: null,
                displayName: L(
                    "DisplayName:ClientPortal.ValueTypeSettings.Orders.ReplacementReason"
                ),
                description: L(
                    "DisplayName:ClientPortal.ValueTypeSettings.Orders.ReplacementReason"
                )
            ),
            new SettingDefinition(
                ValueTypeSettings.Orders.OrderTypesForPrintingOverride,
                defaultValue: null,
                displayName: L(
                    "DisplayName:ClientPortal.ValueTypeSettings.Orders.OrderTypesForPrintingOverride"
                ),
                description: L(
                    "DisplayName:ClientPortal.ValueTypeSettings.Orders.OrderTypesForPrintingOverride"
                )
            )
        );
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<ClientPortalResource>(name);
    }
}
