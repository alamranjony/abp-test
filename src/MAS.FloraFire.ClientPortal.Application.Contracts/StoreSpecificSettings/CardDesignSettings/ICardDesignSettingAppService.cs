using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace MAS.FloraFire.ClientPortal.StoreSpecificSettings.CardDesignSettings;

public interface ICardDesignSettingAppService : IApplicationService
{
    Task<CardDesignSettingDto> GetCardDesignSettingAsync();
    Task<CardDesignSettingDto> SaveCardDesignSettingAsync(CreateUpdateCardDesignSettingDto input);
}
