using System;
using Volo.Abp.Application.Dtos;

namespace MAS.FloraFire.ClientPortal.Orders;

public class LockedOrderDto : EntityDto<Guid>
{
    public required int OrderNumber { get; set; }
    public required string StoreCode { get; set; }
    public required string StoreName { get; set; }
    public required string AssignedUserName { get; set; }
    public required DateTime AssignedTime { get; set; }
}
