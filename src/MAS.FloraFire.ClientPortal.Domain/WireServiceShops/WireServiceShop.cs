using System;
using MAS.FloraFire.ClientPortal.Common;
using Volo.Abp;
using Volo.Abp.Domain.Entities;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.WireServiceShops
{
    public class WireServiceShop : AggregateRoot<Guid>, IMultiTenant, ISoftDelete
    {
        public string? Account { get; set; }
        public string? HeadquarterCode { get; set; }
        public string? UserId { get; set; }
        public string? Password { get; set; }
        public string? MemberCode { get; set; }
        public string? InterfaceId { get; set; }
        public string? ApiUrl { get; set; }
        public string? CrossRefShopCode { get; set; }
        public string? FloristAuthShopCode { get; set; }
        public WireService WireServiceId { get; set; }
        public bool? IsAutoForward { get; set; }
        public bool? IsConfirmReqd { get; set; }
        public bool? IsDefault { get; set; }
        public Guid? TenantId { get; set; }
        public bool IsDeleted { get; set; }
    }
}
