using System.Collections.Generic;
using MAS.FloraFire.ClientPortal.Settings;

namespace MAS.FloraFire.ClientPortal.Ecom;

public class AccountSettingResponseDto
{
    public required string ClientId { get; set; }
    public required string ClientName { get; set; }
    public required string Address { get; set; }
    public string? AddressCont { get; set; }
    public required string TwoLetterCountryCode { get; set; }
    public required string StateProvinceAbbreviation { get; set; }
    public required string City { get; set; }
    public required string ZipCode { get; set; }
    public required string Phone { get; set; }
    public string? AdditionalPhone { get; set; }
    public required string Email { get; set; }
    public string? AdditionalEmail { get; set; }
    public ClientStatus ClientStatus { get; set; }
    public int CurrentPackageId { get; set; }
    public int RemainingTrialDay { get; set; }
    public int UserLicenseCount { get; set; }
    public int TotalLicenseCount { get; set; }
    public IEnumerable<SubscriptionPackageDto> Packages { get; set; } = [];
    public Dictionary<
        int,
        IEnumerable<PackageUserLicenseFeeMapDto>
    > PackageUserLicenseFeeMaps { get; set; } = [];
}
