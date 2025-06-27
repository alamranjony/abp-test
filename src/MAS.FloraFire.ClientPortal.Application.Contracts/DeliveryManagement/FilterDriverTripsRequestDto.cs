using System;
using Volo.Abp.Application.Dtos;

namespace MAS.FloraFire.ClientPortal.DeliveryManagement;

public class FilterDriverTripsRequestDto : PagedAndSortedResultRequestDto
{
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public Guid? DriverId { get; set; }
    public TripStatusType? TripStatus { get; set; }
}
