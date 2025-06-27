using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using MAS.FloraFire.ClientPortal.Common;

namespace MAS.FloraFire.ClientPortal.Messages;

public class SendMessageDto
{
    public WireService WireService { get; set; }

    [Required]
    public string Content { get; set; } = null!;
    public List<Guid> ReceivingShopIds { get; set; } = [];
}
