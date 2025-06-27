using System;
using MAS.FloraFire.ClientPortal.Common;
using Volo.Abp.Application.Dtos;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.Deliveries;

public class DeliveryShortCodeDto : EntityDto<Guid>, IMultiTenant
{
    public required string Code { get; set; }
    public required string Name { get; set; }
    public required string Address1 { get; set; }
    public string? Address2 { get; set; }
    public Guid CountryId { get; set; }
    public Guid StateProvinceId { get; set; }
    public required string Country { get; set; }
    public required string StateProvince { get; set; }
    public required string City { get; set; }
    public required string ZipCode { get; set; }
    public DeliveryType DeliveryType { get; set; }
    public string? PhoneNumber { get; set; }
    public string? SpecialInstruction { get; set; }
    public bool UseDefaultDeliveryCharge { get; set; }
    public decimal SpecialDeliveryCharge { get; set; }
    public Guid? StoreId { get; set; }
    public Guid? ZoneId { get; set; }
    public Guid? TenantId { get; }
    public string? StoreCode { get; set; }
    public string? DeliveryZone { get; set; }
    public string DeliveryTypeName => DeliveryType.GetEnumDescription(true);
}
