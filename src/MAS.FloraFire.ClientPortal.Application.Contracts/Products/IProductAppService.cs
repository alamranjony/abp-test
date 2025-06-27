using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Orders;
using MAS.FloraFire.ClientPortal.Pictures;
using Volo.Abp.Application.Services;

namespace MAS.FloraFire.ClientPortal.Products
{
    public interface IProductAppService
        : ICrudAppService<ProductDto, Guid, GetProductListDto, CreateUpdateProductDto>
    {
        Task UpdateProductStockAsync(
            List<ProductStockDto> productStockDtos,
            OrderStatus orderStatus,
            int currentQuantityForSubOrder = 0
        );
        Task<List<ProductStockDto>> GetRecipeProductStockListAsync(
            ProductStockDto productStockDto,
            int currentQuantityForSubOrder = 0
        );
        Task<List<ProductStockDto>> PrepareProductStockDtoList(
            List<SubOrderDto> subOrders,
            int currentQuantity = 0
        );
        Task<ProductDto> GetProductByIdAsync(Guid id, PictureSizeType pictureSizeType);
        Task<List<ProductDto>> GetProductsByProductIdsAsync(
            List<Guid> productIds,
            PictureSizeType pictureSizeType
        );
    }
}
