using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using System.Web;
using MAS.FloraFire.ClientPortal.Common;
using MAS.FloraFire.ClientPortal.EAPIMessageService;
using MAS.FloraFire.ClientPortal.Services;
using MAS.FloraFire.ClientPortal.Settings.StoreSpecificSettings;
using MAS.FloraFire.ClientPortal.Shops;
using MAS.FloraFire.ClientPortal.StateProvinces;
using MAS.FloraFire.ClientPortal.Stores;
using MAS.FloraFire.ClientPortal.Utils;
using MAS.FloraFire.ClientPortal.WireServices.FTD;
using MAS.FloraFire.ClientPortal.WireServices.MasDirect;
using MAS.FloraFire.ClientPortal.WireServices.MercuryEAPI;
using MAS.FloraFire.ClientPortal.WireServices.Teleflora;
using MAS.FloraFire.ClientPortal.WireServices.Teleflora.Requests;
using Microsoft.EntityFrameworkCore;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Uow;
using MasMessageType = MAS.FloraFire.ClientPortal.WireServices.MasDirect.MessageType;

namespace MAS.FloraFire.ClientPortal.Messages;

public class MessageAppService : ClientPortalAppService, IMessageAppService
{
    private const string DateFormat = "yyyyMMddHHmmss";
    private readonly IRepository<Message> _messageRepository;
    private readonly IRepository<MessageDelivery> _messageDeliveryRepository;
    private readonly IRepository<WireServiceSetup> _wireServiceSetupRepository;
    private readonly IRepository<Shop> _shopRepository;
    private readonly EapiAppService _eapiAppService;
    private readonly IMasDirectAppService _masDirectAppService;
    private readonly ITelefloraApiService _telefloraApiService;
    private readonly IRepository<Store> _storeRepository;
    private readonly IRepository<StateProvince> _stateProvinceRepository;
    private readonly Lazy<Task<StoreDto>> _lazyCurrentStore;

    public MessageAppService(
        IRepository<Message> messageRepository,
        IRepository<MessageDelivery> messageDeliveryRepository,
        IStoreContextService storeContextService,
        IRepository<WireServiceSetup> wireServiceSetupRepository,
        IRepository<Shop> shopRepository,
        EapiAppService eapiAppService,
        IMasDirectAppService masDirectAppService,
        ITelefloraApiService telefloraApiService,
        IRepository<Store> storeRepository,
        IRepository<StateProvince> stateProvinceRepository
    )
    {
        _messageRepository = messageRepository;
        _messageDeliveryRepository = messageDeliveryRepository;
        _wireServiceSetupRepository = wireServiceSetupRepository;
        _shopRepository = shopRepository;
        _eapiAppService = eapiAppService;
        _masDirectAppService = masDirectAppService;
        _telefloraApiService = telefloraApiService;
        _storeRepository = storeRepository;
        _stateProvinceRepository = stateProvinceRepository;
        _lazyCurrentStore = new(storeContextService.GetCurrentStoreOrThrowAsync);
    }

    public async Task<MessageDto> GetMessageDtoByIdAsync(Guid id)
    {
        var storeId = (await _lazyCurrentStore.Value).Id;
        var message = await _messageRepository.GetAsync(
            e => e.Id == id && e.StoreId == storeId,
            includeDetails: true
        );
        return ObjectMapper.Map<Message, MessageDto>(message);
    }

    public async Task<MessageDeliveryDto> GetMessageDeliveryDtoByIdAsync(Guid id)
    {
        var storeId = (await _lazyCurrentStore.Value).Id;
        var messageDelivery = await _messageDeliveryRepository.GetAsync(
            e => e.Id == id && e.Message.StoreId == storeId,
            includeDetails: true
        );
        return ObjectMapper.Map<MessageDelivery, MessageDeliveryDto>(messageDelivery);
    }

    public async Task<PagedResultDto<MessageDto>> GetSentMessagesForCurrentStoreAsync(
        FilterPagedAndSortedMessageResultRequestDto input
    )
    {
        var storeId = (await _lazyCurrentStore.Value).Id;
        var query = await _messageRepository.GetQueryableAsync();
        query = query
            .AsNoTracking()
            .Include(e => e.MessageDeliveries)
            .ThenInclude(e => e.Shop)
            .Where(e => e.IsOutgoing && e.StoreId == storeId && e.MessageDeliveries.Any());

        if (input.WireServiceId != 0)
        {
            query = query.Where(e => (int)e.WireService == input.WireServiceId);
        }

        if (!string.IsNullOrEmpty(input.Filter))
        {
            query = query.Where(e =>
                e.MessageDeliveries.Any(f =>
                    f.Shop.ShopCode.Contains(input.Filter) || f.Shop.Name.Contains(input.Filter)
                )
            );
        }

        var totalCount = await query.CountAsync();
        var items = await query
            .OrderBy(input.Sorting ?? nameof(Message.CreationTime) + " desc")
            .PageBy(input.SkipCount, input.MaxResultCount)
            .ToListAsync();

        return new PagedResultDto<MessageDto>(
            totalCount,
            ObjectMapper.Map<List<Message>, List<MessageDto>>(items)
        );
    }

