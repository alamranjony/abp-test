using System;
using Volo.Abp.Application.Dtos;

namespace MAS.FloraFire.ClientPortal.Values;

public class ValuePagedAndSortedResultRequestDto : PagedAndSortedResultRequestDto
{
    public Guid? ValueTypeId { get; set; }
}
