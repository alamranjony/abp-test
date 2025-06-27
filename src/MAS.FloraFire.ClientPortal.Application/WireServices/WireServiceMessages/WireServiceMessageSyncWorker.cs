using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using MAS.FloraFire.ClientPortal.Common;
using MAS.FloraFire.ClientPortal.Defaults;
using MAS.FloraFire.ClientPortal.EAPIMessageService;
using MAS.FloraFire.ClientPortal.Messages;
using MAS.FloraFire.ClientPortal.Settings.StoreSpecificSettings;
using MAS.FloraFire.ClientPortal.Stores;
using MAS.FloraFire.ClientPortal.Utils;
using MAS.FloraFire.ClientPortal.WireServices.FTD;
using MAS.FloraFire.ClientPortal.WireServices.MasDirect;
using MAS.FloraFire.ClientPortal.WireServices.MercuryEAPI;
using MAS.FloraFire.ClientPortal.WireServices.Teleflora;
using MAS.FloraFire.ClientPortal.WireServices.Teleflora.Requests;
using Microsoft.EntityFrameworkCore;
using Quartz;
using Volo.Abp.BackgroundWorkers.Quartz;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.MultiTenancy;
using Volo.Abp.TenantManagement;
using Volo.Abp.Uow;
using MessageType = MAS.FloraFire.ClientPortal.WireServices.MasDirect.MessageType;

namespace MAS.FloraFire.ClientPortal.WireServices.WireServiceMessages;

public class WireServiceMessageSyncWorker : QuartzBackgroundWorkerBase
{
    private readonly ICurrentTenant _currentTenant;
    private readonly ITenantRepository _tenantRepository;
    private readonly IStoreAppService _storeAppService;
    private readonly IRepository<WireServiceSetup, Guid> _wireServiceSetupRepository;
    private readonly IMasDirectAppService _masDirectAppService;
    private readonly EapiAppService _eapiAppService;
    private readonly IRepository<Message, Guid> _messageRepository;
    private readonly IRepository<MessageDelivery, Guid> _messageDeliveryRepository;
    private readonly IUnitOfWorkManager _uowManager;
    private readonly ITelefloraApiService _telefloraApiService;

    public WireServiceMessageSyncWorker(
        ICurrentTenant currentTenant,
        ITenantRepository tenantRepository,
        IStoreAppService storeAppService,
        IRepository<WireServiceSetup, Guid> wireServiceSetupRepository,
        IMasDirectAppService masDirectAppService,
        EapiAppService eapiAppService,
        IRepository<Message, Guid> messageRepository,
        IRepository<MessageDelivery, Guid> messageDeliveryRepository,
        IUnitOfWorkManager uowManager,
        ITelefloraApiService telefloraApiService
    )
    {
        _currentTenant = currentTenant;
        _tenantRepository = tenantRepository;
        _storeAppService = storeAppService;
        _wireServiceSetupRepository = wireServiceSetupRepository;
        _masDirectAppService = masDirectAppService;
        _eapiAppService = eapiAppService;
        _messageRepository = messageRepository;
        _messageDeliveryRepository = messageDeliveryRepository;
        _uowManager = uowManager;
        _telefloraApiService = telefloraApiService;

        JobDetail = JobBuilder
            .Create<WireServiceMessageSyncWorker>()
            .WithIdentity(nameof(WireServiceMessageSyncWorker))
            .Build();

        Trigger = TriggerBuilder
            .Create()
            .WithIdentity(
                nameof(WireServiceMessageSyncWorker),
                SchedulerDefaults.JobGroupDefaultValue
            )
            .WithSimpleSchedule(s =>
                s.WithIntervalInMinutes(OrderSyncDefaults.WireServiceMessageSyncInterval)
                    .RepeatForever()
                    .WithMisfireHandlingInstructionIgnoreMisfires()
            )
            .Build();
    }

    public override async Task Execute(IJobExecutionContext context)
    {
        var tenants = await _tenantRepository.GetListAsync();

        foreach (var tenant in tenants)
        {
            using (_currentTenant.Change(tenant.Id))
            {
                var stores = await _storeAppService.GetStoreLookupAsync();
                var wireServiceSetups = await _wireServiceSetupRepository.GetListAsync();

                var messageDeliveryQuery = await _messageDeliveryRepository.GetQueryableAsync();
                var existingMessages = messageDeliveryQuery
                    .Include(e => e.Message)
                    .Where(e => e.MessageNumber != null)
                    .Select(e => new { e.MessageNumber, e.Message.WireService })
                    .ToList();

                var existingMessageNumbers = existingMessages
                    .Select(e => (e.MessageNumber!, e.WireService))
                    .ToHashSet();

                foreach (var store in stores.Items)
                {
                    var setups = wireServiceSetups.Where(e => e.StoreId == store.Id).ToList();
                    await GetMessagesForStoreAsync(store, setups, existingMessageNumbers);
                }
            }
        }
    }

