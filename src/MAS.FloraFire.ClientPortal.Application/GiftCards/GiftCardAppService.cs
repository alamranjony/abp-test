using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Localization;
using MAS.FloraFire.ClientPortal.Logs;
using MAS.FloraFire.ClientPortal.Orders;
using MAS.FloraFire.ClientPortal.Payment;
using MAS.FloraFire.ClientPortal.Permissions;
using MAS.FloraFire.ClientPortal.Values;
using MAS.FloraFire.ClientPortal.ValueTypeSettings;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.SettingManagement;
using Volo.Abp.Timing;

namespace MAS.FloraFire.ClientPortal.GiftCards;

public class GiftCardAppService
    : CrudAppService<
        GiftCard,
        GiftCardDto,
        Guid,
        FilterPagedAndSortedGiftCardResultRequestDto,
        CreateUpdateGiftCardDto
    >,
        IGiftCardAppService
{
    private readonly IGiftCardTransactionAppService _giftCardTransactionAppService;
    private readonly IRepository<Value> _valueRepository;
    private readonly IRepository<GiftCardTransaction> _giftCardTransactionRepository;
    private readonly IClock _clock;
    private readonly IValueTypeSettingAppService _valueTypeSettingAppService;
    private readonly IAuditLogAppService _auditLogAppService;
    private readonly IStringLocalizer<ClientPortalResource> _stringLocalizer;
    private readonly IOrderAppService _orderAppService;
    private readonly ISettingManager _settingManager;

    public GiftCardAppService(
        IRepository<GiftCard, Guid> repository,
        IGiftCardTransactionAppService giftCardTransactionAppService,
        IRepository<Value> valueRepository,
        IValueTypeSettingAppService valueTypeSettingAppService,
        IRepository<GiftCardTransaction> giftCardTransactionRepository,
        IClock clock,
        IAuditLogAppService auditLogAppService,
        IStringLocalizer<ClientPortalResource> stringLocalizer,
        IOrderAppService orderAppService,
        ISettingManager settingManager
    )
        : base(repository)
    {
        GetPolicyName = ClientPortalPermissions.GiftCards.Default;
        GetListPolicyName = ClientPortalPermissions.GiftCards.Default;
        CreatePolicyName = ClientPortalPermissions.GiftCards.CreateAndEdit;
        UpdatePolicyName = ClientPortalPermissions.GiftCards.CreateAndEdit;
        DeletePolicyName = ClientPortalPermissions.GiftCards.Delete;

        _giftCardTransactionAppService = giftCardTransactionAppService;
        _valueRepository = valueRepository;
        _valueTypeSettingAppService = valueTypeSettingAppService;
        _giftCardTransactionRepository = giftCardTransactionRepository;
        _clock = clock;
        _auditLogAppService = auditLogAppService;
        _stringLocalizer = stringLocalizer;
        _orderAppService = orderAppService;
        _settingManager = settingManager;
    }

    public override async Task<GiftCardDto> GetAsync(Guid id)
    {
        var giftCard = await Repository.GetAsync(id);
        if (
            giftCard.ExpirationDate.HasValue
            && giftCard.ExpirationDate.Value.Date < _clock.Now.Date
            && giftCard.Balance > 0
            && giftCard.GiftCardType == GiftCardType.Normal
        )
        {
            var canCarryForward = await GetGiftCardCarryForwardSettingsAsync();
            if (!canCarryForward)
                giftCard.Balance = 0;
            giftCard.GiftCardStatus = GiftCardStatus.Inactive;
            await Repository.UpdateAsync(giftCard);
        }

        if (
            giftCard.ExpirationDate.HasValue
            && giftCard.Balance > 0
            && giftCard.GiftCardType == GiftCardType.Promotional
        )
        {
            var gracePeriodEndDate = giftCard.ExpirationDate.Value.AddDays(30).Date;
            if (_clock.Now.Date > gracePeriodEndDate)
            {
                giftCard.Balance = 0;
                giftCard.GiftCardType = GiftCardType.Normal;
            }
        }
        var giftCardDto = ObjectMapper.Map<GiftCard, GiftCardDto>(giftCard);
        return giftCardDto;
    }

    public override async Task<PagedResultDto<GiftCardDto>> GetListAsync(
        FilterPagedAndSortedGiftCardResultRequestDto input
    )
    {
        await CheckGetListPolicyAsync();

        var valueQueryable = await _valueRepository.GetQueryableAsync();
        var query = await Repository.GetQueryableAsync();

        if (!string.IsNullOrEmpty(input.Filter))
        {
            input.Filter = input.Filter.Trim().ToLower();
            query = query.Where(x =>
                x.CardNumber.Contains(input.Filter)
                || (x.CustomerName != null && x.CustomerName.Contains(input.Filter))
            );
        }

        if (!string.IsNullOrEmpty(input.GiftCardNumber))
        {
            query = query.Where(x => x.CardNumber.Contains(input.GiftCardNumber));
        }

        if (!string.IsNullOrEmpty(input.GiftCardStatus))
        {
            if (Enum.TryParse<GiftCardStatus>(input.GiftCardStatus, out var giftCardStatusEnum))
            {
                query = query.Where(x => x.GiftCardStatus == giftCardStatusEnum);
            }
        }

        if (!string.IsNullOrEmpty(input.GiftCardType))
        {
            if (Enum.TryParse<GiftCardType>(input.GiftCardType, out var giftCardTypeEnum))
            {
                query = query.Where(x => x.GiftCardType == giftCardTypeEnum);
            }
        }

        if (input.OpenBalance.HasValue)
        {
            query = query.Where(x => x.Balance == input.OpenBalance.Value);
        }

        var totalCount = await query.CountAsync();

        query = ApplySorting(query, input);
        query = ApplyPaging(query, input);

        var giftCardsWithReason =
            from giftCard in query
            join value in valueQueryable on giftCard.ReasonValueId equals value.Id into reason
            select new { giftCard, reason };

        var giftCardDtos = giftCardsWithReason
            .ToList()
            .Select(x =>
            {
                var giftCardDto = ObjectMapper.Map<GiftCard, GiftCardDto>(x.giftCard);
                giftCardDto.Reason = x.reason.FirstOrDefault()?.Name;
                return giftCardDto;
            });

        return new PagedResultDto<GiftCardDto>(totalCount, giftCardDtos.ToList());
    }

    public override async Task<GiftCardDto> CreateAsync(CreateUpdateGiftCardDto input)
    {
        await CheckCreatePolicyAsync();

        var existingGiftCard = await Repository.FirstOrDefaultAsync(e =>
            e.CardNumber == input.CardNumber
        );
        if (existingGiftCard != null && !existingGiftCard.IsDeleted)
        {
            throw new UserFriendlyException(_stringLocalizer["GiftCardWithThisNumberExists"]);
        }

        var giftCard = ObjectMapper.Map<CreateUpdateGiftCardDto, GiftCard>(input);
        giftCard.StartingAmount = input.Balance;
        giftCard.TenantId = CurrentTenant.Id;
        giftCard = await Repository.InsertAsync(giftCard, autoSave: true);

        var giftCardDto = ObjectMapper.Map<GiftCard, GiftCardDto>(giftCard);

        var giftCardTransaction = new CreateUpdateGiftCardTransactionDto
        {
            TenantId = CurrentTenant.Id,
            GiftCardId = giftCardDto.Id,
            Date = _clock.Now,
            TransactionId = Guid.NewGuid(),
            GiftCardActionType = GiftCardActionType.Created,
            UsedAmount = 0,
            StartingAmount = input.Balance,
            Balance = input.Balance,
            IsActive = true,
        };

        await _giftCardTransactionAppService.CreateAsync(giftCardTransaction);

        await _auditLogAppService.InsertAuditLogAsync(
            LogTypes.AuditLogType.GiftCard,
            "Gift Card Created",
            giftCard.GetType().Name,
            giftCard.Id
        );

        return giftCardDto;
    }

    public async Task<GiftCardDto> RenewAsync(GiftCardRenewDto giftCardRenewDto)
    {
        if (giftCardRenewDto == null)
        {
            throw new ArgumentNullException(nameof(giftCardRenewDto));
        }

        var giftCard = await Repository.GetAsync(giftCardRenewDto.GiftCardId);

        if (giftCard == null)
        {
            throw new EntityNotFoundException(
                $"Gift card with ID {giftCardRenewDto.GiftCardId} not found"
            );
        }

        var canCarryForward = await GetGiftCardCarryForwardSettingsAsync();

        if (
            (giftCard.ExpirationDate.HasValue && giftCard.ExpirationDate.Value > _clock.Now)
            || canCarryForward
        )
        {
            giftCard.Balance += giftCardRenewDto.RenewalAmount;
        }
        else
        {
            giftCard.Balance = giftCardRenewDto.RenewalAmount;
        }

        giftCard.ExpirationDate = giftCardRenewDto.ExtendedTillDate;
        giftCard.GiftCardStatus = GiftCardStatus.Active;

        await Repository.UpdateAsync(giftCard);

        var lastTransaction = await (await _giftCardTransactionRepository.GetQueryableAsync())
            .Where(t => t.GiftCardId == giftCard.Id)
            .OrderByDescending(t => t.Date)
            .FirstOrDefaultAsync();

        var startingAmount = lastTransaction?.StartingAmount ?? 0;

        var giftCardTransaction = new CreateUpdateGiftCardTransactionDto
        {
            TenantId = CurrentTenant.Id,
            GiftCardId = giftCard.Id,
            Date = _clock.Now,
            TransactionId = Guid.NewGuid(),
            GiftCardActionType = GiftCardActionType.Renewal,
            UsedAmount = giftCardRenewDto.RenewalAmount,
            StartingAmount = startingAmount,
            Balance = giftCard.Balance,
            IsActive = true,
        };

        await _giftCardTransactionAppService.CreateAsync(giftCardTransaction);

        var giftCardDto = ObjectMapper.Map<GiftCard, GiftCardDto>(giftCard);

        await _auditLogAppService.InsertAuditLogAsync(
            LogTypes.AuditLogType.GiftCard,
            "Gift Card Renewed",
            giftCard.GetType().Name,
            giftCard.Id
        );

        return giftCardDto;
    }

    public async Task DeleteSelected(List<Guid> selectedGiftCardIds)
    {
        if (selectedGiftCardIds == null || selectedGiftCardIds.Count == 0)
        {
            throw new ArgumentException("No gift cards selected for deletion");
        }

        var giftCardsToDelete = await Repository.GetListAsync(x =>
            selectedGiftCardIds.Contains(x.Id)
        );

        if (giftCardsToDelete.Count != selectedGiftCardIds.Count)
        {
            throw new EntityNotFoundException("Some gift cards were not found.");
        }

        await Repository.DeleteManyAsync(giftCardsToDelete);

        foreach (var item in giftCardsToDelete)
        {
            await _auditLogAppService.InsertAuditLogAsync(
                LogTypes.AuditLogType.GiftCard,
                "Gift Card Deleted",
                item.GetType().Name,
                item.Id
            );
        }
    }

    public async Task<GiftCardValueTypeListDto> GetGiftCardValueTypeListAsync()
    {
        var giftCardValueSettings =
            await _valueTypeSettingAppService.GetGiftCardValueTypeSettingAsync();
        var valueQuery = await (await _valueRepository.GetQueryableAsync())
            .Where(v => v.ValueTypeId == giftCardValueSettings.Reason)
            .ToListAsync();
        var reasonList = valueQuery.Select(x => ObjectMapper.Map<Value, ValueDto>(x)).ToList();

        return new GiftCardValueTypeListDto
        {
            ReasonList = reasonList,
            PreselectedReasonId = reasonList.FirstOrDefault(s => s.IsPreSelect)?.Id,
        };
    }

    [CustomAuthorize(
        ClientPortalPermissions.GiftCards.Default,
        ClientPortalPermissions.Orders.CheckGiftCardBalance
    )]
    public async Task<GiftCardDto> GetByCardNumberAsync(string giftCardNumber)
    {
        var giftCard = await Repository.FindAsync(x => x.CardNumber == giftCardNumber.Trim());
        var giftCardDto = ObjectMapper.Map<GiftCard, GiftCardDto>(giftCard);
        return giftCardDto;
    }

    public override async Task<GiftCardDto> UpdateAsync(Guid id, CreateUpdateGiftCardDto input)
    {
        await CheckUpdatePolicyAsync();

        var giftCardQuery = await Repository.GetQueryableAsync();
        var giftCard = await giftCardQuery.FirstOrDefaultAsync(x => x.Id == id);

        if (giftCard is null)
            throw new UserFriendlyException(_stringLocalizer["GiftCard:GiftCardNotFoundException"]);

        giftCard.ExpirationDate = input.ExpirationDate;
        giftCard.GiftCardStatus = input.GiftCardStatus;

        giftCard = await Repository.UpdateAsync(giftCard, true);

        await _auditLogAppService.InsertAuditLogAsync(
            LogTypes.AuditLogType.GiftCard,
            "Gift Card Updated",
            giftCard.GetType().Name,
            giftCard.Id
        );

        return ObjectMapper.Map<GiftCard, GiftCardDto>(giftCard);
    }

    public override async Task DeleteAsync(Guid id)
    {
        await CheckDeletePolicyAsync();

        var giftCard = await Repository.FirstOrDefaultAsync(e => e.Id == id);
        if (giftCard is null)
        {
            throw new UserFriendlyException(_stringLocalizer["GiftCard:GiftCardNotFoundException"]);
        }

        await base.DeleteAsync(id);

        await _auditLogAppService.InsertAuditLogAsync(
            LogTypes.AuditLogType.GiftCard,
            "Gift Card Deleted",
            giftCard.GetType().Name,
            giftCard.Id
        );
    }

    public async Task UpdateGiftCardBalanceFromPosAsync(Guid orderId, GiftCardDto giftCardDto)
    {
        var giftCardQuery = await Repository.GetQueryableAsync();
        var giftCard = await giftCardQuery.FirstOrDefaultAsync(x => x.Id == giftCardDto.Id);

        if (giftCard is null)
            throw new UserFriendlyException(_stringLocalizer["GiftCard:GiftCardNotFoundException"]);

        var giftCardTransaction = new CreateUpdateGiftCardTransactionDto
        {
            GiftCardId = giftCard.Id,
            Date = _clock.Now,
            TransactionId = Guid.NewGuid(),
            GiftCardActionType = GiftCardActionType.Redeem,
            UsedAmount = giftCard.Balance - giftCardDto.Balance,
            StartingAmount = giftCard.StartingAmount,
            Balance = giftCardDto.Balance,
            IsActive = true,
        };

        giftCard.Balance = giftCardDto.Balance;

        await Repository.UpdateAsync(giftCard, true);

        await _giftCardTransactionAppService.CreateAsync(giftCardTransaction);

        await _auditLogAppService.InsertAuditLogAsync(
            LogTypes.AuditLogType.GiftCard,
            "Gift Card Updated",
            giftCard.GetType().Name,
            giftCard.Id
        );

        var applyPaymentDto = new ApplyPaymentDto
        {
            PaymentMethod = PaymentMethod.GiftCard,
            PaidAmount = giftCardDto.AmountCharged,
            GiftCardNumber = giftCardDto.CardNumber,
            CustomerId = Guid.Empty,
            OrderId = orderId,
        };

        await _orderAppService.ApplyPaymentToOrderAsync(orderId, applyPaymentDto);
    }

    [CustomAuthorize(
        ClientPortalPermissions.GiftCards.Default,
        ClientPortalPermissions.Orders.CreateAndEdit
    )]
    public async Task<List<string>> GenerateValidGiftCardNumbers(int baseNumber, int quantity)
    {
        var existingGiftCards = await Repository.GetQueryableAsync();
        var existingNumbers = await existingGiftCards.Select(g => g.CardNumber).ToListAsync();

        var validNumbers = new List<string>();
        int currentNumber = baseNumber;

        while (validNumbers.Count < quantity)
        {
            var currentNumberStr = currentNumber.ToString();
            if (!existingNumbers.Contains(currentNumberStr))
            {
                validNumbers.Add(currentNumberStr);
            }
            currentNumber++;
        }

        return validNumbers;
    }

    private async Task<bool> GetGiftCardCarryForwardSettingsAsync()
    {
        var tenantSettings = await _settingManager.GetAllForCurrentTenantAsync();
        var giftCardSettingKey = Settings.CorporateSettings.EnableCarryForwardNormalGiftCardBalance;
        var giftCardSettingValue = tenantSettings
            .FirstOrDefault(setting => setting.Name == giftCardSettingKey)
            ?.Value;

        return bool.TryParse(giftCardSettingValue, out var result) && result;
    }

    [Authorize(ClientPortalPermissions.GiftCards.CreateAndEdit)]
    public async Task CreateBulkGiftCardAsync(List<CreateUpdateGiftCardDto> giftCards)
    {
        var giftCardsToCreate = ObjectMapper.Map<List<CreateUpdateGiftCardDto>, List<GiftCard>>(
            giftCards
        );

        await Repository.InsertManyAsync(giftCardsToCreate, autoSave: true);

        var giftCardTransactions = giftCardsToCreate
            .Select(giftCard => new GiftCardTransaction
            {
                TenantId = CurrentTenant.Id,
                GiftCardId = giftCard.Id,
                Date = _clock.Now,
                TransactionId = Guid.NewGuid(),
                GiftCardActionType = GiftCardActionType.Created,
                UsedAmount = 0,
                StartingAmount = giftCard.StartingAmount,
                Balance = giftCard.StartingAmount,
                IsActive = true,
            })
            .ToList();

        await _giftCardTransactionRepository.InsertManyAsync(giftCardTransactions, autoSave: true);

        foreach (var giftCard in giftCardsToCreate)
        {
            await _auditLogAppService.InsertAuditLogAsync(
                LogTypes.AuditLogType.GiftCard,
                "Gift Card Created",
                giftCard.GetType().Name,
                giftCard.Id
            );
        }
    }

    [Authorize(ClientPortalPermissions.GiftCards.Default)]
    public async Task<bool> IsExistsGiftCardNumberAsync(string cardNumber)
    {
        return await Repository.AnyAsync(e => e.CardNumber == cardNumber);
    }
}
