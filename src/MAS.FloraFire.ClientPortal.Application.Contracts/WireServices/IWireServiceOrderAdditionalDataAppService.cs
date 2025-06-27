using System;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace MAS.FloraFire.ClientPortal.WireServices;

public interface IWireServiceOrderAdditionalDataAppService
    : ICrudAppService<
        WireServiceOrderAdditionalDataDto,
        Guid,
        PagedResultRequestDto,
        CreateUpdateWireServiceOrderAdditionalDataDto
    >
{
    Task<WireServiceOrderAdditionalDataDto?> GetWireServiceAdditionalDataBySubOrderIdAsync(Guid id);
}
