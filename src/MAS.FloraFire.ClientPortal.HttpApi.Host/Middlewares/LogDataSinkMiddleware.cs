using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Services;
using Microsoft.AspNetCore.Http;
using Serilog.Context;
using Volo.Abp.MultiTenancy;
using Volo.Abp.Users;

namespace MAS.FloraFire.ClientPortal.Middlewares;

public class LogDataSinkMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ICurrentUser _currentUser;
    private readonly IStoreContextService _storeContextService;
    private readonly ICurrentTenant _currentTenant;

    public LogDataSinkMiddleware(
        RequestDelegate next,
        ICurrentUser currentUser,
        IStoreContextService storeContextService,
        ICurrentTenant currentTenant
    )
    {
        _next = next;
        _currentUser = currentUser;
        _storeContextService = storeContextService;
        _currentTenant = currentTenant;
    }

    public async Task Invoke(HttpContext context)
    {
        var ipAddress = context.Connection.RemoteIpAddress?.ToString();
        var pageUrl = context.Request.Path.Value;
        var referredUrl = context.Request.Headers.Referer.ToString();
        var currentStore = await _storeContextService.GetCurrentStoreAsync();

        using (LogContext.PushProperty("IpAddress", ipAddress))
        using (LogContext.PushProperty("PageUrl", pageUrl))
        using (LogContext.PushProperty("ReferredUrl", referredUrl))
        using (LogContext.PushProperty("Username", _currentUser.UserName))
        using (LogContext.PushProperty("StoreName", currentStore?.StoreName))
        using (LogContext.PushProperty("TenantName", _currentTenant.Name))
        {
            await _next(context);
        }
    }
}
