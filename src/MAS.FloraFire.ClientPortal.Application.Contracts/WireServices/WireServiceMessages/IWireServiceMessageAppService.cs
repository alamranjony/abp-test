using System;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace MAS.FloraFire.ClientPortal.WireServices.WireServiceMessages;

public interface IWireServiceMessageAppService
    : ICrudAppService<
        WireServiceMessageDto,
        Guid,
        FilterPagedAndSortedWireServiceMessageResultRequestDto,
        CreateUpdateWireServiceMessageDto
    >
{
    Task<string?> GetWireServiceRejectMessageAsync(Guid orderId);
}
