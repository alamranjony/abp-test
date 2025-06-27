using System.Collections.Generic;

namespace MAS.FloraFire.ClientPortal.Products
{
    public class ProductImportResponseDto
    {
        public int ProcessedProducts { get; set; }
        public int FailedImport { get; set; }
        public List<ImportProductDto>? FailedProductList { get; set; }
    }
}
