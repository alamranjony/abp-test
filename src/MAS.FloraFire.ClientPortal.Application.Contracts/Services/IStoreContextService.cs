using System;
using System.Security.Claims;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Stores;

namespace MAS.FloraFire.ClientPortal.Services;

public interface IStoreContextService
{
    Task SetStoreContextAsync(ClaimsPrincipal principal, string? storeCode = null);
    Task<StoreDto?> GetCurrentStoreAsync();
    Task ChangeCurrentStoreAsync(Guid storeId);
    Task<StoreDto> GetCurrentStoreOrThrowAsync();
}
