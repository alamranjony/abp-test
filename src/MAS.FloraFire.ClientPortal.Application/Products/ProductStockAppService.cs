using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.CorporateSettings;
using MAS.FloraFire.ClientPortal.Localization;
using MAS.FloraFire.ClientPortal.Orders;
using MAS.FloraFire.ClientPortal.ProductRecipes;
using MAS.FloraFire.ClientPortal.Services;
using MAS.FloraFire.ClientPortal.Stores;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Volo.Abp;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.SettingManagement;

namespace MAS.FloraFire.ClientPortal.Products;

public class ProductStockAppService : ApplicationService, IProductStockAppService
{
    private readonly IRepository<Product, Guid> _productRepository;
    private readonly IRepository<SubOrder, Guid> _subOrderRepository;
    private readonly IRepository<ProductStoreMap, Guid> _productStoreMapRepository;
    private readonly IRepository<Store, Guid> _storeRepository;
    private readonly IStringLocalizer<ClientPortalResource> _stringLocalizer;
    private readonly IRepository<ProductRecipe, Guid> _productRecipeRepository;
    private readonly ISettingManager _settingManager;
    private readonly Lazy<Task<StoreDto>> _lazyStoreContextService;
    private readonly ICorporateSettingAppService _corporateSettingAppService;

    public ProductStockAppService(
        IRepository<ProductStoreMap, Guid> productStoreMapRepository,
        IRepository<Store, Guid> storeRepository,
        IRepository<Product, Guid> productRepository,
        IStringLocalizer<ClientPortalResource> stringLocalizer,
        IRepository<ProductRecipe, Guid> productRecipeRepository,
        ISettingManager settingManager,
        IRepository<SubOrder, Guid> subOrderRepository,
        IStoreContextService storeContextService,
        ICorporateSettingAppService corporateSettingAppService
    )
    {
        _productStoreMapRepository = productStoreMapRepository;
        _storeRepository = storeRepository;
        _productRepository = productRepository;
        _stringLocalizer = stringLocalizer;
        _productRecipeRepository = productRecipeRepository;
        _settingManager = settingManager;
        _subOrderRepository = subOrderRepository;
        _lazyStoreContextService = new Lazy<Task<StoreDto>>(
            storeContextService.GetCurrentStoreOrThrowAsync
        );
        _corporateSettingAppService = corporateSettingAppService;
    }

    private Task<StoreDto> GetCurrentStoreAsync() => _lazyStoreContextService.Value;

    public async Task<List<ProductStockDto>> GetAllStoreWiseProductStocksAsync(Guid productId)
    {
        var productStoreMapQuery = await _productStoreMapRepository.GetQueryableAsync();
        var storeQuery = await _storeRepository.GetQueryableAsync();

        var query =
            from productStoreMap in productStoreMapQuery
            join store in storeQuery on productStoreMap.StoreId equals store.Id
            where productStoreMap.ProductId == productId
            select new ProductStockDto
            {
                ProductId = productStoreMap.ProductId,
                OnHandQuantity = productStoreMap.OnHandQuantity,
                OnOrderQuantity = productStoreMap.OnOrderQuantity,
                StoreId = productStoreMap.StoreId,
                StoreName = store.StoreName,
            };

        var productStocks = await query.AsNoTracking().ToListAsync();

        return productStocks;
    }

    public async Task UpdateProductStockByStoreIdAsync(
        Guid storeId,
        UpdateProductStockDto updateProductStockDto
    )
    {
        var productStoreMap = await _productStoreMapRepository.FindAsync(x =>
            x.StoreId == storeId && x.ProductId == updateProductStockDto.ProductId
        );

        if (productStoreMap == null)
            throw new EntityNotFoundException(typeof(ProductStoreMap), storeId);

        productStoreMap.OnHandQuantity = updateProductStockDto.OnHandQuantity;
        productStoreMap.OnOrderQuantity = updateProductStockDto.OnOrderQuantity;

        await _productStoreMapRepository.UpdateAsync(productStoreMap);
    }

