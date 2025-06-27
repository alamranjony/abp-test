using System;
using Volo.Abp.Domain.Entities;

namespace MAS.FloraFire.ClientPortal.Ecom
{
    public class EcomLogin : AggregateRoot<Guid>
    {
        public string AccessToken { get; set; } = string.Empty;

        public DateTime ExpireOnUtc { get; set; }

        public Guid TenantId { get; set; }
    }
}
