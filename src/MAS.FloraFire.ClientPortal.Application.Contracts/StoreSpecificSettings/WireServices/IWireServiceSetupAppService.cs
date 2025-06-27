using System.Collections.Generic;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Common;
using Volo.Abp.Application.Services;

namespace MAS.FloraFire.ClientPortal.StoreSpecificSettings.WireServices;

public interface IWireServiceSetupAppService : IApplicationService
{
    Task<WireServiceSetupDto> SaveWireServiceSetupDtoAsync(
        CreateUpdateWireServiceSetupDto input,
        bool applyForAllStore
    );
    Task<WireServiceSetupDto> GetWireServiceSetupDtoAsync(WireService wireService);
    Task<List<WireServiceSetupDto>> GetWireServiceSetupDtosByWireServiceAsync(
        WireService wireService
    );
}
