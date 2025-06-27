using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace MAS.FloraFire.ClientPortal.StoreSpecificSettings.CreditCardSetups;

public interface ICreditCardSetupAppService : IApplicationService
{
    Task<CreditCardSetupDto> SaveCreditCardSetupAsync(CreateUpdateCreditCardSetupDto input);

    Task<CreditCardSetupDto> GetCreditCardSetupAsync();
}