    public async Task<ProductStockDto> GetProductStockByProductAndStoreIdAsync(
        Guid productId,
        Guid? storeId = null
    )
    {
        var productStoreMapQuery = await _productStoreMapRepository.GetQueryableAsync();
        var productQuery = await _productRepository.GetQueryableAsync();

        var productStockDto = await productQuery
            .AsNoTracking()
            .Select(x => new ProductStockDto
            {
                ProductId = x.Id,
                OnHandQuantity = x.OnHandQuantity,
                OnOrderQuantity = x.OnOrderQuantity,
                IsOutOfStockSalesEnabled = x.IsOutOfStockSalesEnabled,
                StoreId = x.StoreId,
            })
            .FirstOrDefaultAsync(x => x.ProductId == productId);

        if (productStockDto == null)
            throw new EntityNotFoundException(typeof(Product), storeId);

        if (storeId != null)
        {
            var productStoreWiseStockDto = await productStoreMapQuery
                .AsNoTracking()
                .Select(x => new ProductStockDto
                {
                    ProductId = x.ProductId,
                    OnHandQuantity = x.OnHandQuantity,
                    OnOrderQuantity = x.OnOrderQuantity,
                    StoreId = x.StoreId,
                })
                .FirstOrDefaultAsync(x => x.StoreId == storeId && x.ProductId == productId);

            if (productStoreWiseStockDto == null)
                throw new UserFriendlyException(
                    _stringLocalizer["Product:ProductNotConfiguredForStore"]
                );

            productStoreWiseStockDto.IsOutOfStockSalesEnabled =
                productStockDto.IsOutOfStockSalesEnabled;

            return productStoreWiseStockDto;
        }

        return productStockDto;
    }

    public async Task<List<ProductStockDto>> GetProductStocksByProductIdsAsync(
        List<Guid> productIds,
        Guid? storeId = null
    )
    {
        var productStoreMapQuery = await _productStoreMapRepository.GetQueryableAsync();
        var productQuery = await _productRepository.GetQueryableAsync();

        var products = await productQuery
            .AsNoTracking()
            .Where(x => productIds.Contains(x.Id))
            .ToListAsync();

        if (storeId == null)
        {
            return products
                .Select(x => new ProductStockDto
                {
                    ProductId = x.Id,
                    OnHandQuantity = x.OnHandQuantity,
                    OnOrderQuantity = x.OnOrderQuantity,
                    IsOutOfStockSalesEnabled = x.IsOutOfStockSalesEnabled,
                })
                .ToList();
        }

        var productStockDtos = await productStoreMapQuery
            .AsNoTracking()
            .Where(x => x.StoreId == storeId && productIds.Contains(x.ProductId))
            .Select(x => new ProductStockDto
            {
                ProductId = x.ProductId,
                OnHandQuantity = x.OnHandQuantity,
                OnOrderQuantity = x.OnOrderQuantity,
                StoreId = x.StoreId,
            })
            .ToListAsync();

        productStockDtos.ForEach(x =>
        {
            var product = products.FirstOrDefault(p => p.Id == x.ProductId);
            x.IsOutOfStockSalesEnabled = product?.IsOutOfStockSalesEnabled ?? false;
        });
        return productStockDtos;
    }

