using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.ValueTypeSettings.Customers;
using MAS.FloraFire.ClientPortal.ValueTypeSettings.Employees;
using MAS.FloraFire.ClientPortal.ValueTypeSettings.GiftCards;
using MAS.FloraFire.ClientPortal.ValueTypeSettings.Orders;
using MAS.FloraFire.ClientPortal.ValueTypeSettings.Products;
using MAS.FloraFire.ClientPortal.ValueTypeSettings.Vehicles;
using Volo.Abp.Application.Services;

namespace MAS.FloraFire.ClientPortal.ValueTypeSettings;

public interface IValueTypeSettingAppService : IApplicationService
{
    Task SaveValueTypeSettingAsync(CreateUpdateValueTypeSettingDto input);
    Task<ValueTypeSettingDto> GetValueTypeSettingAsync();
    Task<CustomerSettingsDto> GetCustomerValueTypeSettingAsync();
    Task<ProductSettingsDto> GetProductValueTypeSettingAsync();
    Task<EmployeeSettingsDto> GetEmployeeValueTypeSettingAsync();
    Task<VehicleSettingsDto> GetVehicleValueTypeSettingAsync();
    Task<GiftCardSettingsDto> GetGiftCardValueTypeSettingAsync();
    Task<OrderSettingsDto> GetOrderValueTypeSettingAsync();
}
