using System;
using System.Collections.Generic;
using MAS.FloraFire.ClientPortal.Values;

namespace MAS.FloraFire.ClientPortal.GiftCards;

public class GiftCardValueTypeListDto
{
    public IList<ValueDto> ReasonList { get; set; } = [];
    public Guid? PreselectedReasonId { get; set; }
}
