using System;
using MAS.FloraFire.ClientPortal.Defaults;
using MAS.FloraFire.ClientPortal.FileService;
using MAS.FloraFire.ClientPortal.TenantEmailSettings;
using MAS.FloraFire.ClientPortal.TwilioSmsSettings;
using MAS.FloraFire.ClientPortal.WireServices.MasDirect;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Quartz;
using Quartz.Simpl;
using Volo.Abp.Account;
using Volo.Abp.AutoMapper;
using Volo.Abp.BackgroundWorkers.Quartz;
using Volo.Abp.BlobStoring;
using Volo.Abp.BlobStoring.Azure;
using Volo.Abp.Domain.Entities.Events.Distributed;
using Volo.Abp.Emailing;
using Volo.Abp.FeatureManagement;
using Volo.Abp.Identity;
using Volo.Abp.Imaging;
using Volo.Abp.Modularity;
using Volo.Abp.PermissionManagement;
using Volo.Abp.Quartz;
using Volo.Abp.SettingManagement;
using Volo.Abp.Sms;
using Volo.Abp.TenantManagement;
using Volo.Abp.Timing;

namespace MAS.FloraFire.ClientPortal;

[DependsOn(
    typeof(ClientPortalDomainModule),
    typeof(ClientPortalApplicationContractsModule),
    typeof(AbpPermissionManagementApplicationModule),
    typeof(AbpFeatureManagementApplicationModule),
    typeof(AbpIdentityApplicationModule),
    typeof(AbpAccountApplicationModule),
    typeof(AbpTenantManagementApplicationModule),
    typeof(AbpSettingManagementApplicationModule),
    typeof(AbpSmsModule),
    typeof(AbpBackgroundWorkersQuartzModule),
    typeof(AbpBlobStoringAzureModule),
    typeof(AbpImagingAbstractionsModule)
)]
public class ClientPortalApplicationModule : AbpModule
{
    public override void PreConfigureServices(ServiceConfigurationContext context)
    {
        var configuration = context.Services.GetConfiguration();

        PreConfigure<AbpQuartzOptions>(options =>
        {
            options.Configurator = configure =>
            {
                configure.UsePersistentStore(storeOptions =>
                {
                    storeOptions.UseProperties = true;
                    storeOptions.UseSerializer<JsonObjectSerializer>();
                    storeOptions.UseSqlServer(configuration.GetConnectionString("Default")!);
                    storeOptions.UseClustering(c =>
                    {
                        c.CheckinMisfireThreshold = TimeSpan.FromSeconds(
                            SchedulerDefaults.CheckInMisfireThreshold
                        );
                        c.CheckinInterval = TimeSpan.FromSeconds(SchedulerDefaults.CheckInInterval);
                    });
                });
            };
        });
    }

    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        var configuration = context.Services.GetConfiguration();

        Configure<AbpAutoMapperOptions>(options =>
        {
            options.AddMaps<ClientPortalApplicationModule>();
        });

        Configure<AbpClockOptions>(options =>
        {
            options.Kind = DateTimeKind.Utc;
        });

        Configure<AbpDistributedEntityEventOptions>(options =>
        {
            options.AutoEventSelectors.AddAll();
        });

        context.Services.AddHttpClient();
        context.Services.Replace(ServiceDescriptor.Transient<IEmailSender, SendGridEmailSender>());
        context.Services.Replace(ServiceDescriptor.Transient<ISmsSender, TwilioSmsSender>());
        context.Services.Replace(
            ServiceDescriptor.Transient<IFileService, AzureBlobStorageService>()
        );
        context.Services.Replace(
            ServiceDescriptor.Transient<
                ITenantEmailSettingsAppService,
                TenantEmailSettingAppService
            >()
        );
        context.Services.Replace(
            ServiceDescriptor.Transient<IMasDirectAppService, MasDirectApiService>()
        );

        Configure<AbpBlobStoringOptions>(options =>
        {
            options.Containers.ConfigureDefault(container =>
            {
                container.UseAzure(azure =>
                {
                    azure.ConnectionString = configuration["AzureBlobStorage:ConnectionString"]!;
                    azure.ContainerName = configuration["AzureBlobStorage:ContainerName"];
                    azure.CreateContainerIfNotExists = true;
                });
            });
        });
    }
}
