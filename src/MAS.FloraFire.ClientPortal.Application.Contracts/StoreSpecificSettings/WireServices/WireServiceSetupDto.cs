using System;
using MAS.FloraFire.ClientPortal.Common;
using Volo.Abp.Application.Dtos;

namespace MAS.FloraFire.ClientPortal.StoreSpecificSettings.WireServices;

public class WireServiceSetupDto : EntityDto<Guid>
{
    public WireService WireService { get; set; }
    public string? HeadquarterCode { get; set; }
    public string? AccountToken { get; set; }
    public string? ShopCode { get; set; }
    public string? Username { get; set; }
    public string? Password { get; set; }
    public string? CrossRefShopCode { get; set; }
    public string? FloristAuthShopCode { get; set; }
    public string? MemberCode { get; set; }
    public string? InterfaceId { get; set; }
    public bool? AutoForward { get; set; }
    public bool? ConfirmationReq { get; set; }
    public Guid StoreId { get; set; }
}
