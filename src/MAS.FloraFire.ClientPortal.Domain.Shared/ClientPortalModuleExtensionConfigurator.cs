using System;
using MAS.FloraFire.ClientPortal.Defaults;
using MAS.FloraFire.ClientPortal.Localization;
using Volo.Abp.Localization;
using Volo.Abp.ObjectExtending;
using Volo.Abp.Threading;

namespace MAS.FloraFire.ClientPortal;

public static class ClientPortalModuleExtensionConfigurator
{
    private static readonly OneTimeRunner OneTimeRunner = new OneTimeRunner();

    public static void Configure()
    {
        OneTimeRunner.Run(() =>
        {
            ConfigureExistingProperties();
            ConfigureExtraProperties();
        });
    }

    private static void ConfigureExistingProperties()
    {
        /* You can change max lengths for properties of the
         * entities defined in the modules used by your application.
         *
         * Example: Change user and role name max lengths

           AbpUserConsts.MaxNameLength = 99;
           IdentityRoleConsts.MaxNameLength = 99;

         * Notice: It is not suggested to change property lengths
         * unless you really need it. Go with the standard values wherever possible.
         *
         * If you are using EF Core, you will need to run the add-migration command after your changes.
         */
    }

    private static void ConfigureExtraProperties()
    {
        ObjectExtensionManager
            .Instance.Modules()
            .ConfigureIdentity(identity =>
            {
                identity.ConfigureRole(role =>
                {
                    role.AddOrUpdateProperty<bool>(
                        IdentityExtensionDefaults.IsMASRole,
                        property =>
                        {
                            property.DisplayName = LocalizableString.Create<ClientPortalResource>(
                                "UserIsMASRole"
                            );
                            property.DefaultValue = false;
                            property.UI.OnTable.IsVisible = false;
                        }
                    );

                    role.AddOrUpdateProperty<Guid?>(
                        IdentityExtensionDefaults.HostMASRoleId,
                        property =>
                        {
                            property.DefaultValue = null;
                            property.UI.OnTable.IsVisible = false;
                        }
                    );
                });

                // identity user
                identity.ConfigureUser(user =>
                {
                    user.AddOrUpdateProperty<bool>(
                        IdentityExtensionDefaults.IsPrimaryUser,
                        property =>
                        {
                            property.DefaultValue = false;
                            property.IsAvailableToClients = false;
                        }
                    );
                });

            });

          //https://docs.abp.io/en/abp/latest/Module-Entity-Extensions
    }
}
