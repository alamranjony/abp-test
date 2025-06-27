using System;
using MAS.FloraFire.ClientPortal.Shared;
using Volo.Abp.Application.Services;

namespace MAS.FloraFire.ClientPortal.TermsCodes;

public interface ITermsCodeAppService
    : ICrudAppService<
        TermsCodeDto,
        Guid,
        FilterPagedAndSortedResultRequestDto,
        CreateUpdateTermsCodeDto
    > { }
