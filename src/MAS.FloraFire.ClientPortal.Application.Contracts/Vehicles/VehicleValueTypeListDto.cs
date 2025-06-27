using System;
using System.Collections.Generic;
using MAS.FloraFire.ClientPortal.Values;

namespace MAS.FloraFire.ClientPortal.Vehicles;

public class VehicleValueTypeListDto
{
    public IList<ValueDto> StatusList { get; set; } = [];
    public Guid? PreselectedStatusId { get; set; }
}