    private async Task GetMessagesForStoreAsync(
        StoreLookupDto store,
        List<WireServiceSetup> wireServiceSetups,
        HashSet<(string MessageNumber, WireService WireService)> existingMessageNumbers
    )
    {
        var masWireServiceSetup = wireServiceSetups.FirstOrDefault(e =>
            e.WireService == WireService.MasDirect
        );
        var ftdWireServiceSetup = wireServiceSetups.FirstOrDefault(e =>
            e.WireService == WireService.FTD
        );
        var telefloraWireServiceSetup = wireServiceSetups.FirstOrDefault(e =>
            e.WireService == WireService.Teleflora
        );

        if (masWireServiceSetup is not null)
        {
            if (
                !string.IsNullOrEmpty(masWireServiceSetup.Username)
                && !string.IsNullOrEmpty(masWireServiceSetup.Password)
                && !string.IsNullOrEmpty(masWireServiceSetup.ShopCode)
            )
            {
                await GetMessagesForMasDirectAsync(
                    storeId: store.Id,
                    username: masWireServiceSetup.Username,
                    password: masWireServiceSetup.Password,
                    shopCode: masWireServiceSetup.ShopCode,
                    existingMessageNumbers: existingMessageNumbers
                );
            }
        }

        if (ftdWireServiceSetup is not null)
        {
            if (
                !string.IsNullOrEmpty(ftdWireServiceSetup.Username)
                && !string.IsNullOrEmpty(ftdWireServiceSetup.Password)
                && !string.IsNullOrEmpty(ftdWireServiceSetup.MemberCode)
            )
            {
                await GetMessagesForFtdAsync(
                    storeId: store.Id,
                    username: ftdWireServiceSetup.Username,
                    password: ftdWireServiceSetup.Password,
                    mainMemberCode: ftdWireServiceSetup.MemberCode,
                    existingMessageNumbers: existingMessageNumbers
                );
            }
        }

        if (telefloraWireServiceSetup is not null)
        {
            if (
                !string.IsNullOrEmpty(telefloraWireServiceSetup.Username)
                && !string.IsNullOrEmpty(telefloraWireServiceSetup.Password)
            ) { }
        }
    }

    private async Task GetMessagesForMasDirectAsync(
        Guid storeId,
        string username,
        string password,
        string shopCode,
        HashSet<(string MessageNumber, WireService WireService)> existingMessageNumbers
    )
    {
        var security = new SecurityRequestDto
        {
            Username = username,
            Password = password,
            MasDirectId = shopCode,
        };

        using var uow = _uowManager.Begin(requiresNew: true);
        try
        {
            var messages = await _masDirectAppService.GetNewOrdersAsync(security);
            var insertMessages = new List<Message>();
            var insertMessageDeliveries = new List<MessageDelivery>();

            foreach (var message in messages)
            {
                if (message.MessageType != MessageType.General)
                {
                    continue;
                }

                if (existingMessageNumbers.Contains((message.MessageId, WireService.MasDirect)))
                {
                    continue;
                }

                var newMessage = new Message
                {
                    StoreId = storeId,
                    SendingUserId = null,
                    WireService = WireService.MasDirect,
                    Content = message.MessageText,
                    IsOutgoing = false,
                    ParentMessageId = null,
                };

                insertMessages.Add(newMessage);

                var messageDelivery = new MessageDelivery
                {
                    MessageNumber = message.MessageId,
                    Message = newMessage,
                };
                insertMessageDeliveries.Add(messageDelivery);
            }

            await _messageRepository.InsertManyAsync(insertMessages);
            await _messageDeliveryRepository.InsertManyAsync(insertMessageDeliveries);

            await uow.CompleteAsync();
        }
        catch
        {
            await uow.RollbackAsync();
        }
    }

    private async Task GetMessagesForFtdAsync(
        Guid storeId,
        string username,
        string password,
        string mainMemberCode,
        HashSet<(string MessageNumber, WireService WireService)> existingMessageNumbers
    )
    {
        using var uow = _uowManager.Begin(requiresNew: true);
        try
        {
            var messageListResponse = await _eapiAppService.GetNewMessageListAsync(
                username: username,
                password: password,
                mainMemberCode: mainMemberCode,
                maxResults: 100
            );

            var multiMessageResponse = messageListResponse.multiMessageNewListResponse;

            if (multiMessageResponse.responseCode.code != FtdDefaults.VerifiedResponse)
            {
                return;
            }

            var newMessages = multiMessageResponse.newMessageList;
            var insertMessages = new List<Message>();
            var insertMessageDeliveries = new List<MessageDelivery>();

            foreach (var newMessage in newMessages)
            {
                if (newMessage.messageType != nameof(messageTypeCode.GEN))
                {
                    continue;
                }

                if (
                    existingMessageNumbers.Contains(
                        (newMessage.messageId.ToString(), WireService.FTD)
                    )
                )
                {
                    continue;
                }

                var messageDetail = await _eapiAppService.GetMessageDetailsByIdAsync(
                    username: username,
                    password: password,
                    mainMemberCode: mainMemberCode,
                    messageId: newMessage.messageId
                );

                var singleMessageResponse = messageDetail.singleMessageResponse;

                if (singleMessageResponse.responseCode.code != FtdDefaults.VerifiedResponse)
                {
                    continue;
                }

                var processedErosMessage = singleMessageResponse.processedErosMessage;

                if (processedErosMessage.erosMessage is not generalMessage generalMessage)
                {
                    continue;
                }

                var message = new Message
                {
                    StoreId = storeId,
                    SendingUserId = null,
                    WireService = WireService.FTD,
                    Content = generalMessage.messageText,
                    IsOutgoing = false,
                    ParentMessageId = null,
                };

                insertMessages.Add(message);

                var messageDelivery = new MessageDelivery
                {
                    MessageNumber = processedErosMessage.messageId.ToString(),
                    Message = message,
                };

                insertMessageDeliveries.Add(messageDelivery);
            }

            await _messageRepository.InsertManyAsync(insertMessages);
            await _messageDeliveryRepository.InsertManyAsync(insertMessageDeliveries);

            await uow.CompleteAsync();
        }
        catch
        {
            await uow.RollbackAsync();
        }
    }

