using System;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;

namespace MAS.FloraFire.ClientPortal.IdentitySessions;

public interface IIdentitySessionAppService
    : ICrudAppService<IdentitySessionDto, Guid, PagedAndSortedResultRequestDto> { }
