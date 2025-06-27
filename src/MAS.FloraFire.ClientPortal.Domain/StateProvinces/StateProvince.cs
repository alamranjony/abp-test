using System;
using Volo.Abp.Domain.Entities;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.StateProvinces;

public partial class StateProvince : AggregateRoot<Guid>, IMultiTenant
{
    public Guid CountryId { get; set; }

    public string Name { get; set; }

    public string Abbreviation { get; set; }

    public bool Published { get; set; }

    public int DisplayOrder { get; set; }
    public Guid? TenantId { get; set; }
}
