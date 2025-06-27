using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MAS.FloraFire.ClientPortal.Orders;

public interface IOrderSearchRepository
{
    Task<List<OrderSummary>> GetOrderSearchResultsAsync(
        string searchText,
        DateTime filterDateFrom,
        DateTime filterDateTo
    );
}
