using MAS.FloraFire.ClientPortal.Values;
using System;
using System.Collections.Generic;

namespace MAS.FloraFire.ClientPortal.Employees
{
    public class EmployeeValueTypeListDto
    {
        public IList<ValueDto> DepartmentList { get; set; } = [];
        public Guid? PreselectedDepartmentId { get; set; }
        public IList<ValueDto> StatusList { get; set; } = [];
        public Guid? PreselectedStatusId { get; set; }
        public IList<ValueDto> ContactRelationList { get; set; } = [];
        public Guid? PreselectedContactRelationId { get; set; }
        public IList<ValueDto> RoleList { get; set; } = [];
        public Guid? PreselectedRoleId { get; set; }
    }
}
