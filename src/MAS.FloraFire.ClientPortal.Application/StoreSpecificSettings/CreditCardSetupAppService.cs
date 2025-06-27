using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.CreditCardSettings;
using MAS.FloraFire.ClientPortal.Localization;
using MAS.FloraFire.ClientPortal.Logs;
using MAS.FloraFire.ClientPortal.Permissions;
using MAS.FloraFire.ClientPortal.Services;
using MAS.FloraFire.ClientPortal.Settings.StoreSpecificSettings;
using MAS.FloraFire.ClientPortal.Stores;
using MAS.FloraFire.ClientPortal.StoreSpecificSettings.CreditCardSetups;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Localization;
using Volo.Abp;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Security.Encryption;

namespace MAS.FloraFire.ClientPortal.StoreSpecificSettings;

public class CreditCardSetupAppService(
    IRepository<CreditCardSetup> creditCardSetupRepository,
    IStringLocalizer<ClientPortalResource> stringLocalizer,
    IStoreContextService storeContextService,
    IAuditLogAppService auditLogAppService,
    IStringEncryptionService stringEncryptionService,
    ICreditCardSettingAppService creditCardSettingAppService
) : ApplicationService, ICreditCardSetupAppService
{
    [Authorize(ClientPortalPermissions.StoreSpecificCreditCardSetups.Default)]
    public async Task<CreditCardSetupDto> GetCreditCardSetupAsync()
    {
        var currentStore =
            await storeContextService.GetCurrentStoreAsync()
            ?? throw new UserFriendlyException(stringLocalizer["Store:StoreNotFoundException"]);

        var creditCardSetup = await creditCardSetupRepository.FirstOrDefaultAsync(c =>
            c.StoreId == currentStore.Id
        );

        if (creditCardSetup is null)
        {
            var creditCardSettingDto =
                await creditCardSettingAppService.GetCreditCardSettingAsync();
            return ObjectMapper.Map<CreditCardSettingDto, CreditCardSetupDto>(creditCardSettingDto);
        }

        return MapAndDecryptCreditCardSetup(creditCardSetup);
    }

    [Authorize(ClientPortalPermissions.StoreSpecificCreditCardSetups.Default)]
    public async Task<CreditCardSetupDto> SaveCreditCardSetupAsync(
        CreateUpdateCreditCardSetupDto input
    )
    {
        var currentStore =
            await storeContextService.GetCurrentStoreAsync()
            ?? throw new UserFriendlyException(stringLocalizer["Store:StoreNotFoundException"]);

        var creditCardSetup = await creditCardSetupRepository.FirstOrDefaultAsync(c =>
            c.StoreId == currentStore.Id
        );

        var auditLogMessage = string.Format(
            stringLocalizer["StoreSpecificCreditCardSetup:AuditLog"],
            currentStore.StoreName
        );

        if (creditCardSetup is null)
        {
            return await CreateAndInsertCreditCardSetupAsync(input, currentStore, auditLogMessage);
        }

        await UpdateExistingCreditCardSetupAsync(creditCardSetup, input, auditLogMessage);

        return MapAndDecryptCreditCardSetup(creditCardSetup);
    }

    private async Task<CreditCardSetupDto> CreateAndInsertCreditCardSetupAsync(
        CreateUpdateCreditCardSetupDto input,
        StoreDto currentStore,
        string auditLogMessage
    )
    {
        var creditCardEntity = ObjectMapper.Map<CreateUpdateCreditCardSetupDto, CreditCardSetup>(
            input
        );
        creditCardEntity.TenantId = CurrentTenant.Id;
        creditCardEntity.StoreId = currentStore.Id;
        creditCardEntity.PublicKey = stringEncryptionService.Encrypt(input.PublicKey)!;
        creditCardEntity.SecretKey = stringEncryptionService.Encrypt(input.SecretKey)!;

        await creditCardSetupRepository.InsertAsync(creditCardEntity);
        await auditLogAppService.InsertAuditLogAsync(
            LogTypes.AuditLogType.Settings,
            auditLogMessage
        );

        return MapAndDecryptCreditCardSetup(creditCardEntity);
    }

    private async Task UpdateExistingCreditCardSetupAsync(
        CreditCardSetup creditCardSetup,
        CreateUpdateCreditCardSetupDto input,
        string auditLogMessage
    )
    {
        creditCardSetup.PublicKey = stringEncryptionService.Encrypt(input.PublicKey)!;
        creditCardSetup.SecretKey = stringEncryptionService.Encrypt(input.SecretKey)!;
        creditCardSetup.ServiceUrl = input.ServiceUrl;
        creditCardSetup.DeveloperId = input.DeveloperId;
        creditCardSetup.VersionNumber = input.VersionNumber;

        await creditCardSetupRepository.UpdateAsync(creditCardSetup);
        await auditLogAppService.InsertAuditLogAsync(
            LogTypes.AuditLogType.Settings,
            auditLogMessage
        );
    }

    private CreditCardSetupDto MapAndDecryptCreditCardSetup(CreditCardSetup creditCardSetup)
    {
        var creditCardSetupDto = ObjectMapper.Map<CreditCardSetup, CreditCardSetupDto>(
            creditCardSetup
        );
        creditCardSetupDto.PublicKey = stringEncryptionService.Decrypt(creditCardSetup.PublicKey)!;
        creditCardSetupDto.SecretKey = stringEncryptionService.Decrypt(creditCardSetup.SecretKey)!;
        return creditCardSetupDto;
    }
}
