using System;
using MAS.FloraFire.ClientPortal.ValueTypeSettings.Customers;
using MAS.FloraFire.ClientPortal.ValueTypeSettings.Employees;
using MAS.FloraFire.ClientPortal.ValueTypeSettings.GiftCards;
using MAS.FloraFire.ClientPortal.ValueTypeSettings.Orders;
using MAS.FloraFire.ClientPortal.ValueTypeSettings.Products;
using MAS.FloraFire.ClientPortal.ValueTypeSettings.Vehicles;
using Volo.Abp.Application.Dtos;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.ValueTypeSettings;

public class ValueTypeSettingDto : AuditedEntityDto<Guid>, IMultiTenant
{
    public Guid? TenantId { get; }

    public CustomerSettingsDto CustomerSettings { get; set; } = new();
    public ProductSettingsDto ProductSettings { get; set; } = new();
    public EmployeeSettingsDto EmployeeSettings { get; set; } = new();
    public VehicleSettingsDto VehicleSettings { get; set; } = new();
    public GiftCardSettingsDto GiftCardSettings { get; set; } = new();
    public OrderSettingsDto OrderSettings { get; set; } = new();
}
