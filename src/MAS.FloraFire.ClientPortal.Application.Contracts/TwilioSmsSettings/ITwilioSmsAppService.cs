using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace MAS.FloraFire.ClientPortal.TwilioSmsSettings
{
    public interface ITwilioSmsAppService : IApplicationService
    {
        Task SendSmsAsync(TwilioSmsDto input);
    }
}
