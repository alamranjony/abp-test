using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.IdentitySessions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using OpenIddict.Abstractions;
using Volo.Abp.MultiTenancy;
using Volo.Abp.Security.Claims;
using Volo.Abp.Users;

namespace MAS.FloraFire.ClientPortal.Middlewares;

public class SessionValidationMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ICurrentUser _currentUser;
    private readonly ICurrentTenant _currentTenant;
    private readonly IServiceScopeFactory _serviceScopeFactory;

    public SessionValidationMiddleware(
        RequestDelegate next,
        ICurrentUser currentUser,
        ICurrentTenant currentTenant,
        IServiceScopeFactory serviceScopeFactory
    )
    {
        _next = next;
        _currentUser = currentUser;
        _currentTenant = currentTenant;
        _serviceScopeFactory = serviceScopeFactory;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        if (context.User.Identity!.IsAuthenticated && _currentUser.Id is not null)
        {
            using (var scope = _serviceScopeFactory.CreateScope())
            {
                var identitySessionManager =
                    scope.ServiceProvider.GetRequiredService<IIdentitySessionManager>();

                using (_currentTenant.Change(_currentTenant.Id))
                {
                    var sessionId = context.User.GetClaim(AbpClaimTypes.SessionId);
                    if (sessionId is not null)
                    {
                        var session = await identitySessionManager.GetIdentitySessionAsync(
                            _currentUser.Id.Value
                        );

                        if (session is null || session.SessionId != sessionId)
                        {
                            await identitySessionManager.ResetUserSessionAsync(
                                _currentUser.Id.Value
                            );
                            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                            await context.Response.WriteAsync(
                                "Session expired. Returning 401 Unauthorized."
                            );
                            return;
                        }
                    }
                }
            }
        }
        await _next(context);
    }
}