    public async Task DeleteMessagesAsync(Guid[] ids)
    {
        if (ids.Length == 0)
        {
            return;
        }

        await _messageRepository.DeleteAsync(e => ids.Contains(e.Id));
    }

    public async Task SendMessageAsync(SendMessageDto messageDto)
    {
        if (!messageDto.ReceivingShopIds.Any())
        {
            throw new UserFriendlyException(L["CommunicationBox:SendMessage:NoReceivingShop"]);
        }

        var currentStoreId = (await _lazyCurrentStore.Value).Id;

        var wireServiceSetup = await _wireServiceSetupRepository.FindAsync(e =>
            e.StoreId == currentStoreId && e.WireService == messageDto.WireService
        );

        if (!IsValidWireServiceSetup(wireServiceSetup))
        {
            throw new UserFriendlyException(
                L["CommunicationBox:SendMessage:WireServiceNotConfigured"]
            );
        }

        var shops = await _shopRepository.GetListAsync(e =>
            messageDto.ReceivingShopIds.Contains(e.Id)
        );

        var (message, messageDeliveries) = await CreateMessageWithDeliveriesAsync(messageDto);
        foreach (var messageDelivery in messageDeliveries)
        {
            var shop = shops.First(e => e.Id == messageDelivery.ShopId);
            await SendMessageToShopAsync(wireServiceSetup!, shop, message, messageDelivery);
        }
    }

    public async Task<int> GetUnreadMessagesCountAsync()
    {
        var storeId = (await _lazyCurrentStore.Value).Id;
        var query = await _messageDeliveryRepository.GetQueryableAsync();
        query = query
            .AsNoTracking()
            .Include(e => e.Message)
            .Where(e => !e.Message.IsOutgoing && e.Message.StoreId == storeId);

        return await query.CountAsync(e => !e.IsRead);
    }

    public async Task<PagedResultDto<MessageDto>> GetReceivedMessagesForCurrentStoreAsync(
        FilterPagedAndSortedMessageResultRequestDto input
    )
    {
        var storeId = (await _lazyCurrentStore.Value).Id;
        var query = await _messageRepository.GetQueryableAsync();
        query = query
            .AsNoTracking()
            .Include(e => e.MessageDeliveries)
            .ThenInclude(e => e.Shop)
            .Where(e => !e.IsOutgoing && e.StoreId == storeId && e.MessageDeliveries.Any());

        if (input.WireServiceId != 0)
        {
            query = query.Where(e => (int)e.WireService == input.WireServiceId);
        }

        if (!string.IsNullOrEmpty(input.Filter))
        {
            query = query.Where(e =>
                e.MessageDeliveries.Any(f =>
                    f.Shop.ShopCode.Contains(input.Filter) || f.Shop.Name.Contains(input.Filter)
                )
            );
        }

        var totalCount = await query.CountAsync();
        var items = await query
            .OrderBy(input.Sorting ?? nameof(Message.CreationTime) + " desc")
            .PageBy(input.SkipCount, input.MaxResultCount)
            .ToListAsync();

        return new PagedResultDto<MessageDto>(
            totalCount,
            ObjectMapper.Map<List<Message>, List<MessageDto>>(items)
        );
    }

    private async Task<(Message, List<MessageDelivery>)> CreateMessageWithDeliveriesAsync(
        SendMessageDto messageDto
    )
    {
        using var uow = UnitOfWorkManager.Begin(
            new AbpUnitOfWorkOptions { IsTransactional = true },
            requiresNew: true
        );
        try
        {
            var currentStoreId = (await _lazyCurrentStore.Value).Id;
            var message = new Message
            {
                WireService = messageDto.WireService,
                SendingUserId = CurrentUser.Id!.Value,
                Content = messageDto.Content,
                IsOutgoing = true,
                StoreId = currentStoreId,
                TenantId = CurrentTenant.Id,
            };

            await _messageRepository.InsertAsync(message);

            var messageDeliveries = messageDto
                .ReceivingShopIds.Select(shopId => new MessageDelivery
                {
                    MessageId = message.Id,
                    ShopId = shopId,
                    TenantId = CurrentTenant.Id,
                })
                .ToList();

            await _messageDeliveryRepository.InsertManyAsync(messageDeliveries, autoSave: true);

            await uow.CompleteAsync();

            return (message, messageDeliveries);
        }
        catch
        {
            await uow.RollbackAsync();
            throw;
        }
    }

