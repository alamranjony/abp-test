using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using MAS.FloraFire.ClientPortal.Defaults;
using MAS.FloraFire.ClientPortal.EntityFrameworkCore;
using MAS.FloraFire.ClientPortal.IRepositories;
using MAS.FloraFire.ClientPortal.Middlewares;
using MAS.FloraFire.ClientPortal.MultiTenancy;
using MAS.FloraFire.ClientPortal.Orders;
using MAS.FloraFire.ClientPortal.Repositories;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.OpenApi.Models;
using OpenIddict.Server.AspNetCore;
using OpenIddict.Validation.AspNetCore;
using Volo.Abp;
using Volo.Abp.Account;
using Volo.Abp.Account.Web;
using Volo.Abp.AspNetCore.MultiTenancy;
using Volo.Abp.AspNetCore.Mvc;
using Volo.Abp.AspNetCore.Mvc.UI.Bundling;
using Volo.Abp.AspNetCore.Mvc.UI.Theme.LeptonXLite;
using Volo.Abp.AspNetCore.Mvc.UI.Theme.LeptonXLite.Bundling;
using Volo.Abp.AspNetCore.Mvc.UI.Theme.Shared;
using Volo.Abp.AspNetCore.Serilog;
using Volo.Abp.Autofac;
using Volo.Abp.Modularity;
using Volo.Abp.MultiTenancy;
using Volo.Abp.OpenIddict;
using Volo.Abp.OpenIddict.WildcardDomains;
using Volo.Abp.Security.Claims;
using Volo.Abp.Studio.Client.AspNetCore;
using Volo.Abp.Swashbuckle;
using Volo.Abp.UI.Navigation.Urls;
using Volo.Abp.VirtualFileSystem;

namespace MAS.FloraFire.ClientPortal;

[DependsOn(
    typeof(ClientPortalHttpApiModule),
    typeof(AbpStudioClientAspNetCoreModule),
    typeof(AbpAspNetCoreMvcUiLeptonXLiteThemeModule),
    typeof(AbpAutofacModule),
    typeof(AbpAspNetCoreMultiTenancyModule),
    typeof(ClientPortalApplicationModule),
    typeof(ClientPortalEntityFrameworkCoreModule),
    typeof(AbpAccountWebOpenIddictModule),
    typeof(AbpSwashbuckleModule),
    typeof(AbpAspNetCoreSerilogModule)
)]
public class ClientPortalHttpApiHostModule : AbpModule
{
    private X509Certificate2 GetCertificate(
        IWebHostEnvironment hostingEnv,
        IConfiguration configuration,
        string fileName,
        string subjectName,
        X509KeyUsageFlags usageFlags
    )
    {
        var passPhrase = configuration[CertificateDefaults.CertificatePassPhrase];
        var file = Path.Combine(hostingEnv.ContentRootPath, fileName);

        if (File.Exists(file))
        {
            var creationTime = File.GetCreationTime(file);
            var validDuration = configuration.GetValue<int>(
                CertificateDefaults.CertificateValidDuration
            );

            if ((DateTime.UtcNow - creationTime).TotalDays <= validDuration)
            {
                return new X509Certificate2(file, passPhrase, X509KeyStorageFlags.MachineKeySet);
            }

            File.Delete(file);
        }

        using var rsa = RSA.Create(2048);
        var subject = new X500DistinguishedName(subjectName);
        var request = new CertificateRequest(
            subject,
            rsa,
            HashAlgorithmName.SHA256,
            RSASignaturePadding.Pkcs1
        );
        request.CertificateExtensions.Add(new X509KeyUsageExtension(usageFlags, critical: true));

        var certificate = request.CreateSelfSigned(
            DateTimeOffset.UtcNow,
            DateTimeOffset.UtcNow.AddYears(2)
        );
        File.WriteAllBytes(file, certificate.Export(X509ContentType.Pfx, passPhrase));

        return new X509Certificate2(file, passPhrase, X509KeyStorageFlags.MachineKeySet);
    }

    private X509Certificate2 GetSigningCertificate(
        IWebHostEnvironment hostingEnv,
        IConfiguration configuration
    )
    {
        return GetCertificate(
            hostingEnv,
            configuration,
            CertificateDefaults.CertificateSigningFileName,
            CertificateDefaults.CertificateSigning,
            X509KeyUsageFlags.DigitalSignature
        );
    }

    private X509Certificate2 GetEncryptionCertificate(
        IWebHostEnvironment hostingEnv,
        IConfiguration configuration
    )
    {
        return GetCertificate(
            hostingEnv,
            configuration,
            CertificateDefaults.CertificateEncryptionFileName,
            CertificateDefaults.CertificateEncryption,
            X509KeyUsageFlags.KeyEncipherment
        );
    }

