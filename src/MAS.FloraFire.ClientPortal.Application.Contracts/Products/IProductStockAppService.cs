using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Orders;
using Volo.Abp.Application.Services;

namespace MAS.FloraFire.ClientPortal.Products;

public interface IProductStockAppService : IApplicationService
{
    Task<ProductStockDto> GetProductStockByProductAndStoreIdAsync(
        Guid productId,
        Guid? storeId = null
    );
    Task<List<ProductStockDto>> GetAllStoreWiseProductStocksAsync(Guid productId);
    Task<List<ProductStockDto>> GetProductStocksByProductIdsAsync(
        List<Guid> productIds,
        Guid? storeId = null
    );
    Task<List<AdjustProductStockDto>> PrepareProductStockAdjustmentDtoList(
        List<SubOrderDto> subOrders,
        int currentQuantity = 0
    );

    Task UpdateProductStockAsync(
        List<AdjustProductStockDto> adjustProductStockDtos,
        OrderStatus? orderStatus = null,
        DesignStatus? designStatus = null
    );

    Task<bool> CheckValidProductStockAsync(Guid productId, int quantity, Guid? subOrderId = null);
}
