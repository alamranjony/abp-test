using System;
using Volo.Abp.Domain.Entities;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.Deliveries;

public class DeliveryShortCode : AggregateRoot<Guid>, IMultiTenant
{
    public required string Code { get; set; }
    public required string Name { get; set; }
    public required string Address1 { get; set; }
    public string? Address2 { get; set; }
    public Guid CountryId { get; set; }
    public Guid StateProvinceId { get; set; }
    public required string City { get; set; }
    public required string ZipCode { get; set; }
    public string? PhoneNumber { get; set; }
    public string? SpecialInstruction { get; set; }
    public Guid? StoreId { get; set; }
    public DeliveryType DeliveryType { get; set; }
    public Guid? ZoneId { get; set; }
    public bool UseDefaultDeliveryCharge { get; set; }
    public decimal SpecialDeliveryCharge { get; set; }
    public Guid? TenantId { get; set; }
}
