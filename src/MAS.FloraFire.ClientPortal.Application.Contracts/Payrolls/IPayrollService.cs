using MAS.FloraFire.ClientPortal.CheckInOuts;
using System;
using Volo.Abp.Application.Services;

namespace MAS.FloraFire.ClientPortal.Payrolls
{
    public interface IPayrollService : ICrudAppService<CheckInOutDto, Guid, GetCheckInOutListDto, CreateUpdateCheckInOutDto> { }
}
