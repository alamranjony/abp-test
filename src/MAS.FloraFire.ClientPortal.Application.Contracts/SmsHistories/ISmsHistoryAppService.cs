using System;
using Volo.Abp.Application.Services;

namespace MAS.FloraFire.ClientPortal.SmsHistories
{
    public interface ISmsHistoryAppService
        : ICrudAppService<SmsHistoryDto, Guid, SmsHistoryFilterDto, CreateUpdateSmsHistoryDto> { }
}
