using System;
using System.Collections.Generic;
using MAS.FloraFire.ClientPortal.PhoneDirectories;
using Volo.Abp.Application.Dtos;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.Recipients
{
    public class RecipientDto : AuditedEntityDto<Guid>
    {
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public required LocationType LocationType { get; set; }
        public string? LocationName { get; set; }
        public string? Attention { get; set; }
        public Guid? DeliveryCodeId { get; set; }
        public required string Address1 { get; set; }
        public string? Address2 { get; set; }
        public required string City { get; set; }
        public required string ZipCode { get; set; }
        public required Guid StateProvinceId { get; set; }
        public required Guid CountryId { get; set; }
        public string? Email { get; set; }
        public NumberType? PhoneType { get; set; }
        public NumberType? NumberType { get; set; }
        public string? PhoneNumber { get; set; }
        public Guid? AddressShortCode { get; set; }
        public Guid? CustomerId { get; set; }
        public string? Latitude { get; set; }
        public string? Longitude { get; set; }
        public RecipientDeliveryDetailDto RecipientDeliveryDetailDto { get; set; }
        public List<RecipientPersonalizationDto> RecipientPersonalizationDtos { get; set; }
    }
}