    public override void PreConfigureServices(ServiceConfigurationContext context)
    {
        var hostingEnvironment = context.Services.GetHostingEnvironment();
        var configuration = context.Services.GetConfiguration();

        PreConfigure<OpenIddictBuilder>(builder =>
        {
            builder.AddValidation(options =>
            {
                options.AddAudiences("ClientPortal");
                options.UseLocalServer();
                options.UseAspNetCore();
            });

            builder.AddServer(options =>
            {
                options.UseAspNetCore().DisableTransportSecurityRequirement();
            });
        });

        PreConfigure<AbpOpenIddictWildcardDomainOptions>(options =>
        {
            options.EnableWildcardDomainSupport = true;
            options.WildcardDomainsFormat.Add(
                configuration.GetValue<string>("SubDomainFormats:WildcardDomainsFormat") ?? ""
            );
        });

        if (hostingEnvironment.IsDevelopment())
        {
            return;
        }

        PreConfigure<AbpOpenIddictAspNetCoreOptions>(options =>
        {
            options.AddDevelopmentEncryptionAndSigningCertificate = false;
        });

        PreConfigure<OpenIddictServerBuilder>(builder =>
        {
            // In production, it is recommended to use two RSA certificates,
            // one for encryption, one for signing.
            builder.AddEncryptionCertificate(
                GetEncryptionCertificate(hostingEnvironment, context.Services.GetConfiguration())
            );
            builder.AddSigningCertificate(
                GetSigningCertificate(hostingEnvironment, context.Services.GetConfiguration())
            );
        });
    }

    public override void ConfigureServices(ServiceConfigurationContext context)
    {
        var configuration = context.Services.GetConfiguration();

        Configure<AbpTenantResolveOptions>(options =>
        {
            options.AddDomainTenantResolver(
                configuration.GetValue<string>("SubDomainFormats:DomainTenantResolver") ?? ""
            );
        });

        if (!configuration.GetValue<bool>("App:DisablePII"))
        {
            Microsoft.IdentityModel.Logging.IdentityModelEventSource.ShowPII = true;
        }

        if (!configuration.GetValue<bool>("AuthServer:RequireHttpsMetadata"))
        {
            Configure<OpenIddictServerAspNetCoreOptions>(options =>
            {
                options.DisableTransportSecurityRequirement = true;
            });
        }

        ConfigureAuthentication(context);
        ConfigureUrls(configuration);
        ConfigureBundles();
        ConfigureConventionalControllers();
        ConfigureSwagger(context, configuration);
        ConfigureVirtualFileSystem(context);
        ConfigureCors(context, configuration);

        context.Services.AddScoped<IReportRepository, ReportRepository>();
        context.Services.AddScoped<IShopBatchRepository, ShopBatchRepository>();
        context.Services.AddScoped<ICheckoutBoxRepository, CheckoutBoxRepository>();
        context.Services.AddScoped<IOrderSearchRepository, OrderSearchRepository>();

        context.Services.Configure<KestrelServerOptions>(options =>
        {
            options.Limits.MaxRequestBodySize = 500000000;
        });

        context.Services.Configure<FormOptions>(options =>
        {
            options.MultipartBodyLengthLimit = 500000000;
        });

        Configure<IdentityOptions>(options =>
        {
            options.User.RequireUniqueEmail = false;
        });
    }

    private X509Certificate2 GetSigningCertificate(IWebHostEnvironment hostingEnv)
    {
        var fileName = "authserver.pfx";
        var passPhrase = "8ZOubVnJDnz4CxQp";
        var file = Path.Combine(hostingEnv.ContentRootPath, fileName);

        if (!File.Exists(file))
        {
            throw new FileNotFoundException($"Signing Certificate couldn't found: {file}");
        }

        return new X509Certificate2(file, passPhrase);
    }

    private void ConfigureAuthentication(ServiceConfigurationContext context)
    {
        context.Services.ForwardIdentityAuthenticationForBearer(
            OpenIddictValidationAspNetCoreDefaults.AuthenticationScheme
        );
        context.Services.Configure<AbpClaimsPrincipalFactoryOptions>(options =>
        {
            options.IsDynamicClaimsEnabled = true;
        });
    }

    private void ConfigureUrls(IConfiguration configuration)
    {
        Configure<AppUrlOptions>(options =>
        {
            options.Applications["MVC"].RootUrl = configuration["App:SelfUrl"];
            options.Applications["Angular"].RootUrl = configuration["App:AngularUrl"];
            options.Applications["Angular"].Urls[AccountUrlNames.PasswordReset] = "forget-password";
            options.RedirectAllowedUrls.AddRange(
                configuration["App:RedirectAllowedUrls"]?.Split(',') ?? Array.Empty<string>()
            );
        });
    }