    private async Task SendMessageToShopAsync(
        WireServiceSetup wireServiceSetup,
        Shop shop,
        Message message,
        MessageDelivery messageDelivery
    )
    {
        var wireService = message.WireService;

        if (wireService == WireService.MasDirect)
        {
            await SendMasDirectGeneralMessageAsync(
                wireServiceSetup,
                shop,
                message,
                messageDelivery
            );
        }

        if (wireService == WireService.FTD)
        {
            await SendFtdGeneralMessageAsync(wireServiceSetup, shop, message, messageDelivery);
        }

        if (wireService == WireService.Teleflora)
        {
            await SendTelefloraGeneralMessageAsync(
                wireServiceSetup,
                shop,
                message,
                messageDelivery
            );
        }
    }

    private async Task SendMasDirectGeneralMessageAsync(
        WireServiceSetup wireServiceSetup,
        Shop shop,
        Message message,
        MessageDelivery messageDelivery
    )
    {
        var generalMessage = new OrderMessage
        {
            MessageType = MasMessageType.General,
            MessageText = message.Content,
            SenderMdNumber = wireServiceSetup.ShopCode!,
            FulfillerMdNumber = shop.ShopCode,
        };

        var securityRequestDto = new SecurityRequestDto
        {
            Username = wireServiceSetup.Username,
            Password = wireServiceSetup.Password,
            MasDirectId = wireServiceSetup.ShopCode!,
        };

        try
        {
            var responseMessage = await _masDirectAppService.PostOrderMessageAsync(
                generalMessage,
                securityRequestDto
            );

            messageDelivery.IsSent = true;
            messageDelivery.SentTime = Clock.Now;
            messageDelivery.MessageNumber = responseMessage.MessageNumber.ToString();

            await _messageDeliveryRepository.UpdateAsync(messageDelivery);
        }
        catch
        {
            throw new UserFriendlyException(
                L["CommunicationBox:SendMessage:SendFailed", WireService.MasDirect, shop.ShopCode]
            );
        }
    }

    private async Task SendFtdGeneralMessageAsync(
        WireServiceSetup wireServiceSetup,
        Shop shop,
        Message message,
        MessageDelivery messageDelivery
    )
    {
        var generalMessage = new generalMessage
        {
            @operator = FtdDefaults.Operator,
            priority = FtdDefaults.Priority,
            service = service.FTD,
            messageText = message.Content,
            sendingMemberCode = wireServiceSetup.MemberCode!,
            receivingMemberCode = shop.ShopCode,
            externalReferenceNumber = message.CreationTime.ToString(DateFormat),
            slimcast = false,
        };

        try
        {
            var response = await _eapiAppService.SendPostMessageAsync(
                username: wireServiceSetup.Username,
                password: wireServiceSetup.Password,
                mainMemberCode: wireServiceSetup.MemberCode!,
                erosMessage: generalMessage
            );

            if (response.responseCode.code != FtdDefaults.VerifiedResponse)
            {
                throw new Exception();
            }

            var erosMessage = response.processedErosMessage;

            messageDelivery.IsSent = true;
            messageDelivery.SentTime = erosMessage.transmissionDate.ToUniversalTime();
            messageDelivery.MessageNumber = erosMessage.messageId.ToString();

            await _messageDeliveryRepository.UpdateAsync(messageDelivery);
        }
        catch
        {
            throw new UserFriendlyException(
                L["CommunicationBox:SendMessage:SendFailed", WireService.FTD, shop.ShopCode]
            );
        }
    }

