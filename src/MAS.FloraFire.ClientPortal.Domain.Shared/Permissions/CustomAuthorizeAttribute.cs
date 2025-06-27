using System.Collections.Generic;
using Microsoft.AspNetCore.Authorization;
using Volo.Abp.Authorization;

namespace MAS.FloraFire.ClientPortal.Permissions;

public class CustomAuthorizeAttribute : AuthorizeAttribute, IAuthorizationRequirementData
{
    public string[] Permissions { get; set; }

    public CustomAuthorizeAttribute(params string[] permissions)
    {
        Permissions = permissions;
    }

    public IEnumerable<IAuthorizationRequirement> GetRequirements()
    {
        yield return new PermissionsRequirement(Permissions, requiresAll: false);
    }
}
