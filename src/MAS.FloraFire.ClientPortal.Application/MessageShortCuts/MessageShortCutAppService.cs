using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Localization;
using MAS.FloraFire.ClientPortal.Permissions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace MAS.FloraFire.ClientPortal.MessageShortCuts
{
    public class MessageShortCutAppService
        : CrudAppService<
            MessageShortCut,
            MessageShortCutDto,
            Guid,
            PagedAndSortedResultRequestDto,
            CreateOrUpdateMessageShortCutDto
        >,
            IMessageShortCutAppService
    {
        private readonly IStringLocalizer<ClientPortalResource> _stringLocalizer;

        public MessageShortCutAppService(
            IRepository<MessageShortCut, Guid> repository,
            IStringLocalizer<ClientPortalResource> stringLocalizer
        )
            : base(repository)
        {
            GetPolicyName = ClientPortalPermissions.MessageShortcuts.Default;
            GetListPolicyName = ClientPortalPermissions.MessageShortcuts.Default;
            CreatePolicyName = ClientPortalPermissions.MessageShortcuts.CreateAndEdit;
            UpdatePolicyName = ClientPortalPermissions.MessageShortcuts.CreateAndEdit;
            DeletePolicyName = ClientPortalPermissions.MessageShortcuts.Delete;
            _stringLocalizer = stringLocalizer;
        }

        public async Task<PagedResultDto<MessageShortCutDto>> GetFilteredListAsync(
            SearchMessageShortCutDto input
        )
        {
            var query = await Repository.GetQueryableAsync();

            if (!input.Filter.IsNullOrWhiteSpace())
            {
                query = query.Where(c =>
                    c.ShortCut.Contains(input.Filter) || c.Description.Contains(input.Filter)
                );
            }
            var totalCount = await query.CountAsync();

            if (input.Sorting.IsNullOrEmpty())
                input.Sorting = $"{nameof(MessageShortCut.ShortCut)} asc";

            query = query
                .OrderByIf<MessageShortCut, IQueryable<MessageShortCut>>(
                    !input.Sorting.IsNullOrWhiteSpace(),
                    input.Sorting
                )
                .PageBy(input.SkipCount, input.MaxResultCount);
            var queryResult = await AsyncExecuter.ToListAsync(query);

            var messageShortCutDtos = queryResult
                .Select(x =>
                {
                    var messageShortCutDto = ObjectMapper.Map<MessageShortCut, MessageShortCutDto>(
                        x
                    );
                    return messageShortCutDto;
                })
                .ToList();

            return new PagedResultDto<MessageShortCutDto>(totalCount, messageShortCutDtos);
        }

        public async Task<ListResultDto<MessageShortCutDto>> GetAllListAsync()
        {
            var shourtCutsQueryable = await Repository.GetQueryableAsync();
            var shortCuts = await AsyncExecuter.ToListAsync(
                shourtCutsQueryable.AsNoTracking().OrderBy(c => c.ShortCut)
            );

            return new ListResultDto<MessageShortCutDto>(
                ObjectMapper.Map<List<MessageShortCut>, List<MessageShortCutDto>>(shortCuts)
            );
        }

        public override async Task<MessageShortCutDto> CreateAsync(
            CreateOrUpdateMessageShortCutDto input
        )
        {
            await CheckCreatePolicyAsync();

            var existingShortCut = await Repository.FirstOrDefaultAsync(c =>
                c.ShortCut == input.ShortCut
            );
            if (existingShortCut != null)
                throw new UserFriendlyException(_stringLocalizer["MessageShortCut.AlreadyExist"]);

            await base.CreateAsync(input);
            return ObjectMapper.Map<CreateOrUpdateMessageShortCutDto, MessageShortCutDto>(input);
        }

        public override async Task<MessageShortCutDto> UpdateAsync(
            Guid id,
            CreateOrUpdateMessageShortCutDto input
        )
        {
            await CheckUpdatePolicyAsync();

            var existingShortCut = await Repository.FirstOrDefaultAsync(c =>
                c.ShortCut == input.ShortCut && c.Id != id
            );
            if (existingShortCut != null)
                throw new UserFriendlyException(_stringLocalizer["MessageShortCut.AlreadyExist"]);

            await base.UpdateAsync(id, input);
            return ObjectMapper.Map<CreateOrUpdateMessageShortCutDto, MessageShortCutDto>(input);
        }

        public override async Task<PagedResultDto<MessageShortCutDto>> GetListAsync(
            PagedAndSortedResultRequestDto input
        )
        {
            await CheckGetListPolicyAsync();

            var query = await Repository.GetQueryableAsync();
            query = query.OrderBy(c => c.ShortCut).ThenBy(c => c.Description);
            var queryResult = await AsyncExecuter.ToListAsync(query);
            var messageShortcuts = ObjectMapper.Map<
                List<MessageShortCut>,
                List<MessageShortCutDto>
            >(queryResult);
            return new PagedResultDto<MessageShortCutDto>(messageShortcuts.Count, messageShortcuts);
        }
    }
}
