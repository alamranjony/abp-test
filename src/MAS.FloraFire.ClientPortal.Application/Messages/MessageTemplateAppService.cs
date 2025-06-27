using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Localization;
using MAS.FloraFire.ClientPortal.Permissions;
using MAS.FloraFire.ClientPortal.Shared;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Domain.Repositories;

namespace MAS.FloraFire.ClientPortal.Messages;

public class MessageTemplateAppService
    : CrudAppService<
        MessageTemplate,
        MessageTemplateDto,
        Guid,
        FilterPagedAndSortedResultRequestDto,
        CreateOrUpdateMessageTemplateDto
    >,
        IMessageTemplateAppService
{
    private readonly IMessageTokenProvider _messageTokenProvider;
    private readonly IStringLocalizer<ClientPortalResource> _stringLocalizer;

    public MessageTemplateAppService(
        IRepository<MessageTemplate, Guid> repository,
        IMessageTokenProvider messageTokenProvider,
        IStringLocalizer<ClientPortalResource> stringLocalizer
    )
        : base(repository)
    {
        _messageTokenProvider = messageTokenProvider;
        _stringLocalizer = stringLocalizer;
        GetPolicyName = ClientPortalPermissions.MessageTemplates.Default;
        GetListPolicyName = ClientPortalPermissions.MessageTemplates.Default;
        CreatePolicyName = ClientPortalPermissions.MessageTemplates.CreateAndEdit;
        UpdatePolicyName = ClientPortalPermissions.MessageTemplates.CreateAndEdit;
        DeletePolicyName = ClientPortalPermissions.MessageTemplates.Delete;
    }

    [Authorize(ClientPortalPermissions.MessageTemplates.Default)]
    public async Task<MessageTemplateDto> GetMessageTemplateWithAllowedTokenByIdAsync(
        Guid templateId
    )
    {
        var messageTemplate =
            await Repository.FindAsync(x => x.Id == templateId)
            ?? throw new EntityNotFoundException(
                _stringLocalizer["MessageTemplate:NotFoundException"]
            );

        var messageTemplateDto = ObjectMapper.Map<MessageTemplate, MessageTemplateDto>(
            messageTemplate
        );

        var templateTokenList = _messageTokenProvider
            .GetListOfAllowedTokensAsync(_messageTokenProvider.GetTokenGroups(messageTemplateDto))
            .ToList();
        messageTemplateDto.AllowedTokens = templateTokenList;

        return messageTemplateDto;
    }

    public List<string> GetAllowedTokenBySystemNameAsync(string systemName)
    {
        var messageTemplateDto = new MessageTemplateDto
        {
            Name = systemName,
            Subject = string.Empty,
            Body = string.Empty,
        };

        var templateTokenList = _messageTokenProvider
            .GetListOfAllowedTokensAsync(_messageTokenProvider.GetTokenGroups(messageTemplateDto))
            .ToList();

        return templateTokenList;
    }

    [Authorize(ClientPortalPermissions.MessageTemplates.CreateAndEdit)]
    public override async Task<MessageTemplateDto> CreateAsync(
        CreateOrUpdateMessageTemplateDto input
    )
    {
        var messageTemplate = await Repository.FindAsync(x =>
            x.Name.ToUpper() == input.Name.ToUpper()
        );
        if (messageTemplate is not null)
            throw new UserFriendlyException(_stringLocalizer["MessageTemplate:AlreadyExist"]);

        messageTemplate = ObjectMapper.Map<CreateOrUpdateMessageTemplateDto, MessageTemplate>(
            input
        );
        await Repository.InsertAsync(messageTemplate);

        return ObjectMapper.Map<MessageTemplate, MessageTemplateDto>(messageTemplate);
    }

    [Authorize(ClientPortalPermissions.MessageTemplates.CreateAndEdit)]
    public override async Task<MessageTemplateDto> UpdateAsync(
        Guid id,
        CreateOrUpdateMessageTemplateDto input
    )
    {
        var messageTemplate = await Repository.FindAsync(x =>
            x.Name.ToUpper() == input.Name.ToUpper() && x.Id != id
        );

        if (messageTemplate is not null)
            throw new UserFriendlyException(_stringLocalizer["MessageTemplate:AlreadyExist"]);

        messageTemplate = ObjectMapper.Map<CreateOrUpdateMessageTemplateDto, MessageTemplate>(
            input
        );
        await base.UpdateAsync(id, input);

        return ObjectMapper.Map<MessageTemplate, MessageTemplateDto>(messageTemplate);
    }

    [Authorize(ClientPortalPermissions.MessageTemplates.Default)]
    public async Task<List<MessageTemplateDto>> GetMessageTemplatesByNameAsync(
        string messageTemplateName
    )
    {
        if (string.IsNullOrWhiteSpace(messageTemplateName))
            return Enumerable.Empty<MessageTemplateDto>().ToList();

        var query = await Repository.GetQueryableAsync();
        var filteredQuery = query
            .Where(x => x.Name.Equals(messageTemplateName))
            .OrderBy(x => x.Id)
            .Select(x => ObjectMapper.Map<MessageTemplate, MessageTemplateDto>(x));

        var queryResult = await AsyncExecuter.ToListAsync(filteredQuery);

        return queryResult;
    }

    public override async Task<PagedResultDto<MessageTemplateDto>> GetListAsync(
        FilterPagedAndSortedResultRequestDto input
    )
    {
        await CheckGetListPolicyAsync();

        var query = await Repository.GetQueryableAsync();

        if (!string.IsNullOrEmpty(input.Filter))
        {
            input.Filter = input.Filter.Trim();
            query = query.Where(x =>
                x.Subject.Contains(input.Filter) || x.Name.Contains(input.Filter)
            );
        }

        var totalCount = await query.CountAsync();
        var items = await query
            .OrderBy(input.Sorting ?? nameof(MessageTemplate.Name))
            .PageBy(input.SkipCount, input.MaxResultCount)
            .ToListAsync();

        return new PagedResultDto<MessageTemplateDto>(
            totalCount,
            ObjectMapper.Map<List<MessageTemplate>, List<MessageTemplateDto>>(items)
        );
    }

    public List<string> GetMessageTemplateSystemNames()
    {
        return MessageTemplateSystemNames.GetAllSystemNames();
    }
}