    public async Task<List<AdjustProductStockDto>> PrepareProductStockAdjustmentDtoList(
        List<SubOrderDto> subOrders,
        int currentQuantity = 0
    )
    {
        var productIds = subOrders
            .Where(x => x.ProductId.HasValue)
            .Select(s => s.ProductId!.Value)
            .ToHashSet();

        var products = await _productRepository.GetListAsync(x => productIds.Contains(x.Id));

        subOrders = subOrders
            .Where(x => products.Exists(y => y.Id == x.ProductId && y.IsTrackingInventoryEnabled))
            .ToList();

        var isRecipeManagedAsBundle = await IsRecipeManagedAsBundle();
        var productStockAdjustmentDtos = new List<AdjustProductStockDto>();

        ProcessNonRecipeOrRecipeMangedAsSingleProductStocks(
            productStockAdjustmentDtos,
            subOrders,
            products,
            isRecipeManagedAsBundle,
            currentQuantity
        );

        await ProcessRecipeMangedAsBundleProductStocksAsync(
            productStockAdjustmentDtos,
            subOrders,
            products,
            isRecipeManagedAsBundle,
            currentQuantity
        );

        return productStockAdjustmentDtos
            .GroupBy(dto => dto.ProductId)
            .Select(group => new AdjustProductStockDto
            {
                ProductId = group.Key,
                Quantity = group.Sum(dto => dto.Quantity),
            })
            .ToList();
    }

    private void ProcessNonRecipeOrRecipeMangedAsSingleProductStocks(
        List<AdjustProductStockDto> productStockAdjustmentDtos,
        List<SubOrderDto> subOrders,
        List<Product> products,
        bool isRecipeManagedAsBundle,
        int currentQuantity
    )
    {
        var productLookup = products.ToDictionary(p => p.Id, p => p);

        foreach (var subOrder in subOrders)
        {
            if (subOrder.ProductId == null)
                continue;

            if (!productLookup.TryGetValue(subOrder.ProductId.Value, out var product))
            {
                throw new UserFriendlyException(
                    _stringLocalizer["Products:ProductNotFoundException"]
                );
            }

            if (!product.IsTrackingInventoryEnabled)
                continue;

            var isNonRecipeProduct = product.HasRecipes is null or false;
            var isRecipeManagedAsSingle =
                product.HasRecipes != null
                && product.HasRecipes == true
                && !isRecipeManagedAsBundle;

            if (isNonRecipeProduct || isRecipeManagedAsSingle)
            {
                productStockAdjustmentDtos.Add(
                    new AdjustProductStockDto
                    {
                        ProductId = product.Id,
                        Quantity = subOrder.Qty - currentQuantity,
                    }
                );
            }
        }
    }

    private async Task ProcessRecipeMangedAsBundleProductStocksAsync(
        List<AdjustProductStockDto> productStockAdjustmentDtos,
        List<SubOrderDto> subOrders,
        List<Product> products,
        bool isRecipeManagedAsBundle,
        int currentQuantity
    )
    {
        var recipies = products
            .Where(x => x.HasRecipes.HasValue && x.HasRecipes.Value && isRecipeManagedAsBundle)
            .ToList();

        if (!recipies.Any())
            return;

        var recipieIds = recipies.Select(x => x.Id).ToList();

        var recipieProductQuery = await _productRecipeRepository.GetQueryableAsync();
        var productQuery = await _productRepository.GetQueryableAsync();
        var recipieProductConfigs = await (
            from product in productQuery
            join recipieProduct in recipieProductQuery on product.Id equals recipieProduct.ProductId
            where
                product.IsTrackingInventoryEnabled
                && recipieIds.Contains(recipieProduct.MasterProductId)
            select new { Product = product, RecipieProduct = recipieProduct }
        )
            .AsNoTracking()
            .ToListAsync();

        var productLookup = products.ToDictionary(p => p.Id, p => p);
        foreach (var subOrder in subOrders)
        {
            if (subOrder.ProductId == null)
                continue;

            if (!productLookup.TryGetValue(subOrder.ProductId.Value, out var product))
            {
                throw new UserFriendlyException(
                    _stringLocalizer["Products:ProductNotFoundException"]
                );
            }

            if (!product.HasRecipes.HasValue || !product.HasRecipes.Value)
                continue;

            var localProductStockAdjustmentDtos = recipieProductConfigs
                .Where(x => x.RecipieProduct.MasterProductId == product.Id)
                .Select(x => new AdjustProductStockDto
                {
                    ProductId = x.RecipieProduct.ProductId,
                    Quantity =
                        subOrder.Qty * x.RecipieProduct.Quantity
                        - currentQuantity * x.RecipieProduct.Quantity,
                })
                .ToList();

            productStockAdjustmentDtos.AddRange(localProductStockAdjustmentDtos);
        }
    }

