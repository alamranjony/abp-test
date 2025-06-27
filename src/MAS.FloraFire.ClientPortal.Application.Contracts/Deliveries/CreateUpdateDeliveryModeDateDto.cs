using System;
using System.ComponentModel.DataAnnotations;

namespace MAS.FloraFire.ClientPortal.Deliveries;

public class CreateUpdateDeliveryModeDateDto
{
    public Guid? Id { get; set; }
    [Required]
    public Guid DeliveryModeId { get; set; }
    [Required]
    public DateTime DeliveryDate { get; set; }
    public DateTime? DeliveryDateRangeTo { get; set; }
}
