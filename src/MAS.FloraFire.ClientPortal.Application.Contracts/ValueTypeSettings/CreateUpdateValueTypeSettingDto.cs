using System;
using MAS.FloraFire.ClientPortal.ValueTypeSettings.Customers;
using MAS.FloraFire.ClientPortal.ValueTypeSettings.Employees;
using MAS.FloraFire.ClientPortal.ValueTypeSettings.GiftCards;
using MAS.FloraFire.ClientPortal.ValueTypeSettings.Orders;
using MAS.FloraFire.ClientPortal.ValueTypeSettings.Products;
using MAS.FloraFire.ClientPortal.ValueTypeSettings.Vehicles;

namespace MAS.FloraFire.ClientPortal.ValueTypeSettings;

public class CreateUpdateValueTypeSettingDto
{
    public Guid? TenantId { get; set; }
    public CreateUpdateCustomerSettingsDto CustomerSettings { get; set; } = new();
    public CreateUpdateProductSettingsDto ProductSettings { get; set; } = new();
    public CreateUpdateEmployeeSettingsDto EmployeeSettings { get; set; } = new();
    public CreateUpdateVehicleSettingsDto VehicleSettings { get; set; } = new();
    public CreateUpdateGiftCardSettingsDto GiftCardSettings { get; set; } = new();
    public CreateUpdateOrderSettingsDto OrderSettings { get; set; } = new();
}
