using MAS.FloraFire.ClientPortal.Common;

namespace MAS.FloraFire.ClientPortal.StoreSpecificSettings.WireServices;

public class CreateUpdateWireServiceSetupDto
{
    public required WireService WireService { get; set; }
    public string? HeadquarterCode { get; set; }
    public string? AccountToken { get; set; }
    public string? ShopCode { get; set; }
    public required string Username { get; set; }
    public required string Password { get; set; }
    public required string CrossRefShopCode { get; set; }
    public string? FloristAuthShopCode { get; set; }
    public string? MemberCode { get; set; }
    public string? InterfaceId { get; set; }
    public bool? AutoForward { get; set; }
    public bool? ConfirmationReq { get; set; }
}