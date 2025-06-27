using System;
using MAS.FloraFire.ClientPortal.Common;
using Volo.Abp.Application.Dtos;

namespace MAS.FloraFire.ClientPortal.StoreSpecificSettings.WireServiceAllocationSettings;

public class WireServiceAllocationSettingDto : CreationAuditedEntityDto<Guid>
{
    public WireService WireServiceType { get; set; }
    public int Quota { get; set; }
    public decimal IncomingDeliveryCharge { get; set; }
    public decimal WireInCommission { get; set; }
    public decimal WireOutCommission { get; set; }
    public decimal ClearingFees { get; set; }
    public decimal ExchangeRate { get; set; }
    public Guid StoreId { get; set; }
}
