using System;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Localization;
using MAS.FloraFire.ClientPortal.Permissions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace MAS.FloraFire.ClientPortal.SmsHistories
{
    [RemoteService(isEnabled: true)]
    public class SmsHistoryAppService
        : CrudAppService<
            SmsHistory,
            SmsHistoryDto,
            Guid,
            SmsHistoryFilterDto,
            CreateUpdateSmsHistoryDto
        >,
            ISmsHistoryAppService
    {
        public SmsHistoryAppService(
            IRepository<SmsHistory, Guid> repository,
            IStringLocalizer<ClientPortalResource> localizer
        )
            : base(repository) { }

        [Authorize(ClientPortalPermissions.SmsHistories.Default)]
        public override async Task<PagedResultDto<SmsHistoryDto>> GetListAsync(
            SmsHistoryFilterDto input
        )
        {
            var smsHistoryQuery = await Repository.GetQueryableAsync();

            if (!input.Filter.IsNullOrWhiteSpace())
            {
                smsHistoryQuery = smsHistoryQuery.Where(s =>
                    s.RecipientNumber.Contains(input.Filter)
                );
            }

            if (input.Status != null)
            {
                smsHistoryQuery = smsHistoryQuery.Where(s => s.Status == input.Status);
            }

            var totalCount = await smsHistoryQuery.CountAsync();

            smsHistoryQuery = smsHistoryQuery
                .OrderByIf<SmsHistory, IQueryable<SmsHistory>>(
                    !input.Sorting.IsNullOrWhiteSpace(),
                    input.Sorting
                )
                .PageBy(input.SkipCount, input.MaxResultCount);

            var queryResult = await AsyncExecuter.ToListAsync(smsHistoryQuery);

            var smsHistoryDtos = queryResult
                .Select(x =>
                {
                    var smsHistoryDto = ObjectMapper.Map<SmsHistory, SmsHistoryDto>(x);
                    return smsHistoryDto;
                })
                .ToList();

            return new PagedResultDto<SmsHistoryDto>(totalCount, smsHistoryDtos);
        }

        [RemoteService(isEnabled: false)]
        public override async Task<SmsHistoryDto> CreateAsync(CreateUpdateSmsHistoryDto input)
        {
            return await base.CreateAsync(input);
        }

        [RemoteService(isEnabled: false)]
        public override async Task DeleteAsync(Guid id)
        {
            await base.DeleteAsync(id);
        }

        [RemoteService(isEnabled: false)]
        public override async Task<SmsHistoryDto> UpdateAsync(
            Guid id,
            CreateUpdateSmsHistoryDto input
        )
        {
            return await base.UpdateAsync(id, input);
        }

        [RemoteService(isEnabled: false)]
        public override async Task<SmsHistoryDto> GetAsync(Guid id)
        {
            return await base.GetAsync(id);
        }
    }
}
