using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Content;

namespace MAS.FloraFire.ClientPortal.Stores;

public interface IStoreAppService
    : ICrudAppService<StoreDto, Guid, PagedAndSortedResultRequestDto, CreateUpdateStoreDto>
{
    Task<IRemoteStreamContent> GetLogo(Guid id);
    Task UploadLogo(IRemoteStreamContent file, Guid id);
    Task<ListResultDto<StoreLookupDto>> GetStoreLookupAsync();
    Task<List<StoreLookupDto>> GetStoresForSelection();
    Task ChangeCurrentStoreAsync(Guid id);
    Task<List<StoreDto>> GetByIdsAsync(Guid[] ids);
    Task<List<StoreDto>> GetByCodesAsync(List<string> codes);
}
