using System;
using System.Collections.Generic;
using MAS.FloraFire.ClientPortal.Common;
using MAS.FloraFire.ClientPortal.Stores;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Identity;

namespace MAS.FloraFire.ClientPortal.Messages;

public class MessageDto : AuditedEntityDto<Guid>
{
    public Guid StoreId { get; set; }
    public Guid? SendingUserId { get; set; }
    public WireService WireService { get; set; }
    public int MessageTypeId { get; set; }
    public string Content { get; set; } = string.Empty;
    public bool IsOutgoing { get; set; }
    public string? SubOrderNumber { get; set; }
    public StoreDto Store { get; set; } = null!;
    public IdentityUserDto? SendingUser { get; set; }
    public IList<MessageDeliveryDto> MessageDeliveries { get; set; } = [];
}
