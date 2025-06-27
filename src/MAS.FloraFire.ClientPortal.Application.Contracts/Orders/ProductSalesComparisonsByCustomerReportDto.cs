using System.Collections.Generic;

namespace MAS.FloraFire.ClientPortal.Orders;

public class ProductSalesComparisonsByCustomerReportDto
{
    public List<SubOrderControlListDto> Orders { get; set; } = [];
    public List<SubOrderControlListDto> NewCustomerSales { get; set; } = [];
    public List<SubOrderControlListDto> ExistingCustomerSales { get; set; } = [];
}
