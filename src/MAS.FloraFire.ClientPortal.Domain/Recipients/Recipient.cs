using System;
using MAS.FloraFire.ClientPortal.PhoneDirectories;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.Recipients
{
    public class Recipient : AuditedAggregateRoot<Guid>, IMultiTenant
    {
        public Guid? TenantId { get; set; }
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public required LocationType LocationType { get; set; }
        public string? Attention { get; set; }
        public Guid? DeliveryCodeId { get; set; }
        public required string Address1 { get; set; }
        public string? Address2 { get; set; }
        public required string City { get; set; }
        public required string ZipCode { get; set; }
        public required Guid StateProvinceId { get; set; }
        public required Guid CountryId { get; set; }
        public string? Email { get; set; }
        public NumberType? NumberType { get; set; }
        public string? PhoneNumber { get; set; }
        public Guid? AddressShortCode { get; set; }
        public Guid? CustomerId { get; set; }
        public string? Latitude { get; set; }
        public string? Longitude { get; set; }
    }
}
