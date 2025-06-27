using System;
using MAS.FloraFire.ClientPortal.Defaults;
using Volo.Abp.Data;
using Volo.Abp.Identity;

namespace MAS.FloraFire.ClientPortal.Identity
{
    public static class IdentityRoleExtensions
    {
        public static void SetMASRole(this IdentityRole role, bool isMASRole)
        {
            role.SetProperty(IdentityExtensionDefaults.IsMASRole, isMASRole);
        }

        public static bool GetMASRole(this IdentityRole role)
        {
            return role.GetProperty<bool>(IdentityExtensionDefaults.IsMASRole);
        }

        public static Guid? GetHostMASRoleId(this IdentityRole role)
        {
            return role.GetProperty<Guid?>(IdentityExtensionDefaults.HostMASRoleId);
        }

        public static void SetHostMASRoleId(this IdentityRole role, Guid hostMASRoleId)
        {
            role.SetProperty(IdentityExtensionDefaults.HostMASRoleId, hostMASRoleId);
        }
    }
}
