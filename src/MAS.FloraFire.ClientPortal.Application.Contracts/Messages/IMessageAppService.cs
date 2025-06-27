using System;
using System.Threading.Tasks;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace MAS.FloraFire.ClientPortal.Messages;

public interface IMessageAppService : IApplicationService
{
    Task<MessageDto> GetMessageDtoByIdAsync(Guid id);
    Task<MessageDeliveryDto> GetMessageDeliveryDtoByIdAsync(Guid id);
    Task<PagedResultDto<MessageDto>> GetReceivedMessagesForCurrentStoreAsync(
        FilterPagedAndSortedMessageResultRequestDto input
    );
    Task<PagedResultDto<MessageDto>> GetSentMessagesForCurrentStoreAsync(
        FilterPagedAndSortedMessageResultRequestDto input
    );
    Task DeleteMessagesAsync(Guid[] ids);
    Task SendMessageAsync(SendMessageDto messageDto);
    Task<int> GetUnreadMessagesCountAsync();
}
