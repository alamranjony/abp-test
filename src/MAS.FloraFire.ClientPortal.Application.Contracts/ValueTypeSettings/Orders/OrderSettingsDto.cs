using System;

namespace MAS.FloraFire.ClientPortal.ValueTypeSettings.Orders;

public class OrderSettingsDto
{
    public Guid? Tip { get; set; }
    public Guid? MiscIncomeReason { get; set; }
    public Guid? PaidOutReason { get; set; }
    public Guid? CancelSaleReason { get; set; }
    public Guid? ReplacementReason { get; set; }
    public Guid? OrderTypesForPrintingOverride { get; set; }
}
