using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace MAS.FloraFire.ClientPortal.AccountSettings
{
    public interface IAccountSettingAppService : IApplicationService
    {
        Task SaveAccountSettingAsync(CreateUpdateAccountSettingDto input);
        Task<AccountSettingDto> GetAccountSettingAsync();
    }
}
