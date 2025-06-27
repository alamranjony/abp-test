using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Shared;
using Volo.Abp.Application.Services;

namespace MAS.FloraFire.ClientPortal.Vehicles;

public interface IVehicleAppService
    : ICrudAppService<
        VehicleDto,
        Guid,
        FilterPagedAndSortedResultRequestDto,
        CreateUpdateVehicleDto
    >
{
    Task<VehicleDto> GetVehicleByLicenseNoAsync(string linceseNo);
    Task<IList<VehicleDto>> GetVehicleListAsync();
}