    private async Task<bool> IsRecipeManagedAsBundle()
    {
        var productRecipeManageType = await _settingManager.GetOrNullForCurrentTenantAsync(
            Settings.CorporateSettings.RecipeInventoryManageType
        );

        return productRecipeManageType
            == RecipeInventoryManageType.RecipeAsBundleProduct.ToString();
    }

    public async Task UpdateProductStockAsync(
        List<AdjustProductStockDto> adjustProductStockDtos,
        OrderStatus? orderStatus = null,
        DesignStatus? designStatus = null
    )
    {
        var productIds = adjustProductStockDtos.Select(p => p.ProductId).ToList();

        var inventoryTrackingType =
            await _corporateSettingAppService.GetInventoryTrackingLevelSettingAsync();

        if (inventoryTrackingType == InventoryTrackingType.StoreLevel)
        {
            var store = await GetCurrentStoreAsync();
            var productStoreMapQuery = await _productStoreMapRepository.GetQueryableAsync();
            var productStoreMaps = await productStoreMapQuery
                .Where(x => x.StoreId == store.Id && productIds.Contains(x.ProductId))
                .ToDictionaryAsync(x => x.ProductId);

            var updatedProductList = new List<ProductStoreMap>();

            foreach (var stock in adjustProductStockDtos)
            {
                if (!productStoreMaps.TryGetValue(stock.ProductId, out var productStoreMap))
                    continue;

                CalculateProductStock(productStoreMap, stock.Quantity, orderStatus, designStatus);
                updatedProductList.Add(productStoreMap);
            }

            await _productStoreMapRepository.UpdateManyAsync(updatedProductList);
        }
        else
        {
            var productQuery = await _productRepository.GetQueryableAsync();
            var products = await productQuery
                .Where(x => productIds.Contains(x.Id))
                .ToDictionaryAsync(x => x.Id);

            var updatedProductList = new List<Product>();

            foreach (var stock in adjustProductStockDtos)
            {
                if (!products.TryGetValue(stock.ProductId, out var product))
                    continue;

                CalculateProductStock(product, stock.Quantity, orderStatus, designStatus);
                updatedProductList.Add(product);
            }

            await _productRepository.UpdateManyAsync(updatedProductList);
        }
    }

    private static void CalculateProductStock(
        ProductStoreMap productStoreMap,
        int quantity,
        OrderStatus? orderStatus,
        DesignStatus? designStatus = null
    )
    {
        switch (orderStatus)
        {
            case OrderStatus.Abandoned:
            case OrderStatus.Review:
                productStoreMap.OnOrderQuantity += quantity;
                break;

            case OrderStatus.Cancelled:
                productStoreMap.OnOrderQuantity -= quantity;
                break;

            case OrderStatus.Complete:
                if (designStatus == null)
                {
                    productStoreMap.OnHandQuantity -= quantity;
                    productStoreMap.OnOrderQuantity -= quantity;
                }
                break;
        }

        if (designStatus == DesignStatus.Complete)
        {
            productStoreMap.OnHandQuantity -= quantity;
            productStoreMap.OnOrderQuantity -= quantity;
        }
    }

    private static void CalculateProductStock(
        Product product,
        int quantity,
        OrderStatus? orderStatus,
        DesignStatus? designStatus = null
    )
    {
        switch (orderStatus)
        {
            case OrderStatus.Abandoned:
            case OrderStatus.Review:
                product.OnOrderQuantity += quantity;
                break;

            case OrderStatus.Cancelled:
                product.OnOrderQuantity -= quantity;
                break;

            case OrderStatus.Complete:
                if (designStatus == null)
                {
                    product.OnHandQuantity -= quantity;
                    product.OnOrderQuantity -= quantity;
                }
                break;
        }

        if (designStatus == DesignStatus.Complete)
        {
            product.OnHandQuantity -= quantity;
            product.OnOrderQuantity -= quantity;
        }
    }

