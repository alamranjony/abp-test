using System;
using MAS.FloraFire.ClientPortal.Common;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.Settings.StoreSpecificSettings;

public class WireServiceAllocationSetting : FullAuditedAggregateRoot<Guid>, IMultiTenant
{
    public WireService WireServiceType { get; set; }
    public int Quota { get; set; }
    public decimal IncomingDeliveryCharge { get; set; }
    public decimal WireInCommission { get; set; }
    public decimal WireOutCommission { get; set; }
    public decimal ClearingFees { get; set; }
    public decimal ExchangeRate { get; set; }
    public Guid? TenantId { get; set; }
    public Guid? StoreId { get; set; }
    public uint OrderCount { get; set; }
}
