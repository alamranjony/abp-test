using System;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace MAS.FloraFire.ClientPortal.Values;

public interface IValueTypeAppService
    : ICrudAppService<
        ValueTypeDto,
        Guid,
        ValuePagedAndSortedResultRequestDto,
        CreateUpdateValueTypeDto
    >
{
    Task<ListResultDto<ValueTypeLookupDto>> GetValueTypeLookupAsync();
    Task<ValueTypeValueListMappingDto> GetValueTypeValueListMappingAsync();
}
