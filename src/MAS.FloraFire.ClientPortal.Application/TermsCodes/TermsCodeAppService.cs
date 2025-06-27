using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Permissions;
using MAS.FloraFire.ClientPortal.Shared;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace MAS.FloraFire.ClientPortal.TermsCodes;

public class TermsCodeAppService
    : CrudAppService<
        TermsCode,
        TermsCodeDto,
        Guid,
        FilterPagedAndSortedResultRequestDto,
        CreateUpdateTermsCodeDto
    >,
        ITermsCodeAppService
{
    public TermsCodeAppService(IRepository<TermsCode, Guid> repository)
        : base(repository)
    {
        GetPolicyName = ClientPortalPermissions.TermsCode.Default;
        GetListPolicyName = ClientPortalPermissions.TermsCode.Default;
        CreatePolicyName = ClientPortalPermissions.TermsCode.CreateAndEdit;
        UpdatePolicyName = ClientPortalPermissions.TermsCode.CreateAndEdit;
        DeletePolicyName = ClientPortalPermissions.TermsCode.Delete;
    }

    public async Task<List<TermsCodeDto>> GetAllTermsCodesAsync()
    {
        var termsCodeQuery = await Repository.GetQueryableAsync();

        var termsCodeDtos = await termsCodeQuery
            .Select(x => ObjectMapper.Map<TermsCode, TermsCodeDto>(x))
            .ToListAsync();

        return termsCodeDtos;
    }
}
