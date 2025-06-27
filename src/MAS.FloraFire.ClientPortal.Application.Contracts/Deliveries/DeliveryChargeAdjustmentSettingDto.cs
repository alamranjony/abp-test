using System;
using Volo.Abp.Application.Dtos;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.Deliveries;

public class DeliveryChargeAdjustmentSettingDto
{
    public decimal PriceAdjustment { get; set; }
    public bool IsEnabled { get; set; }
    public bool IsIncreaseNow { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public Guid? TenantId { get; }
}
