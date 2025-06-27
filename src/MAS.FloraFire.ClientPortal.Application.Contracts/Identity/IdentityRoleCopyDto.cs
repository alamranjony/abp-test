using Volo.Abp.Identity;

namespace MAS.FloraFire.ClientPortal.Identity
{
    public class IdentityRoleCopyDto : IdentityRoleCreateDto
    {
        public string ProviderKey { get; set; } = string.Empty;
    }
}
