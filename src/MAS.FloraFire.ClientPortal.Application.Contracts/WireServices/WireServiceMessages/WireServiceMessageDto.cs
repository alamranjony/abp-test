using System;
using System.Collections.Generic;
using MAS.FloraFire.ClientPortal.Common;
using Volo.Abp.Application.Dtos;

namespace MAS.FloraFire.ClientPortal.WireServices.WireServiceMessages;

public class WireServiceMessageDto : EntityDto<Guid>
{
    public WireService WireService { get; set; }
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
    public DateType DateType { get; set; }
    public decimal MinAmount { get; set; }
    public decimal MaxAmount { get; set; }
    public string Message { get; set; } = string.Empty;
    public Guid StoreId { get; set; }
    public int MessageType { get; set; }
    public List<string> ShopCodes { get; set; } = [];

    public BloomNetMessageType? BloomNetMessageType { get; set; }
    public MasDirectMessageType? MasDirectMessageType { get; set; }
    public TelefloraMessageType? TelefloraMessageType { get; set; }
    public FTDMessageType? FTDMessageType { get; set; }
    public FSNMessageType? FSNMessageType { get; set; }
}