    private async Task SendTelefloraGeneralMessageAsync(
        WireServiceSetup wireServiceSetup,
        Shop shop,
        Message message,
        MessageDelivery messageDelivery
    )
    {
        try
        {
            var query =
                from store in await _storeRepository.GetQueryableAsync()
                join stateProvince in await _stateProvinceRepository.GetQueryableAsync()
                    on store.ProvinceId equals stateProvince.Id
                where store.Id == message.StoreId
                select new { store, stateProvince };
            var storeAndState = await query.AsNoTracking().FirstOrDefaultAsync();
            var id = GuidGenerator.Create();
            var currentDateTime = Clock.Now;
            var security = new Security
            {
                UsernameToken = new UsernameToken
                {
                    TokenId = id,
                    Username = wireServiceSetup.Username,
                    Password = new Password { Value = wireServiceSetup.Password },
                    Created = currentDateTime,
                },
                Timestamp = new Timestamp { TimestampId = id, Created = currentDateTime },
            };
            var requestHeader = new RequestHeader
            {
                MessageId = id,
                Security = security,
                Action = TelefloraUrl.SendTransaction,
            };

            var sendTransaction = new SendTransaction
            {
                IncomingEnvelope = new IncomingEnvelope
                {
                    GuidId = id,
                    UserId = wireServiceSetup.Username,
                    Password = wireServiceSetup.Password,
                    TWSXMLVersion = TelefloraDefaults.TWSXMLVersion,
                    CommsVendor = TelefloraDefaults.Vendor,
                    SoftwareVendor = TelefloraDefaults.Vendor,
                    SoftwareVersion = TelefloraDefaults.SoftwareVersion,
                    CommsSoftwareVersion = TelefloraDefaults.SoftwareVersion,
                    DatabaseVersion = TelefloraDefaults.SoftwareVersion,
                },
            };

            var requestBody = new RequestBody { SendTransaction = sendTransaction };
            var envelope = new RequestEnvelope
            {
                RequestHeader = requestHeader,
                RequestBody = requestBody,
            };

            var tfeTransactionHeader = new TFETransactionHeader
            {
                ReceiverPSC = shop.ShopCode,
                ReceiverVSC = shop.ShopCode,
                SenderPSC = wireServiceSetup.ShopCode!,
                SenderVSC = wireServiceSetup.ShopCode!,
                ReceiverSequenceNumber = TelefloraDefaults.DefaultSequenceNumber,
                SenderSequenceNumber = TelefloraDefaults.DefaultSequenceNumber,
            };

            var tfeTransactionBody = new GeneralMessageRequest
            {
                Florist = new Florist
                {
                    Name = storeAndState!.store.ContactName,
                    City = storeAndState.store.City,
                    State = storeAndState.stateProvince.Abbreviation,
                    Phones = [new Phone { Preference = 1, Number = storeAndState.store.Phone }],
                    SequenceNumber = TelefloraDefaults.DefaultSequenceNumber,
                },
                MessageTexts = [new MessageText { Line = 1, Message = message.Content }],
            };

            var response =
                await _telefloraApiService.SendTransactionRequestAsync<GeneralMessageRequest>(
                    envelope,
                    [tfeTransactionHeader],
                    [tfeTransactionBody]
                );

            var transactionResponse =
                response?.Body.SendTransactionsResponse?.SendTransactionsResult.Transactions.FirstOrDefault();

            if (transactionResponse is null || !transactionResponse.Result!.Status)
            {
                throw new Exception();
            }

            var headerResponse = await XmlSerializer.DeserializeAsync<TFETransactionHeader>(
                HttpUtility.HtmlDecode(transactionResponse.Header!.Content!)
            );

            messageDelivery.IsSent = true;
            messageDelivery.SentTime = DateTime.Now;
            messageDelivery.MessageNumber = headerResponse?.Tid;

            await _messageDeliveryRepository.UpdateAsync(messageDelivery);
        }
        catch
        {
            throw new UserFriendlyException(
                L["CommunicationBox:SendMessage:SendFailed", WireService.Teleflora, shop.ShopCode]
            );
        }
    }

    private static bool IsValidWireServiceSetup(WireServiceSetup? wireServiceSetup)
    {
        if (wireServiceSetup is null)
        {
            return false;
        }

        var wireService = wireServiceSetup.WireService;

        var hasValidBasicCredentials =
            !string.IsNullOrEmpty(wireServiceSetup.Username)
            && !string.IsNullOrEmpty(wireServiceSetup.Password);

        return wireService switch
        {
            WireService.Bloomnet => hasValidBasicCredentials
                && !string.IsNullOrEmpty(wireServiceSetup.ShopCode),
            WireService.Teleflora => hasValidBasicCredentials
                && !string.IsNullOrEmpty(wireServiceSetup.ShopCode),
            WireService.MasDirect => hasValidBasicCredentials
                && !string.IsNullOrEmpty(wireServiceSetup.ShopCode),
            WireService.FTD => hasValidBasicCredentials
                && !string.IsNullOrEmpty(wireServiceSetup.MemberCode),
            WireService.FSN => hasValidBasicCredentials
                && !string.IsNullOrEmpty(wireServiceSetup.AccountToken),
            _ => true,
        };
    }
}
