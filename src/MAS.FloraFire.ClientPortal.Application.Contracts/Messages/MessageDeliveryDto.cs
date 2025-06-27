using System;
using MAS.FloraFire.ClientPortal.Shops;
using Volo.Abp.Application.Dtos;

namespace MAS.FloraFire.ClientPortal.Messages;

public class MessageDeliveryDto : EntityDto<Guid>
{
    public Guid ShopId { get; set; }
    public Guid MessageId { get; set; }
    public bool IsRead { get; set; }
    public DateTime? ReadTime { get; set; }
    public bool IsSent { get; set; }
    public DateTime? SentTime { get; set; }
    public string? MessageNumber { get; set; }
    public ShopDto Shop { get; set; } = null!;
}
