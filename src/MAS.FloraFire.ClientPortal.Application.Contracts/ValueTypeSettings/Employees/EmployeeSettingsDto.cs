using System;

namespace MAS.FloraFire.ClientPortal.ValueTypeSettings.Employees
{
    public class EmployeeSettingsDto
    {
        public Guid? Status { get; set; }
        public Guid? Department { get; set; }
        public Guid? Role { get; set; }
        public Guid? ContactPersonRelation { get; set; }
    }
}
