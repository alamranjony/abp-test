using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Shared;
using Volo.Abp.Application.Services;

namespace MAS.FloraFire.ClientPortal.Trips;

public interface ITripAppService
    : ICrudAppService<TripDto, Guid, FilterPagedAndSortedResultRequestDto, CreateUpdateTripDto>
{
    Task CheckOutTripAsync(Guid tripId);
    Task CompleteTripAsync(Guid tripId);
    Task<List<Guid>> GetTripSubOrderIdsByTripIdAsync(Guid tripId);
}
