using System;

namespace MAS.FloraFire.ClientPortal.ValueTypeSettings.Products
{
    public class ProductSettingsDto
    {
        public Guid? ProductType { get; set; }
        public Guid? Department { get; set; }
        public Guid? CareCode { get; set; }
    }
}
