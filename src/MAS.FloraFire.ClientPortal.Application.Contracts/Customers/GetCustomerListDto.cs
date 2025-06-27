using MAS.FloraFire.ClientPortal.Orders;
using MAS.FloraFire.ClientPortal.Shared;

namespace MAS.FloraFire.ClientPortal.Customers;

public class GetCustomerListDto : FilterPagedAndSortedResultRequestDto
{
    public OrderType? OrderType { get; set; }
}
