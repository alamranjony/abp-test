using System;
using MAS.FloraFire.ClientPortal.Common;
using MAS.FloraFire.ClientPortal.Stores;
using Volo.Abp.Domain.Entities;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.Settings.StoreSpecificSettings;

public class WireServiceSetup : BasicAggregateRoot<Guid>, IMultiTenant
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
    public Guid? TenantId { get; set; }
    public Guid StoreId { get; set; }
    public Store Store { get; set; } = null!;
}
