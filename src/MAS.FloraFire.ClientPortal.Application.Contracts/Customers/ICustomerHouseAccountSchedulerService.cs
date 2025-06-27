using System;
using System.Threading.Tasks;

namespace MAS.FloraFire.ClientPortal.Customers;

public interface ICustomerHouseAccountSchedulerService
{
    Task ProcessAsync(DateTime executionTimeInUtc, TimeZoneInfo tenantTimeZone);
}