    private void ConfigureBundles()
    {
        Configure<AbpBundlingOptions>(options =>
        {
            options.StyleBundles.Configure(
                LeptonXLiteThemeBundles.Styles.Global,
                bundle =>
                {
                    bundle.AddFiles("/global-styles.css");
                }
            );
        });
    }

    private void ConfigureVirtualFileSystem(ServiceConfigurationContext context)
    {
        var hostingEnvironment = context.Services.GetHostingEnvironment();

        if (hostingEnvironment.IsDevelopment())
        {
            Configure<AbpVirtualFileSystemOptions>(options =>
            {
                options.FileSets.ReplaceEmbeddedByPhysical<ClientPortalDomainSharedModule>(
                    Path.Combine(
                        hostingEnvironment.ContentRootPath,
                        $"..{Path.DirectorySeparatorChar}MAS.FloraFire.ClientPortal.Domain.Shared"
                    )
                );
                options.FileSets.ReplaceEmbeddedByPhysical<ClientPortalDomainModule>(
                    Path.Combine(
                        hostingEnvironment.ContentRootPath,
                        $"..{Path.DirectorySeparatorChar}MAS.FloraFire.ClientPortal.Domain"
                    )
                );
                options.FileSets.ReplaceEmbeddedByPhysical<ClientPortalApplicationContractsModule>(
                    Path.Combine(
                        hostingEnvironment.ContentRootPath,
                        $"..{Path.DirectorySeparatorChar}MAS.FloraFire.ClientPortal.Application.Contracts"
                    )
                );
                options.FileSets.ReplaceEmbeddedByPhysical<ClientPortalApplicationModule>(
                    Path.Combine(
                        hostingEnvironment.ContentRootPath,
                        $"..{Path.DirectorySeparatorChar}MAS.FloraFire.ClientPortal.Application"
                    )
                );
            });
        }
    }

    private void ConfigureConventionalControllers()
    {
        Configure<AbpAspNetCoreMvcOptions>(options =>
        {
            options.ConventionalControllers.Create(typeof(ClientPortalApplicationModule).Assembly);
        });
    }

    private static void ConfigureSwagger(
        ServiceConfigurationContext context,
        IConfiguration configuration
    )
    {
        context.Services.AddAbpSwaggerGenWithOAuth(
            configuration["AuthServer:Authority"]!,
            new Dictionary<string, string> { { "ClientPortal", "ClientPortal API" } },
            options =>
            {
                options.SwaggerDoc(
                    "v1",
                    new OpenApiInfo { Title = "ClientPortal API", Version = "v1" }
                );
                options.DocInclusionPredicate((docName, description) => true);
                options.CustomSchemaIds(type => type.FullName);
            }
        );
    }

    private void ConfigureCors(ServiceConfigurationContext context, IConfiguration configuration)
    {
        context.Services.AddCors(options =>
        {
            options.AddDefaultPolicy(builder =>
            {
                builder
                    .WithOrigins(
                        configuration["App:CorsOrigins"]
                            ?.Split(",", StringSplitOptions.RemoveEmptyEntries)
                            .Select(o => o.Trim().RemovePostFix("/"))
                            .ToArray() ?? Array.Empty<string>()
                    )
                    .WithAbpExposedHeaders()
                    .SetIsOriginAllowedToAllowWildcardSubdomains()
                    .AllowAnyHeader()
                    .AllowAnyMethod()
                    .AllowCredentials();
            });
        });
    }

    public override void OnApplicationInitialization(ApplicationInitializationContext context)
    {
        var app = context.GetApplicationBuilder();
        var env = context.GetEnvironment();

        if (env.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
        }

        app.UseAbpRequestLocalization();

        if (!env.IsDevelopment())
        {
            app.UseErrorPage();
        }

        app.UseAbpSecurityHeaders();
        app.UseStaticFiles();
        app.UseAbpStudioLink();
        app.UseRouting();
        app.UseCors();
        app.UseAuthentication();
        app.UseAbpOpenIddictValidation();

        if (MultiTenancyConsts.IsEnabled)
        {
            app.UseMultiTenancy();
        }

        app.UseMiddleware<SessionValidationMiddleware>();
        app.UseMiddleware<LogDataSinkMiddleware>();

        app.UseUnitOfWork();
        app.UseDynamicClaims();
        app.UseAuthorization();

        app.UseSwagger();
        app.UseAbpSwaggerUI(options =>
        {
            options.SwaggerEndpoint("/swagger/v1/swagger.json", "ClientPortal API");

            var configuration = context.ServiceProvider.GetRequiredService<IConfiguration>();
            options.OAuthClientId(configuration["AuthServer:SwaggerClientId"]);
        });
        app.UseAuditing();
        app.UseAbpSerilogEnrichers();
        app.UseConfiguredEndpoints();
    }
}
