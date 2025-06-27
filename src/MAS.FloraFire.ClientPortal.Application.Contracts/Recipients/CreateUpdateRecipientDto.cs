using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using MAS.FloraFire.ClientPortal.PhoneDirectories;

namespace MAS.FloraFire.ClientPortal.Recipients;

public class CreateUpdateRecipientDto
{
    [StringLength(500)]
    public required string FirstName { get; set; }
    [StringLength(500)]
    public required string LastName { get; set; }
    public required LocationType LocationType { get; set; }
    [StringLength(500)]
    public string? Attention { get; set; }
    public Guid? DeliveryCodeId { get; set; }
    [Required]
    [StringLength(500)]
    public required string Address1 { get; set; }
    [StringLength(500)]
    public string? Address2 { get; set; }
    [StringLength(100)]
    public required string City { get; set; }
    [StringLength(50)]
    public required string ZipCode { get; set; }
    public required Guid StateProvinceId { get; set; }
    public required Guid CountryId { get; set; }
    public string? Email { get; set; }
    public NumberType? NumberType { get; set; }
    public string? PhoneNumber { get; set; }
    public Guid? AddressShortCode { get; set; }
    public Guid? CustomerId { get; set; }
    public Guid? SubOrderId { get; set; }
    public string? Latitude { get; set; }
    public string? Longitude { get; set; }
    public CreateUpdateRecipientDeliveryDetailDto? CreateUpdateRecipientDeliveryDetailDto { get; set; }
    public List<CreateUpdateRecipientPersonalizationDto> CreateUpdateRecipientPersonalizationDtos { get; set; } =
        [];
}
