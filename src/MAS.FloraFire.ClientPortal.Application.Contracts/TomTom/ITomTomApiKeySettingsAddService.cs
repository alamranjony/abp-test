using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace MAS.FloraFire.ClientPortal.TomTom;

public interface ITomTomApiKeySettingsAddService : IApplicationService
{
    Task<TomTomApiKeySettingsDto> GetTomTomApiKeyAsync();
}
