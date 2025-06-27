using System;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace MAS.FloraFire.ClientPortal.PhoneDirectories
{
    public interface IPhoneDirectoryAppService
        : ICrudAppService<
            PhoneDirectoryDto,
            Guid,
            PagedAndSortedResultRequestDto,
            CreateUpdatePhoneDirectoryDto
        >
    {
        Task<PagedResultDto<PhoneDirectoryDto>> GetFilteredListAsync(GetPhoneListDto input);
        Task<PhoneDirectoryDto?> GetByEntityIdAsync(Guid entityId);
        Task DeleteByEntityIdAsync(Guid entityId);
    }
}
