using System;
using System.ComponentModel.DataAnnotations;

namespace MAS.FloraFire.ClientPortal.ValueTypeSettings.Orders;

public class CreateUpdateOrderSettingsDto
{
    [Required]
    public Guid Tip { get; set; }

    [Required]
    public Guid MiscIncomeReason { get; set; }

    [Required]
    public Guid PaidOutReason { get; set; }

    [Required]
    public Guid OrderTypesForPrintingOverride { get; set; }
}
