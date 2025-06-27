using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Logs;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Timing;

namespace MAS.FloraFire.ClientPortal.GiftCards
{
    public class GiftCardTransactionAppService
        : CrudAppService<
            GiftCardTransaction,
            GiftCardTransactionDto,
            Guid,
            PagedAndSortedResultRequestDto,
            CreateUpdateGiftCardTransactionDto
        >,
            IGiftCardTransactionAppService
    {
        private readonly IClock _clock;
        private readonly IAuditLogAppService _auditLogAppService;
        private readonly IRepository<GiftCard, Guid> _giftCardRepository;

        public GiftCardTransactionAppService(
            IRepository<GiftCardTransaction, Guid> repository,
            IClock clock,
            IAuditLogAppService auditLogAppService,
            IRepository<GiftCard, Guid> giftCardRepository
        )
            : base(repository)
        {
            _clock = clock;
            _auditLogAppService = auditLogAppService;
            _giftCardRepository = giftCardRepository;
        }

        public async Task<PagedResultDto<GiftCardTransactionDto>> GetTransactionListAsync(Guid id)
        {
            var queryable = await Repository.GetQueryableAsync();

            var query =
                from transaction in queryable
                where transaction.GiftCardId == id
                orderby transaction.Date
                select transaction;

            var totalCount = await query.CountAsync();
            var queryResult = await query.ToListAsync();

            var transactionDtos = queryResult
                .Select(x =>
                {
                    return ObjectMapper.Map<GiftCardTransaction, GiftCardTransactionDto>(x);
                })
                .ToList();

            return new PagedResultDto<GiftCardTransactionDto>(totalCount, transactionDtos);
        }

        public async Task CreateBulkGiftCardAsync(
            List<int> giftCardNumbers,
            DateTime? expireDate,
            decimal balance
        )
        {
            var giftCards = giftCardNumbers
                .Select(number => new GiftCard
                {
                    CardNumber = number.ToString(),
                    ExpirationDate = expireDate,
                    StartingAmount = balance,
                    Balance = balance,
                    CreationTime = _clock.Now,
                    GiftCardType = GiftCardType.Normal,
                    GiftCardStatus = GiftCardStatus.Active,
                    TenantId = CurrentTenant.Id,
                })
                .ToList();

            await _giftCardRepository.InsertManyAsync(giftCards, autoSave: true);

            var giftCardTransactions = giftCards
                .Select(giftCard => new GiftCardTransaction
                {
                    TenantId = CurrentTenant.Id,
                    GiftCardId = giftCard.Id,
                    Date = _clock.Now,
                    TransactionId = Guid.NewGuid(),
                    GiftCardActionType = GiftCardActionType.Created,
                    UsedAmount = 0,
                    StartingAmount = balance,
                    Balance = balance,
                    IsActive = true,
                })
                .ToList();

            await Repository.InsertManyAsync(giftCardTransactions, autoSave: true);

            foreach (var giftCard in giftCards)
            {
                await _auditLogAppService.InsertAuditLogAsync(
                    LogTypes.AuditLogType.GiftCard,
                    "Gift Card Created",
                    giftCard.GetType().Name,
                    giftCard.Id
                );
            }
        }
    }
}
