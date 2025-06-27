using System;
using System.ComponentModel.DataAnnotations;

namespace MAS.FloraFire.ClientPortal.ValueTypeSettings.GiftCards;

public class CreateUpdateGiftCardSettingsDto
{
    [Required]
    public Guid Reason { get; set; }
}
