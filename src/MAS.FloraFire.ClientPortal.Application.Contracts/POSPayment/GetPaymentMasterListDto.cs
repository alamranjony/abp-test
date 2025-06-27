using System;
using Volo.Abp.Application.Dtos;

namespace MAS.FloraFire.ClientPortal.POSPayment;

public class GetPaymentMasterListDto : PagedAndSortedResultRequestDto
{
    public string? Filter { get; set; }
    public Guid? CustomerId { get; set; }
}