    private async Task GetMessagesForTelefloraAsync(
        Guid storeId,
        string username,
        string password,
        HashSet<(string MessageNumber, WireService WireService)> existingMessageNumbers
    )
    {
        var id = Guid.NewGuid();
        var currentDateTime = DateTime.UtcNow;
        var security = new Security
        {
            UsernameToken = new UsernameToken
            {
                TokenId = id,
                Username = username,
                Password = new Password { Value = password },
                Created = currentDateTime,
            },
            Timestamp = new Timestamp { TimestampId = id, Created = currentDateTime },
        };

        var requestHeader = new RequestHeader
        {
            MessageId = id,
            Security = security,
            Action = TelefloraUrl.ReceiveTransaction,
        };

        var requestBody = new RequestBody
        {
            ReceiveTransaction = new ReceiveTransaction
            {
                IncomingEnvelope = new IncomingEnvelope
                {
                    GuidId = id,
                    UserId = username,
                    Password = password,
                    TWSXMLVersion = TelefloraDefaults.TWSXMLVersion,
                    CommsVendor = TelefloraDefaults.Vendor,
                    SoftwareVendor = TelefloraDefaults.Vendor,
                    SoftwareVersion = TelefloraDefaults.SoftwareVersion,
                    CommsSoftwareVersion = TelefloraDefaults.SoftwareVersion,
                    DatabaseVersion = TelefloraDefaults.SoftwareVersion,
                },
            },
        };

        using var uow = _uowManager.Begin(requiresNew: true);
        try
        {
            var envelope = new RequestEnvelope
            {
                RequestHeader = requestHeader,
                RequestBody = requestBody,
            };

            var responseEnvelope = await _telefloraApiService.SendReceiveTransactionAsync(envelope);

            var transactions = responseEnvelope
                ?.Body
                .ReceiveTransactionsResponse
                ?.ReceiveTransactionsResult
                .Transactions;
            if (transactions is null || !transactions.Any())
            {
                return;
            }

            var insertMessages = new List<Message>();
            var insertMessageDeliveries = new List<MessageDelivery>();

            foreach (var transaction in transactions)
            {
                if (transaction.TransactionType != TelefloraDefaults.GeneralMessageTransactionType)
                {
                    continue;
                }

                var headerContent = transaction.Header?.Content;
                var bodyContent = transaction.Body?.Content;

                if (string.IsNullOrEmpty(headerContent) || string.IsNullOrEmpty(bodyContent))
                {
                    continue;
                }

                var tfeTransactionHeader =
                    await XmlSerializer.DeserializeAsync<TFETransactionHeader>(
                        HttpUtility.HtmlDecode(headerContent)
                    );
                var tfeTransactionBody =
                    await XmlSerializer.DeserializeAsync<GeneralMessageRequest>(
                        HttpUtility.HtmlDecode(bodyContent)
                    );

                if (
                    existingMessageNumbers.Contains(
                        (tfeTransactionHeader!.Tid, WireService.Teleflora)
                    )
                )
                {
                    continue;
                }

                var content = tfeTransactionBody
                    ?.MessageTexts.OrderBy(e => e.Line)
                    .Select(e => e.Message)
                    .JoinAsString("\n");

                var message = new Message
                {
                    StoreId = storeId,
                    SendingUserId = null,
                    WireService = WireService.Teleflora,
                    Content = content ?? string.Empty,
                    IsOutgoing = false,
                    ParentMessageId = null,
                };

                insertMessages.Add(message);

                var messageDelivery = new MessageDelivery
                {
                    MessageNumber = tfeTransactionHeader.Tid,
                    Message = message,
                };

                insertMessageDeliveries.Add(messageDelivery);
            }

            await _messageRepository.InsertManyAsync(insertMessages);
            await _messageDeliveryRepository.InsertManyAsync(insertMessageDeliveries);

            await uow.CompleteAsync();
        }
        catch
        {
            await uow.RollbackAsync();
        }
    }
}
