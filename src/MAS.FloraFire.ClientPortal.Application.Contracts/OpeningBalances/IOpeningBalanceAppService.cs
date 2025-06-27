using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace MAS.FloraFire.ClientPortal.OpeningBalances;

public interface IOpeningBalanceAppService : IApplicationService
{
    Task CreateAsync(CreateUpdateOpeningBalanceDto input);
    Task<OpeningBalanceDto?> GetTodayOpeningBalanceAsync();
    Task UpdateAsync(CreateUpdateOpeningBalanceDto input);
}
