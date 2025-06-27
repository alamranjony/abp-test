using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Permissions;
using MAS.FloraFire.ClientPortal.Shared;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace MAS.FloraFire.ClientPortal.SmsTemplates
{
    public class SmsTemplateService
        : CrudAppService<
            SmsTemplate,
            SmsTemplateDto,
            Guid,
            FilterPagedAndSortedResultRequestDto,
            CreateUpdateSmsTemplateDto
        >,
            ISmsTemplateService
    {
        #region ctor
        public SmsTemplateService(IRepository<SmsTemplate, Guid> repository)
            : base(repository)
        {
            GetPolicyName = ClientPortalPermissions.SmsTemplates.Default;
            GetListPolicyName = ClientPortalPermissions.SmsTemplates.Default;
            CreatePolicyName = ClientPortalPermissions.SmsTemplates.CreateAndEdit;
            UpdatePolicyName = ClientPortalPermissions.SmsTemplates.CreateAndEdit;
            DeletePolicyName = ClientPortalPermissions.SmsTemplates.Delete;
        }
        #endregion

        #region methods
        public async override Task<PagedResultDto<SmsTemplateDto>> GetListAsync(
            FilterPagedAndSortedResultRequestDto input
        )
        {
            await CheckGetListPolicyAsync();
            var query = await Repository.GetQueryableAsync();
            if (!input.Filter.IsNullOrWhiteSpace())
            {
                query = query.Where(e =>
                    e.SystemName.Contains(input.Filter) || e.DisplayName.Contains(input.Filter)
                );
            }

            var totalCount = await query.CountAsync();
            var items = await query
                .OrderBy(input.Sorting ?? nameof(SmsTemplate.CreationTime))
                .PageBy(input.SkipCount, input.MaxResultCount)
                .ToListAsync();

            return new PagedResultDto<SmsTemplateDto>(
                totalCount,
                ObjectMapper.Map<List<SmsTemplate>, List<SmsTemplateDto>>(items)
            );
        }

        public override async Task<SmsTemplateDto> CreateAsync(CreateUpdateSmsTemplateDto input)
        {
            await CheckCreatePolicyAsync();
            input.SystemName = input.SystemName.Replace(" ", string.Empty);
            return await base.CreateAsync(input);
        }

        public async Task<bool> IsSystemNameExist(string systemName)
        {
            await CheckGetPolicyAsync();
            systemName = systemName.Replace(" ", string.Empty);
            var query = await Repository.GetQueryableAsync();
            query = query.Where(e => e.SystemName == systemName);
            var item = await query.FirstOrDefaultAsync();
            return item is not null;
        }

        public async Task<SmsTemplateDto?> GetSmsTemplateBySystemName(string systemName)
        {
            var query = await Repository.GetQueryableAsync();
            var smsTemplate = await query.FirstOrDefaultAsync(s => s.SystemName == systemName);

            if (smsTemplate == null)
            {
                return null;
            }

            return ObjectMapper.Map<SmsTemplate, SmsTemplateDto>(smsTemplate);
        }

        public async Task<List<SmsTemplateDto>> GetTemplateLookupAsync()
        {
            var query = await Repository.GetQueryableAsync();
            var smsTemplatesList = await query.ToListAsync();

            return ObjectMapper.Map<List<SmsTemplate>, List<SmsTemplateDto>>(smsTemplatesList);
        }
        #endregion
    }
}
