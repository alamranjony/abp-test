using System.Collections.Generic;

namespace MAS.FloraFire.ClientPortal.Customers;

public class CustomerImportResponseDto
{
    public int ProcessedCustomers { get; set; }
    public int FailedImport { get; set; }
    public List<ImportCustomerDto> FailedCustomerList { get; set; } = new();
}
