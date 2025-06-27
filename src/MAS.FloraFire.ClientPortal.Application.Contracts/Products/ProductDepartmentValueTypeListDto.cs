using System;
using System.Collections.Generic;
using MAS.FloraFire.ClientPortal.Values;

namespace MAS.FloraFire.ClientPortal.Products;

public class ProductDepartmentValueTypeListDto
{
    public IList<ValueDto> DepartmentList { get; set; } = [];
    public Guid? PreselectedDepartmentId { get; set; }
}
