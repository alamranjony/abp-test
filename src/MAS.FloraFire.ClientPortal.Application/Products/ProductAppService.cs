using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Net.Http;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.CorporateSettings;
using MAS.FloraFire.ClientPortal.Defaults;
using MAS.FloraFire.ClientPortal.FileService;
using MAS.FloraFire.ClientPortal.ImageToolkit;
using MAS.FloraFire.ClientPortal.Localization;
using MAS.FloraFire.ClientPortal.Logs;
using MAS.FloraFire.ClientPortal.Media;
using MAS.FloraFire.ClientPortal.Orders;
using MAS.FloraFire.ClientPortal.Permissions;
using MAS.FloraFire.ClientPortal.Pictures;
using MAS.FloraFire.ClientPortal.ProductRecipes;
using MAS.FloraFire.ClientPortal.Services;
using MAS.FloraFire.ClientPortal.Stores;
using MAS.FloraFire.ClientPortal.Values;
using MAS.FloraFire.ClientPortal.ValueTypeSettings;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Localization;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Content;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.SettingManagement;

namespace MAS.FloraFire.ClientPortal.Products;

public class ProductAppService
    : CrudAppService<Product, ProductDto, Guid, GetProductListDto, CreateUpdateProductDto>,
        IProductAppService
{
    #region Fields

    private readonly IRepository<Store> _storeRepository;
    private readonly IRepository<ProductStoreMap, Guid> _productStoreMapRepository;
    private readonly IRepository<Picture> _pictureRepository;
    private readonly IConfiguration _configuration;
    private readonly IRepository<ProductPicture> _productPictureRepository;
    private readonly IValueTypeSettingAppService _valueTypeSettingAppService;
    private readonly IValueAppService _valueAppService;
    private readonly IPictureService _pictureService;
    private static readonly HttpClient _httpClient = new HttpClient();
    private readonly IAuditLogAppService _auditLogAppService;
    private readonly IStringLocalizer<ClientPortalResource> _stringLocalizer;
    private readonly IImageProcessingService _imageProcessingService;
    private readonly IFileService _fileService;
    private readonly ISettingManager _settingManager;
    private readonly IRepository<ProductRecipe> _productRecipeRepository;
    private readonly IRepository<Value> _valueRepository;
    private readonly IStoreContextService _storeContextService;
    private readonly IProductStockAppService _productStockAppService;
    private readonly ICorporateSettingAppService _corporateSettingAppService;

    #endregion

    #region Ctor

    public ProductAppService(
        IRepository<Product, Guid> repository,
        IValueTypeSettingAppService valueTypeSettingAppService,
        IValueAppService valueAppService,
        IRepository<Store> storeRepository,
        IPictureService pictureService,
        IRepository<ProductPicture> productPictureRepository,
        IAuditLogAppService auditLogAppService,
        IStringLocalizer<ClientPortalResource> stringLocalizer,
        IImageProcessingService imageProcessingService,
        IFileService fileService,
        IRepository<Picture> pictureRepository,
        IConfiguration configuration,
        ISettingManager settingManager,
        IRepository<ProductRecipe> productRecipeRepository,
        IRepository<Value> valueRepository,
        IRepository<ProductStoreMap, Guid> productStoreMapRepository,
        IStoreContextService storeContextService,
        IProductStockAppService productStockAppService,
        ICorporateSettingAppService corporateSettingAppService
    )
        : base(repository)
    {
        GetPolicyName = ClientPortalPermissions.Products.Default;
        GetListPolicyName = ClientPortalPermissions.Products.Default;
        CreatePolicyName = ClientPortalPermissions.Products.CreateAndEdit;
        UpdatePolicyName = ClientPortalPermissions.Products.CreateAndEdit;
        DeletePolicyName = ClientPortalPermissions.Products.Delete;

        _valueTypeSettingAppService = valueTypeSettingAppService;
        _valueAppService = valueAppService;
        _storeRepository = storeRepository;
        _pictureService = pictureService;
        _productPictureRepository = productPictureRepository;
        _auditLogAppService = auditLogAppService;
        _stringLocalizer = stringLocalizer;
        _imageProcessingService = imageProcessingService;
        _fileService = fileService;
        _pictureRepository = pictureRepository;
        _configuration = configuration;
        _settingManager = settingManager;
        _productRecipeRepository = productRecipeRepository;
        _valueRepository = valueRepository;
        _productStoreMapRepository = productStoreMapRepository;
        _storeContextService = storeContextService;
        _productStockAppService = productStockAppService;
        _corporateSettingAppService = corporateSettingAppService;
    }

    #endregion

    #region Utilities

    private Guid? GetPreselectedValueId(IEnumerable<ValueDto> items)
    {
        return items.Where(v => v.IsPreSelect).FirstOrDefault()?.Id ?? null;
    }

    private async Task DownloadAndSaveImageAsync(string imageUrl, Guid productId)
    {
        byte[] imageData;
        string fileName;
        try
        {
            using (var response = await _httpClient.GetAsync(imageUrl))
            {
                response.EnsureSuccessStatusCode();
                imageData = await response.Content.ReadAsByteArrayAsync();
                fileName = Path.GetFileName(new Uri(imageUrl).LocalPath);
            }
        }
        catch (Exception ex)
        {
            throw new UserFriendlyException(
                $"Error downloading image from {imageUrl}: {ex.Message}"
            );
        }

        // Convert byte array to stream and create a RemoteStreamContent
        using (var memoryStream = new MemoryStream(imageData))
        {
            IRemoteStreamContent fileContent = new RemoteStreamContent(memoryStream, fileName);
            await UploadPictureAsync(fileContent, productId);
        }
    }

    private async Task<ProductDto> PrepareProductDtoValuesAsync(
        ProductDto productDto,
        bool bindDefaultValue = false
    )
    {
        var productValueTypeSettings =
            await _valueTypeSettingAppService.GetProductValueTypeSettingAsync();
        if (productValueTypeSettings != null)
        {
            productDto.AvailableProductTypes = await _valueAppService.GetValuesByValueTypeIdAsync(
                productValueTypeSettings.ProductType
            );
            productDto.AvailableDepartments = await _valueAppService.GetValuesByValueTypeIdAsync(
                productValueTypeSettings.Department
            );
            productDto.AvailableCareCodes = await _valueAppService.GetValuesByValueTypeIdAsync(
                productValueTypeSettings.CareCode
            );

            if (bindDefaultValue)
            {
                productDto.ProductTypeValueId = GetPreselectedValueId(
                    productDto.AvailableProductTypes
                );
                productDto.DepartmentValueId = GetPreselectedValueId(
                    productDto.AvailableDepartments
                );
                productDto.CareCodeValueId = GetPreselectedValueId(productDto.AvailableCareCodes);
                productDto.Status = ProductStatus.Active;
            }
        }

        var storeQueryable = await _storeRepository.GetQueryableAsync();
        var stores = await AsyncExecuter.ToListAsync(storeQueryable.OrderBy(c => c.StoreName));

        productDto.AvailableStores = stores
            .Select(x => ObjectMapper.Map<Store, StoreLookupDto>(x))
            .ToList();

        return productDto;
    }

    private async Task<IQueryable<Product>> GetProductQueryAsync()
    {
        var query = await Repository.GetQueryableAsync();
        query = query.OrderBy(c => c.Name);
        return query;
    }

    #endregion

    #region Methods

    public override async Task<ProductDto> CreateAsync(CreateUpdateProductDto input)
    {
        await CheckCreatePolicyAsync();

        var product = await Repository.FirstOrDefaultAsync(e => e.ProductCode == input.ProductCode);

        if (product != null && !product.IsDeleted)
        {
            throw new UserFriendlyException(_stringLocalizer["Products:ProductWithThisCodeExists"]);
        }
        var productDto = await base.CreateAsync(input);

        await _auditLogAppService.InsertAuditLogAsync(
            LogTypes.AuditLogType.Product,
            "Product Created",
            "Product",
            productDto.Id
        );

        return productDto;
    }

    public override async Task<ProductDto> UpdateAsync(Guid id, CreateUpdateProductDto input)
    {
        await CheckUpdatePolicyAsync();

        var productDto = await base.UpdateAsync(id, input);

        var productStoreMaps = await _productStoreMapRepository.GetListAsync(x =>
            x.ProductId == id
        );

        var existingStoreIds = productStoreMaps.Select(x => x.StoreId).ToList();

        var productStoreMapsToBeAdded = input
            .StoreIds.Where(x => !existingStoreIds.Contains(x))
            .Select(x => new ProductStoreMap
            {
                ProductId = productDto.Id,
                StoreId = x,
                TenantId = CurrentTenant.Id,
            })
            .ToList();

        var productStoreMapsToBeDeleted = productStoreMaps
            .Where(x => !input.StoreIds.Contains(x.StoreId))
            .ToList();

        if (productStoreMapsToBeAdded.Any())
            await _productStoreMapRepository.InsertManyAsync(productStoreMapsToBeAdded);

        if (productStoreMapsToBeDeleted.Any())
            await _productStoreMapRepository.DeleteManyAsync(productStoreMapsToBeDeleted);

        if (input.HasImage && !string.IsNullOrEmpty(input.ImageUrl))
            await DownloadAndSaveImageAsync(input.ImageUrl.Trim(), id);

        await _auditLogAppService.InsertAuditLogAsync(
            LogTypes.AuditLogType.Product,
            "Product Updated",
            "Product",
            productDto.Id
        );

        return productDto;
    }

    public override async Task DeleteAsync(Guid id)
    {
        await CheckDeletePolicyAsync();

        var product = await Repository.FirstOrDefaultAsync(e => e.Id == id);

        if (product is null)
        {
            throw new UserFriendlyException(_stringLocalizer["Products:ProductNotFoundException"]);
        }

        await base.DeleteAsync(id);

        await _auditLogAppService.InsertAuditLogAsync(
            LogTypes.AuditLogType.Product,
            "Product Deleted",
            "Product",
            product.Id
        );
    }

    public async Task<ProductDto> GetProductByIdAsync(Guid id, PictureSizeType pictureSizeType)
    {
        await CheckGetPolicyAsync();

        var productQuery = await Repository.GetQueryableAsync();
        var productPictureQuery = await _productPictureRepository.GetQueryableAsync();
        var pictureQuery = await _pictureRepository.GetQueryableAsync();
        var productStoreMapQuery = await _productStoreMapRepository.GetQueryableAsync();

        var query =
            from product in productQuery
            join productPictureMap in productPictureQuery
                on product.Id equals productPictureMap.ProductId
                into productPictureMapGroup
            from productPictureMap in productPictureMapGroup.DefaultIfEmpty()
            join picture in pictureQuery
                on productPictureMap.PictureId equals picture.Id
                into pictureGroup
            from picture in pictureGroup.DefaultIfEmpty()
            where
                product.Id == id && (picture == null || picture.PictureSizeType == pictureSizeType)
            select new { product, FileName = picture.Name };

        var productAnonymousObject = await query.FirstOrDefaultAsync();
        if (productAnonymousObject is null)
            throw new UserFriendlyException(_stringLocalizer["Products:ProductNotFoundException"]);

        var storeIds = await productStoreMapQuery
            .Where(x => x.ProductId == productAnonymousObject.product.Id)
            .Select(x => x.StoreId)
            .ToListAsync();

        var productDto = ObjectMapper.Map<Product, ProductDto>(productAnonymousObject.product);
        productDto.ImageSrc = PrepareImageUrl(productAnonymousObject.FileName);
        productDto.StoreIds = storeIds;

        await PrepareProductDtoValuesAsync(productDto);

        return productDto;
    }

    private static string NormalizeSorting(string? sorting)
    {
        if (string.IsNullOrEmpty(sorting))
            return $"{nameof(Product.CreationTime)} desc";

        return sorting.ToLower() switch
        {
            var s when s.Contains("producttype") => sorting.Replace(
                "producttype",
                $"{nameof(Product.ProductTypeValueId).ToLower()}",
                StringComparison.OrdinalIgnoreCase
            ),
            var s when s.Contains("department") => sorting.Replace(
                "department",
                $"{nameof(Product.DepartmentValueId).ToLower()}",
                StringComparison.OrdinalIgnoreCase
            ),
            var s when s.Contains("statusname") => sorting.Replace(
                "statusname",
                $"{nameof(Product.Status).ToLower()}",
                StringComparison.OrdinalIgnoreCase
            ),
            var s when s.Contains("storename") => sorting.Replace(
                "storeName",
                $"{nameof(Product.StoreId).ToLower()}",
                StringComparison.OrdinalIgnoreCase
            ),
            _ => sorting,
        };
    }

    [CustomAuthorize(
        ClientPortalPermissions.Products.Default,
        ClientPortalPermissions.Products.Export
    )]
    public override async Task<PagedResultDto<ProductDto>> GetListAsync(GetProductListDto input)
    {
        var query = await GetProductQueryAsync();

        if (!input.Filter.IsNullOrWhiteSpace())
        {
            query = query.Where(c =>
                c.Name.Contains(input.Filter)
                || c.ProductCode.Contains(input.Filter)
                || c.Sku.Contains(input.Filter)
            );
        }

        var totalCount = await query.CountAsync();

        query = query
            .AsNoTracking()
            .OrderBy(NormalizeSorting(input.Sorting))
            .Skip(input.SkipCount)
            .Take(input.MaxResultCount);

        var queryResult = await AsyncExecuter.ToListAsync(query);

        var values = await _valueAppService.GetAllValuesAsync();
        var storeIdsToFetch = queryResult.Select(x => x.StoreId).Distinct().ToArray();
        var stores = await _storeRepository.GetListAsync(s => storeIdsToFetch.Contains(s.Id));

        var storeDictionary = stores.ToDictionary(s => s.Id, s => s.StoreName);
        var valuesDictionary = values.ToDictionary(v => v.Id, v => v.Name);

        // Map products to DTOs
        var productDtos = queryResult
            .Select(x =>
            {
                var productDto = ObjectMapper.Map<Product, ProductDto>(x);
                if (productDto != null)
                {
                    productDto.ProductType =
                        productDto.ProductTypeValueId.HasValue
                        && valuesDictionary.TryGetValue(
                            productDto.ProductTypeValueId.Value,
                            out var productTypeName
                        )
                            ? productTypeName
                            : string.Empty;
                    productDto.Department =
                        productDto.DepartmentValueId.HasValue
                        && valuesDictionary.TryGetValue(
                            productDto.DepartmentValueId.Value,
                            out var departmentName
                        )
                            ? departmentName
                            : string.Empty;
                    productDto.StatusName =
                        Enum.GetName(typeof(ProductStatus), x.Status) ?? string.Empty;
                    productDto.StoreName = storeDictionary.TryGetValue(x.StoreId, out var storeName)
                        ? storeName
                        : string.Empty;
                }

                return productDto;
            })
            .ToList();

        return new PagedResultDto<ProductDto>(totalCount, productDtos);
    }

    public async Task<ListResultDto<ProductLookupDto>> GetAutoCompleteListAsync(
        string? productCode,
        bool includeRecipeProductOnly = false
    )
    {
        var query = await GetProductQueryAsync();

        if (!string.IsNullOrWhiteSpace(productCode))
            query = query.Where(x => x.ProductCode.Contains(productCode.Trim()));

        if (includeRecipeProductOnly)
            query = query.Where(x => x.HasRecipes == true);

        var productList = await AsyncExecuter.ToListAsync(query.AsNoTracking());
        var productDtos = ObjectMapper.Map<List<Product>, List<ProductLookupDto>>(productList);

        return new ListResultDto<ProductLookupDto>(productDtos);
    }

    public async Task<ProductDto> GetProductDtoValuesAsync()
    {
        return await PrepareProductDtoValuesAsync(new ProductDto(), bindDefaultValue: true);
    }

    [Authorize(ClientPortalPermissions.Products.Import)]
    public async Task<ProductImportResponseDto> BatchProductImportAsync(
        ImportProductDto[] productDtoArray
    )
    {
        ValidateProducts(productDtoArray);
        var productsList = await ConvertProductImportDtoToList(productDtoArray);
        await Repository.InsertManyAsync(productsList, autoSave: true);

        foreach (var product in productsList)
        {
            var importedProduct = productDtoArray.FirstOrDefault(x =>
                x.ProductCode == product.ProductCode
            );
            var imageUrl = importedProduct?.ImageUrl;

            if (!imageUrl.IsNullOrEmpty())
            {
                await DownloadAndSaveImageAsync(imageUrl.Trim(), product.Id);
            }

            await _auditLogAppService.InsertAuditLogAsync(
                LogTypes.AuditLogType.Product,
                "Product Created",
                "Product",
                product.Id
            );
        }

        var response = new ProductImportResponseDto
        {
            ProcessedProducts = productsList.Count,
            FailedImport = productDtoArray.Count(x => !x.IsValidated || !x.IsConsistent),
            FailedProductList = productDtoArray.Where(x => x.ErrorMessages.Any()).ToList(),
        };

        return response;
    }

    public async Task<ProductDepartmentValueTypeListDto> GetProductDepartmentValueTypeListAsync()
    {
        var productValueSettings =
            await _valueTypeSettingAppService.GetProductValueTypeSettingAsync();
        var values = await (await _valueRepository.GetQueryableAsync())
            .AsNoTracking()
            .Where(v => v.ValueTypeId == productValueSettings.Department)
            .ToListAsync();
        var departmentList = ObjectMapper.Map<List<Value>, List<ValueDto>>(values);

        return new ProductDepartmentValueTypeListDto
        {
            DepartmentList = departmentList,
            PreselectedDepartmentId = departmentList.FirstOrDefault(s => s.IsPreSelect)?.Id,
        };
    }

    private void ValidateProducts(ImportProductDto[] products)
    {
        for (int i = 0; i < products.Length; i++)
        {
            var product = products[i];
            product.IsValidated = IsProductValid(product, i + 2);
        }
    }

    private bool IsProductValid(ImportProductDto product, int rowIndex)
    {
        var requiredFields = new List<(string? FieldValue, string FieldName)>
        {
            (product.ProductCode, "ProductCode"),
            (product.Description, "Description"),
            (product.ProductType, "ProductType"),
            (product.Status, "Status"),
        };

        if (!product.CorporateLevel)
        {
            requiredFields.Add((product.Store, "Store"));
        }
        else if (!string.IsNullOrWhiteSpace(product.Store))
        {
            product.ErrorMessages.Add(
                $"Row {rowIndex}: 'Store' must be empty when 'CorporateLevel' is YES"
            );
        }

        foreach (var (fieldValue, fieldName) in requiredFields)
        {
            if (string.IsNullOrWhiteSpace(fieldValue))
            {
                product.ErrorMessages.Add($"Row {rowIndex}: {fieldName} is required");
            }
        }

        return !product.ErrorMessages.Any();
    }

    private async Task<List<Product>> ConvertProductImportDtoToList(
        ImportProductDto[] importProductDtoList
    )
    {
        var products = new List<Product>();
        var values = await _valueAppService.GetAllValuesAsync();
        var productValueTypeSettings =
            await _valueTypeSettingAppService.GetProductValueTypeSettingAsync();
        var stores = await _storeRepository.GetListAsync();

        for (int i = 0; i < importProductDtoList.Length; i++)
        {
            var importProductDto = importProductDtoList[i];

            if (importProductDto.IsValidated)
            {
                if (
                    !importProductDto.CorporateLevel
                    && string.IsNullOrWhiteSpace(importProductDto.Store)
                )
                {
                    importProductDto.ErrorMessages.Add(
                        $"Row {i + 2}: Store is required when CorporateLevel is NO"
                    );
                    importProductDto.IsConsistent = false;
                }
                else if (
                    importProductDto.CorporateLevel
                    && !string.IsNullOrWhiteSpace(importProductDto.Store)
                )
                {
                    importProductDto.ErrorMessages.Add(
                        $"Row {i + 2}: Store must be empty when CorporateLevel is YES"
                    );
                    importProductDto.IsConsistent = false;
                }

                ProductStatus status;
                if (!ProductStatus.TryParse(importProductDto.Status, out status))
                {
                    status = ProductStatus.Inactive;
                    importProductDto.ErrorMessages.Add($"Row {i + 2}: Invalid Status");
                    importProductDto.IsConsistent = false;
                }

                var product = new Product
                {
                    ProductCode = importProductDto.ProductCode,
                    Name = importProductDto.Name,
                    Description = importProductDto.Description,
                    DepartmentValueId =
                        values
                            .FirstOrDefault(v =>
                                v.Name == importProductDto.Department
                                && v.ValueTypeId == productValueTypeSettings.Department
                            )
                            ?.Id ?? Guid.Empty,
                    BasePrice = importProductDto.BasePrice,
                    MidPrice = importProductDto.MidPrice,
                    HighPrice = importProductDto.HighPrice,
                    IsBasePriceOverriden = importProductDto.IsBasePriceOverriden,
                    IsNonTaxable = importProductDto.IsNonTaxable,
                    Sku = importProductDto.Sku,
                    OnHandQuantity = importProductDto.OnHandQuantity,
                    IsTrackingInventoryEnabled = importProductDto.IsTrackingInventoryEnabled,
                    IsOutOfStockSalesEnabled = importProductDto.IsOutOfStockSalesEnabled,
                    IsSeasonal = importProductDto.IsSeasonal,
                    IsSeasonalAvailabilityEnabled = importProductDto.IsSeasonalAvailabilityEnabled,
                    IsSeasonalPricingEnabled = importProductDto.IsSeasonalPricingEnabled,
                    SeasonalAvailabilityStartDate = importProductDto.SeasonalAvailabilityStartDate,
                    SeasonalAvailabilityEndDate = importProductDto.SeasonalAvailabilityEndDate,
                    SeasonalPrice = importProductDto.SeasonalPrice,
                    IsCommisionable = importProductDto.IsCommisionable,
                    ProductTypeValueId =
                        values
                            .FirstOrDefault(v =>
                                v.Name == importProductDto.ProductType
                                && v.ValueTypeId == productValueTypeSettings.ProductType
                            )
                            ?.Id ?? Guid.Empty,
                    StoreId =
                        stores.FirstOrDefault(x => x.StoreCode == importProductDto.Store)?.Id
                        ?? Guid.Empty,
                    CorporateLevel = importProductDto.CorporateLevel,
                    Status = status,
                };

                if (product.ProductTypeValueId == Guid.Empty)
                {
                    importProductDto.ErrorMessages.Add($"Row {i + 2}: Invalid Product Type");
                    importProductDto.IsConsistent = false;
                }

                if (!importProductDto.CorporateLevel && product.StoreId == Guid.Empty)
                {
                    importProductDto.ErrorMessages.Add($"Row {i + 2}: Invalid Store Code");
                    importProductDto.IsConsistent = false;
                }

                if (products.Any(c => c.ProductCode == product.ProductCode))
                {
                    importProductDto.ErrorMessages.Add($"Row {i + 2}: Duplicate product Code");
                    importProductDto.IsConsistent = false;
                }

                if (importProductDto.IsConsistent)
                {
                    products.Add(product);
                }
            }
        }

        return products;
    }

    #region Product Pictures
    public async Task UploadPictureAsync(IRemoteStreamContent file, Guid productId)
    {
        var query = await GetProductQueryAsync();
        var queryResult = await AsyncExecuter.FirstOrDefaultAsync(
            query.AsNoTracking().Where(x => x.Id == productId)
        );

        if (queryResult == null)
            throw new EntityNotFoundException(typeof(Product), productId);

        await using var originalImageStream = file.GetStream();

        var imageSizes = new List<(int Width, PictureSizeType Type)>
        {
            (MediaConsts.ThumbnailImageWidth, PictureSizeType.Thumbnail),
            (MediaConsts.DetailsImageWidth, PictureSizeType.Details),
        };

        var uploadTasks = new List<Task>();
        var createUpdatePictureDtos = new List<CreateUpdatePictureDto>();

        foreach (var (width, sizeType) in imageSizes)
        {
            originalImageStream.Position = 0;
            var resizedImageStream = await _imageProcessingService.ResizeImage(
                originalImageStream,
                width
            );

            var fileName = GetFileName(file.FileName!, sizeType);
            resizedImageStream.Position = 0;
            uploadTasks.Add(_fileService.UploadAsync(fileName, resizedImageStream, true));

            createUpdatePictureDtos.Add(
                new CreateUpdatePictureDto
                {
                    MimeType = file.ContentType,
                    Name = fileName,
                    PictureSizeType = sizeType,
                }
            );
        }

        var originalFileName = GetFileName(file.FileName!, PictureSizeType.Original);
        originalImageStream.Position = 0;
        uploadTasks.Add(_fileService.UploadAsync(originalFileName, originalImageStream, true));
        createUpdatePictureDtos.Add(
            new CreateUpdatePictureDto
            {
                MimeType = file.ContentType,
                Name = originalFileName,
                PictureSizeType = PictureSizeType.Original,
            }
        );

        await Task.WhenAll(uploadTasks);

        await _pictureService.InsertPicturesAsync(productId, createUpdatePictureDtos);
    }

    public async Task<string?> GetProductPictureAsync(Guid id, PictureSizeType pictureSizeType)
    {
        var productQuery = await Repository.GetQueryableAsync();
        var productPictureQuery = await _productPictureRepository.GetQueryableAsync();
        var pictureQuery = await _pictureRepository.GetQueryableAsync();

        var query =
            from product in productQuery
            join productPictureMap in productPictureQuery
                on product.Id equals productPictureMap.ProductId
                into productPictureMapGroup
            from productPictureMap in productPictureMapGroup.DefaultIfEmpty()
            join picture in pictureQuery
                on productPictureMap.PictureId equals picture.Id
                into pictureGroup
            from picture in pictureGroup.DefaultIfEmpty()
            where product.Id == id && picture.PictureSizeType == pictureSizeType
            select new { picture.Name };

        var pictureFileNameFromDb = (await query.FirstOrDefaultAsync())?.Name;
        if (pictureFileNameFromDb is null)
            return null;

        return PrepareImageUrl(pictureFileNameFromDb);
    }

    public async Task RemoveProductPicturesAsync(Guid id)
    {
        var productQuery = await Repository.GetQueryableAsync();

        var product = await AsyncExecuter.FirstOrDefaultAsync(productQuery.Where(x => x.Id == id));

        if (product == null)
            throw new EntityNotFoundException(typeof(Store), id);

        var existingPictureMaps = await _productPictureRepository.GetListAsync(x =>
            x.ProductId == id
        );

        var pictures = new List<Picture>();
        if (existingPictureMaps.Count > 0)
        {
            await _productPictureRepository.DeleteManyAsync(existingPictureMaps);

            var existingPictureMapIds = existingPictureMaps.Select(x => x.PictureId).ToList();
            pictures = await _pictureRepository.GetListAsync(x =>
                existingPictureMapIds.Contains(x.Id)
            );
        }

        if (pictures.Count > 0)
            await _pictureRepository.DeleteManyAsync(pictures);

        var removeTasks = new List<Task>();
        foreach (var picture in pictures)
        {
            removeTasks.Add(_fileService.DeleteAsync(picture.Name!));
        }

        await Task.WhenAll(removeTasks);
    }

    #endregion

    [CustomAuthorize(
        ClientPortalPermissions.Products.Default,
        ClientPortalPermissions.Orders.CreateAndEdit
    )]
    public async Task<ProductDto?> GetProductByProductCodeAndNameAsync(
        string searchKey,
        PictureSizeType pictureSizeType
    )
    {
        searchKey = searchKey.Trim();

        var productQuery = await Repository.GetQueryableAsync();
        var productPictureQuery = await _productPictureRepository.GetQueryableAsync();
        var pictureQuery = await _pictureRepository.GetQueryableAsync();

        var query =
            from product in productQuery
            join productPictureMap in productPictureQuery
                on product.Id equals productPictureMap.ProductId
                into productPictureMapGroup
            from productPictureMap in productPictureMapGroup.DefaultIfEmpty()
            join picture in pictureQuery
                on productPictureMap.PictureId equals picture.Id
                into pictureGroup
            from picture in pictureGroup.DefaultIfEmpty()
            where
                (product.ProductCode == searchKey || product.Name == searchKey)
                && (picture == null || picture.PictureSizeType == pictureSizeType)
            select new { product, FileName = picture.Name };

        var productAnonymousObject = await query.FirstOrDefaultAsync();
        if (productAnonymousObject is null)
            return null;

        var isValidProductStock = await _productStockAppService.CheckValidProductStockAsync(
            productAnonymousObject.product.Id,
            1
        );
        if (!isValidProductStock)
            throw new UserFriendlyException(_stringLocalizer["Pos:ProductStockUpdateError"]);

        var productDto = ObjectMapper.Map<Product, ProductDto>(productAnonymousObject.product);
        productDto.ImageSrc = PrepareImageUrl(productAnonymousObject.FileName);
        return productDto;
    }

    [CustomAuthorize(
        ClientPortalPermissions.Products.Default,
        ClientPortalPermissions.Orders.CreateAndEdit
    )]
    public async Task<List<ProductDto>> GetProductsBySearchKeyAsync(
        string? searchKey,
        string? sorting,
        PictureSizeType pictureSizeType
    )
    {
        searchKey ??= string.Empty;
        sorting ??= nameof(Product.Name);
        searchKey = searchKey.Trim();

        var productQuery = await Repository.GetQueryableAsync();
        var productPictureQuery = await _productPictureRepository.GetQueryableAsync();
        var pictureQuery = await _pictureRepository.GetQueryableAsync();
        var productStoreMapQuery = await _productStoreMapRepository.GetQueryableAsync();

        var inventoryTrackingType =
            await _corporateSettingAppService.GetInventoryTrackingLevelSettingAsync();

        bool isInventoryManagedAtStore = false;
        Guid? storeId = null;
        if (inventoryTrackingType == InventoryTrackingType.StoreLevel)
        {
            var store = await _storeContextService.GetCurrentStoreOrThrowAsync();
            storeId = store.Id;
            isInventoryManagedAtStore = true;
        }

        var query =
            from product in productQuery
            join productPictureMap in productPictureQuery
                on product.Id equals productPictureMap.ProductId
                into productPictureMapGroup
            from productPictureMap in productPictureMapGroup.DefaultIfEmpty()
            join picture in pictureQuery
                on productPictureMap.PictureId equals picture.Id
                into pictureGroup
            from picture in pictureGroup.DefaultIfEmpty()
            where
                (
                    product.ProductCode.Contains(searchKey)
                    || product.Name.Contains(searchKey)
                    || product.Description.Contains(searchKey)
                ) && (picture == null || picture.PictureSizeType == pictureSizeType)
            select new
            {
                product,
                productStoreMap = isInventoryManagedAtStore
                    ? (
                        from productStoreMap in productStoreMapQuery
                        where
                            productStoreMap.StoreId == storeId
                            && productStoreMap.ProductId == product.Id
                        select productStoreMap
                    ).FirstOrDefault()
                    : null,
                picture.Name,
            };

        query = sorting switch
        {
            nameof(Product.Name) => query.OrderBy(x => x.product.Name),
            nameof(Product.ProductCode) => query.OrderBy(x => x.product.ProductCode),
            _ => query.OrderBy(x => x.product.Name),
        };

        var productAnonymousObjects = await query.ToListAsync();

        List<ProductDto> productDtos = [];
        foreach (var productAnonymousObject in productAnonymousObjects)
        {
            var productDto = ObjectMapper.Map<Product, ProductDto>(productAnonymousObject.product);
            productDto.ImageSrc = PrepareImageUrl(productAnonymousObject.Name);
            productDto.OnHandQuantity =
                productAnonymousObject.productStoreMap == null
                    ? productDto.OnHandQuantity
                    : productAnonymousObject.productStoreMap.OnHandQuantity;
            productDto.OnOrderQuantity =
                productAnonymousObject.productStoreMap == null
                    ? productDto.OnOrderQuantity
                    : productAnonymousObject.productStoreMap.OnOrderQuantity;

            productDtos.Add(productDto);
        }

        return productDtos;
    }
    #endregion

    private static string GetFileName(string fileName, PictureSizeType pictureSizeType)
    {
        var timestamp = DateTime.UtcNow.ToString("yyyyMMddHHmmssfff");
        var sanitizedFileName = fileName.Replace(" ", "_");

        if (pictureSizeType == PictureSizeType.Thumbnail)
            return $"{timestamp}-{nameof(PictureSizeType.Thumbnail)}-{sanitizedFileName}";
        if (pictureSizeType == PictureSizeType.Details)
            return $"{timestamp}-{nameof(PictureSizeType.Details)}-{sanitizedFileName}";

        return $"{timestamp}-{nameof(PictureSizeType.Original)}-{sanitizedFileName}";
    }

    private string? PrepareImageUrl(string fileName)
    {
        if (fileName is null)
            return fileName;

        var accountName = _configuration["AzureBlobStorage:AccountName"];
        var domain = string.Format(_configuration["AzureBlobStorage:Domain"]!, accountName);

        var containerName = _configuration["AzureBlobStorage:ContainerName"];

        var fileNameAppenedWithTenant =
            CurrentTenant.Id == null
                ? $"host/{fileName}"
                : $"tenants/{CurrentTenant.Id.Value:D}/{fileName}";

        return $"{domain}/{containerName}/{fileNameAppenedWithTenant}";
    }

    public async Task UpdateProductStockAsync(
        List<ProductStockDto> productStockDtos,
        OrderStatus orderStatus,
        int currentQuantityForSubOrder = 0
    )
    {
        var groupedProductStocks = productStockDtos
            .GroupBy(p => p.ProductId)
            .Select(g => new ProductStockDto
            {
                ProductId = g.Key,
                Quantity = g.Sum(p => p.Quantity),
            })
            .ToList();

        var productIds = groupedProductStocks.Select(p => p.ProductId).ToList();
        var store = await _storeContextService.GetCurrentStoreOrThrowAsync();
        var productStoreMapQuery = await _productStoreMapRepository.GetQueryableAsync();
        var productStoreMaps = await productStoreMapQuery
            .Where(x => x.StoreId == store.Id && productIds.Contains(x.ProductId))
            .ToListAsync();

        var updatedProductList = new List<ProductStoreMap>();

        foreach (var stock in groupedProductStocks)
        {
            var productStoreMap = productStoreMaps.FirstOrDefault(p =>
                p.ProductId == stock.ProductId
            );
            if (productStoreMap is null)
                continue;

            CalculateProductStock(
                productStoreMap,
                stock.Quantity,
                orderStatus,
                currentQuantityForSubOrder
            );
            updatedProductList.Add(productStoreMap);
        }

        await _productStoreMapRepository.UpdateManyAsync(updatedProductList);
    }

    private static void CalculateProductStock(
        ProductStoreMap product,
        int quantity,
        OrderStatus orderStatus,
        int currentQuantityForSubOrder = 0
    )
    {
        switch (orderStatus)
        {
            case OrderStatus.Abandoned:
            case OrderStatus.Review:
                if (currentQuantityForSubOrder > 0)
                    product.OnOrderQuantity -= currentQuantityForSubOrder;
                product.OnOrderQuantity += quantity;
                break;

            case OrderStatus.Cancelled:
                product.OnOrderQuantity -= quantity;
                break;

            case OrderStatus.Complete:
                product.OnHandQuantity -= quantity;
                product.OnOrderQuantity -= quantity;
                break;
        }
    }

    public async Task<bool> CheckValidProductStockAsync(Guid productId, int quantity)
    {
        var product =
            await Repository.FindAsync(x => x.Id == productId)
            ?? throw new UserFriendlyException(
                _stringLocalizer["Products:ProductNotFoundException"]
            );

        var store = await _storeContextService.GetCurrentStoreOrThrowAsync();

        var productStockDto = await _productStockAppService.GetProductStockByProductAndStoreIdAsync(
            productId,
            store.Id
        );

        if (product.HasRecipes == true)
            return product.IsAllowPartialStockSale
                || quantity <= await CalculateBouquetStockAsync(productId, store.Id);

        return quantity <= (productStockDto.OnHandQuantity - productStockDto.OnOrderQuantity);
    }

    public async Task<int> CalculateBouquetStockAsync(Guid productId, Guid? storeId = null)
    {
        var productRecipeValue = await GetProductRecipeValue();

        if (productRecipeValue == RecipeInventoryManageType.RecipeAsBundleProduct.ToString())
        {
            var recipeProductList = await _productRecipeRepository.GetListAsync(x =>
                x.MasterProductId == productId
            );
            var recipeProductIds = recipeProductList.Select(r => r.ProductId).ToList();

            var productStockDtos = await _productStockAppService.GetProductStocksByProductIdsAsync(
                recipeProductIds,
                storeId
            );
            var availableBouquet = recipeProductList
                .Where(r => productStockDtos.Exists(p => p.ProductId == r.ProductId))
                .Select(r =>
                {
                    var productStoreMap = productStockDtos.First(p => p.ProductId == r.ProductId);
                    return (productStoreMap.OnHandQuantity - productStoreMap.OnOrderQuantity)
                        / r.Quantity;
                })
                .DefaultIfEmpty(int.MaxValue)
                .Min();

            return availableBouquet;
        }

        var singleProduct =
            await Repository.FindAsync(product => product.Id == productId)
            ?? throw new UserFriendlyException(
                _stringLocalizer["Products:ProductNotFoundException"]
            );

        return singleProduct.OnHandQuantity - singleProduct.OnOrderQuantity;
    }

    [Authorize(ClientPortalPermissions.Products.Default)]
    public async Task<ProductDto> GetDefaultGiftCardProductItem(PictureSizeType pictureSizeType)
    {
        var productQuery = await Repository.GetQueryableAsync();
        var productPictureQuery = await _productPictureRepository.GetQueryableAsync();
        var pictureQuery = await _pictureRepository.GetQueryableAsync();

        var query =
            from product in productQuery
            join productPictureMap in productPictureQuery
                on product.Id equals productPictureMap.ProductId
                into productPictureMapGroup
            from productPictureMap in productPictureMapGroup.DefaultIfEmpty()
            join picture in pictureQuery
                on productPictureMap.PictureId equals picture.Id
                into pictureGroup
            from picture in pictureGroup.DefaultIfEmpty()
            where
                product.ProductCode == ProductDefaults.DefaultGiftCardTypeProductCode
                && (picture == null || picture.PictureSizeType == pictureSizeType)
            select new { product, FileName = picture.Name };

        var productAnonymousObject = await query.FirstOrDefaultAsync();
        if (productAnonymousObject is null)
            throw new UserFriendlyException(_stringLocalizer["Products:GiftCardNotFoundException"]);

        var productDto = ObjectMapper.Map<Product, ProductDto>(productAnonymousObject.product);
        productDto.ImageSrc = PrepareImageUrl(productAnonymousObject.FileName);

        await PrepareProductDtoValuesAsync(productDto);

        return productDto;
    }

    public async Task<List<ProductStockDto>> GetRecipeProductStockListAsync(
        ProductStockDto productStockDto,
        int currentQuantityForSubOrder = 0
    )
    {
        var productRecipeValue = await GetProductRecipeValue();
        var productStockDtoList = new List<ProductStockDto>();

        if (productRecipeValue == RecipeInventoryManageType.RecipeAsBundleProduct.ToString())
        {
            var recipeProductList = await _productRecipeRepository.GetListAsync(x =>
                x.MasterProductId == productStockDto.ProductId
            );

            foreach (var item in recipeProductList)
            {
                productStockDtoList.Add(
                    new ProductStockDto
                    {
                        ProductId = item.ProductId,
                        Quantity =
                            (item.Quantity * productStockDto.Quantity)
                            - (item.Quantity * currentQuantityForSubOrder),
                    }
                );
            }
        }
        else
            productStockDtoList.Add(productStockDto);

        return productStockDtoList;
    }

    public async Task<List<ProductStockDto>> PrepareProductStockDtoList(
        List<SubOrderDto> subOrders,
        int currentQuantity = 0
    )
    {
        var productStockDtoList = new List<ProductStockDto>();
        var productIds = subOrders.Select(s => s.ProductId).Distinct().ToList();
        var products = await Repository.GetListAsync(p => productIds.Contains(p.Id));

        foreach (var item in subOrders)
        {
            var product = products.Find(p => p.Id == item.ProductId);
            if (product is null)
                throw new UserFriendlyException(
                    _stringLocalizer["Products:ProductNotFoundException"]
                );

            var productStockDto = new ProductStockDto
            {
                ProductId = product.Id,
                Quantity = item.Qty,
            };

            if (product.HasRecipes.HasValue)
            {
                var stockDtoList = await GetRecipeProductStockListAsync(
                    productStockDto,
                    currentQuantity
                );
                productStockDtoList.AddRange(stockDtoList);
            }
            else
                productStockDtoList.Add(productStockDto);
        }

        return productStockDtoList;
    }

    private async Task<string?> GetProductRecipeValue()
    {
        var tenantSettings = await _settingManager.GetAllForCurrentTenantAsync();
        var productRecipeValue = tenantSettings
            .FirstOrDefault(setting =>
                setting.Name == Settings.CorporateSettings.RecipeInventoryManageType
            )
            ?.Value;

        return productRecipeValue;
    }

    [CustomAuthorize(
        ClientPortalPermissions.Products.Default,
        ClientPortalPermissions.Orders.CreateAndEdit
    )]
    public async Task<List<ProductDto>> GetProductsByProductIdsAsync(
        List<Guid> productIds,
        PictureSizeType pictureSizeType
    )
    {
        var productQuery = await Repository.GetQueryableAsync();
        var productPictureQuery = await _productPictureRepository.GetQueryableAsync();
        var pictureQuery = await _pictureRepository.GetQueryableAsync();

        var query =
            from product in productQuery
            join productPictureMap in productPictureQuery
                on product.Id equals productPictureMap.ProductId
                into productPictureMapGroup
            from productPictureMap in productPictureMapGroup.DefaultIfEmpty()
            join picture in pictureQuery
                on productPictureMap.PictureId equals picture.Id
                into pictureGroup
            from picture in pictureGroup.DefaultIfEmpty()
            where
                productIds.Contains(product.Id)
                && (picture == null || picture.PictureSizeType == pictureSizeType)
            select new { product, picture.Name };

        var productAnonymousObjects = await query.AsNoTracking().ToListAsync();

        List<ProductDto> productDtos = new();
        foreach (var productAnonymousObject in productAnonymousObjects)
        {
            var productDto = ObjectMapper.Map<Product, ProductDto>(productAnonymousObject.product);
            productDto.ImageSrc = PrepareImageUrl(productAnonymousObject.Name);
            productDtos.Add(productDto);
        }

        return productDtos;
    }
}
