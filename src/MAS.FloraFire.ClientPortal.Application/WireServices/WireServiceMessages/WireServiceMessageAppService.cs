using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Common;
using MAS.FloraFire.ClientPortal.Localization;
using MAS.FloraFire.ClientPortal.Orders;
using MAS.FloraFire.ClientPortal.Permissions;
using MAS.FloraFire.ClientPortal.Services;
using MAS.FloraFire.ClientPortal.Stores;
using MAS.FloraFire.ClientPortal.WireServices.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace MAS.FloraFire.ClientPortal.WireServices.WireServiceMessages;

public class WireServiceMessageAppService
    : CrudAppService<
        WireServiceMessage,
        WireServiceMessageDto,
        Guid,
        FilterPagedAndSortedWireServiceMessageResultRequestDto,
        CreateUpdateWireServiceMessageDto
    >,
        IWireServiceMessageAppService
{
    private readonly IRepository<Store> _storeRepository;
    private readonly IStoreContextService _storeContextService;
    private readonly IStringLocalizer<ClientPortalResource> _stringLocalizer;
    private readonly IRepository<Order, Guid> _orderRepository;
    private readonly IRepository<WireServiceSender, Guid> _wireServiceSenderRepository;

    public WireServiceMessageAppService(
        IRepository<WireServiceMessage, Guid> repository,
        IRepository<Store> storeRepository,
        IStoreContextService storeContextService,
        IStringLocalizer<ClientPortalResource> stringLocalizer,
        IRepository<Order, Guid> orderRepository,
        IRepository<WireServiceSender, Guid> wireServiceSenderRepository
    )
        : base(repository)
    {
        _storeRepository = storeRepository;
        _storeContextService = storeContextService;
        _stringLocalizer = stringLocalizer;
        _orderRepository = orderRepository;
        _wireServiceSenderRepository = wireServiceSenderRepository;

        GetPolicyName = ClientPortalPermissions.WireServiceMessage.Default;
        GetListPolicyName = ClientPortalPermissions.WireServiceMessage.Default;
        CreatePolicyName = ClientPortalPermissions.WireServiceMessage.CreateAndEdit;
        UpdatePolicyName = ClientPortalPermissions.WireServiceMessage.CreateAndEdit;
    }

    public override async Task<PagedResultDto<WireServiceMessageDto>> GetListAsync(
        FilterPagedAndSortedWireServiceMessageResultRequestDto input
    )
    {
        await CheckGetListPolicyAsync();

        var currentStore = await _storeContextService.GetCurrentStoreAsync();

        var query = await Repository.GetQueryableAsync();
        var filteredQuery = query.Where(e => e.StoreId == currentStore!.Id);

        if (input.WireServiceId != 0)
        {
            filteredQuery = query.Where(e => (int)e.WireService == input.WireServiceId);
        }

        if (input.FromDate.HasValue || input.ToDate.HasValue)
        {
            var fromDate = input.FromDate ?? DateTime.MinValue;
            var toDate = input.ToDate ?? DateTime.MaxValue;
            filteredQuery = filteredQuery.Where(e => e.FromDate >= fromDate && e.ToDate <= toDate);
        }

        var totalCount = await filteredQuery.CountAsync();
        var wireServiceMessages = await filteredQuery
            .OrderBy(input.Sorting ?? nameof(WireServiceMessage.CreationTime))
            .Skip(input.SkipCount)
            .Take(input.MaxResultCount)
            .ToListAsync();

        var resultDtos = ObjectMapper.Map<List<WireServiceMessage>, List<WireServiceMessageDto>>(
            wireServiceMessages
        );

        return new PagedResultDto<WireServiceMessageDto>(totalCount, resultDtos);
    }

    public override async Task<WireServiceMessageDto> CreateAsync(
        CreateUpdateWireServiceMessageDto input
    )
    {
        await CheckCreatePolicyAsync();

        if (!input.ApplyForAllStore)
        {
            var currentStore = await _storeContextService.GetCurrentStoreAsync();
            var wireServiceMessage = MapToWireServiceMessage(input, currentStore!.Id);
            await Repository.InsertAsync(wireServiceMessage);

            return ObjectMapper.Map<WireServiceMessage, WireServiceMessageDto>(wireServiceMessage);
        }

        List<WireServiceMessage> wireServiceMessages = [];
        var storeIds = await (await _storeRepository.GetQueryableAsync())
            .Select(e => e.Id)
            .ToListAsync();
        storeIds.ForEach(storeId =>
        {
            var wireServiceMessage = MapToWireServiceMessage(input, storeId);
            wireServiceMessages.Add(wireServiceMessage);
        });
        await Repository.InsertManyAsync(wireServiceMessages);

        return ObjectMapper.Map<CreateUpdateWireServiceMessageDto, WireServiceMessageDto>(input);
    }

    private WireServiceMessage MapToWireServiceMessage(
        CreateUpdateWireServiceMessageDto input,
        Guid storeId
    )
    {
        var wireServiceMessage = ObjectMapper.Map<
            CreateUpdateWireServiceMessageDto,
            WireServiceMessage
        >(input);
        wireServiceMessage.StoreId = storeId;

        return wireServiceMessage;
    }

    private int GetExpectedMessageType(WireService wireService)
    {
        return wireService switch
        {
            WireService.Bloomnet => (int)BloomNetMessageType.Reject,
            WireService.Teleflora => (int)TelefloraMessageType.RefuseOrder,
            WireService.FTD => (int)FTDMessageType.Reject,
            WireService.MasDirect => (int)MasDirectMessageType.Reject,
            WireService.FSN => (int)FSNMessageType.RefuseOrder,
            _ => throw new UserFriendlyException(
                _stringLocalizer["StoreSpecificWireServiceAllocation:InvalidWireServiceType"]
            ),
        };
    }

    public async Task<string?> GetWireServiceRejectMessageAsync(Guid orderId)
    {
        var orderQuery = await _orderRepository.GetQueryableAsync();
        var senderQuery = await _wireServiceSenderRepository.GetQueryableAsync();

        var senderInfo = await (
            from o in orderQuery
            join s in senderQuery on o.Id equals s.OrderId
            select new WireServiceSenderDto
            {
                SenderId = s.SenderId,
                WireServiceType = s.WireServiceType,
            }
        ).FirstOrDefaultAsync();

        if (senderInfo is null || senderInfo.SenderId is null)
            return null;

        var messageTypeId = GetExpectedMessageType(senderInfo.WireServiceType);

        var matchingMessages = await Repository.GetListAsync(m =>
            m.WireService == senderInfo.WireServiceType && m.MessageType == messageTypeId
        );
        var rejectMessage = matchingMessages.FirstOrDefault(m =>
            m.ShopCodes.Contains(senderInfo.SenderId.ToString())
        );

        return rejectMessage?.Message;
    }
}