    public async Task<bool> CheckValidProductStockAsync(
        Guid productId,
        int quantity,
        Guid? subOrderId = null
    )
    {
        if (subOrderId is not null)
        {
            var subOrderQuery = await _subOrderRepository.GetQueryableAsync();
            var productQuantityInSubOrder = await subOrderQuery
                .AsNoTracking()
                .Where(x => x.Id == subOrderId)
                .Select(x => x.Qty)
                .FirstOrDefaultAsync();

            if (quantity <= productQuantityInSubOrder)
                return true;

            quantity = quantity - productQuantityInSubOrder;
        }

        var product = await _productRepository.FindAsync(x => x.Id == productId);

        if (product is null)
            throw new UserFriendlyException(_stringLocalizer["Products:ProductNotFoundException"]);

        if (!product.IsTrackingInventoryEnabled)
            return true;

        Guid? storeId = await GetApplicableProductStoreIdAsync();

        var isNormalProduct = product.HasRecipes is null or false;
        if (isNormalProduct)
        {
            var productStockDto = await GetProductStockByProductAndStoreIdAsync(productId, storeId);
            if (productStockDto.IsOutOfStockSalesEnabled)
                return true;
            return quantity <= (productStockDto.OnHandQuantity - productStockDto.OnOrderQuantity);
        }

        return quantity <= await GetBouquetStockCountAsync(product.Id);
    }

    public async Task<int> GetBouquetStockCountAsync(Guid productId)
    {
        Guid? storeId = await GetApplicableProductStoreIdAsync();

        var isRecipeManagedAsBundle = await IsRecipeManagedAsBundle();

        if (isRecipeManagedAsBundle)
        {
            var recipeProducts = await _productRecipeRepository.GetListAsync(x =>
                x.MasterProductId == productId
            );
            var recipeProductIds = recipeProducts.Select(r => r.ProductId).ToList();

            var productStockDtos = await GetProductStocksByProductIdsAsync(
                recipeProductIds,
                storeId
            );

            var mustNeededRecipeProduct = recipeProducts
                .Where(r =>
                    productStockDtos.Exists(p =>
                        p.ProductId == r.ProductId && !p.IsOutOfStockSalesEnabled
                    )
                )
                .ToList();

            if (!mustNeededRecipeProduct.Any())
                return int.MaxValue;

            var availableBouquet = mustNeededRecipeProduct
                .Select(r =>
                {
                    var productStockDto = productStockDtos.First(p => p.ProductId == r.ProductId);
                    return (productStockDto.OnHandQuantity - productStockDto.OnOrderQuantity)
                        / r.Quantity;
                })
                .DefaultIfEmpty(int.MaxValue)
                .Min();

            return Math.Max(availableBouquet, 0);
        }

        var productStock = await GetProductStockByProductAndStoreIdAsync(productId, storeId);
        if (productStock.IsOutOfStockSalesEnabled)
            return int.MaxValue;
        return productStock.OnHandQuantity - productStock.OnOrderQuantity;
    }

    private async Task<Guid?> GetApplicableProductStoreIdAsync()
    {
        var inventoryTrackingType = await _settingManager.GetOrNullForCurrentTenantAsync(
            Settings.CorporateSettings.InventoryTrackingType
        );

        Guid? storeId = null;

        Enum.TryParse(inventoryTrackingType, out InventoryTrackingType inventoryTrackingTypeEnum);

        if (inventoryTrackingTypeEnum == InventoryTrackingType.StoreLevel)
        {
            var store = await GetCurrentStoreAsync();
            storeId = store.Id;
        }
        return storeId;
    }
}
