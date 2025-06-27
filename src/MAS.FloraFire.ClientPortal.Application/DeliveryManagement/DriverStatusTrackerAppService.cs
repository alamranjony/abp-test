using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace MAS.FloraFire.ClientPortal.DeliveryManagement;

public class DriverStatusTrackerAppService
    : CrudAppService<
        DriverStatusTracker,
        DriverStatusTrackerDto,
        Guid,
        PagedAndSortedResultRequestDto,
        CreateUpdateDriverStatusTrackerDto
    >,
        IDriverStatusTrackerAppService
{
    public DriverStatusTrackerAppService(IRepository<DriverStatusTracker, Guid> repository)
        : base(repository) { }

    public async Task<DriverAvailabilitySummaryDto> GetDriverAvailabilitySummaryAsync()
    {
        var query = await Repository.GetQueryableAsync();
        var driverStatuses = await query
            .GroupBy(d => d.DriverStatus)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToListAsync();

        var summary = new DriverAvailabilitySummaryDto();

        foreach (var driverStatus in driverStatuses)
        {
            switch (driverStatus.Status)
            {
                case DriverStatusType.Available:
                    summary.DriverAvailableCount = driverStatus.Count;
                    break;
                case DriverStatusType.In:
                    summary.DriverInCount = driverStatus.Count;
                    break;
                case DriverStatusType.Out:
                    summary.DriverOutCount = driverStatus.Count;
                    break;
            }
        }

        return summary;
    }
}
