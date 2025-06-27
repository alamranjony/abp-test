using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.IO;
using System.Linq;
using System.Security.Policy;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Common;
using MAS.FloraFire.ClientPortal.Countries;
using MAS.FloraFire.ClientPortal.Ecom;
using MAS.FloraFire.ClientPortal.IRepositories;
using MAS.FloraFire.ClientPortal.Localization;
using MAS.FloraFire.ClientPortal.Permissions;
using MAS.FloraFire.ClientPortal.Products;
using MAS.FloraFire.ClientPortal.Services;
using MAS.FloraFire.ClientPortal.ShopDeliveryDetails;
using MAS.FloraFire.ClientPortal.ShopProducts;
using MAS.FloraFire.ClientPortal.StateProvinces;
using MAS.FloraFire.ClientPortal.Stores;
using MAS.FloraFire.ClientPortal.StoreSpecificSettings.WireServices;
using MAS.FloraFire.ClientPortal.Utils;
using MAS.FloraFire.ClientPortal.WireServices.BloomNet;
using MAS.FloraFire.ClientPortal.WireServices.BloomNet.ResponseDto;
using MAS.FloraFire.ClientPortal.WireServices.FlowerShopNetwork;
using MAS.FloraFire.ClientPortal.WireServices.FlowerShopNetwork.ResponseDtos;
using MAS.FloraFire.ClientPortal.WireServices.FTD.ShopSync;
using MAS.FloraFire.ClientPortal.WireServices.MasDirect;
using MAS.FloraFire.ClientPortal.WireServices.Teleflora.ShopSync;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Content;
using Volo.Abp.Domain.Repositories;

namespace MAS.FloraFire.ClientPortal.Shops
{
    public class ShopAppService
        : CrudAppService<Shop, ShopDto, Guid, GetShopListDto, CreateUpdateShopDto>,
            IShopAppService
    {
        private readonly IRepository<ShopDeliveryDetail, Guid> _shopDeliveryDetailsRepository;
        private readonly IStringLocalizer<ClientPortalResource> _stringLocalizer;
        private readonly IRepository<ShopProduct, Guid> _shopProductRepository;
        private readonly IRepository<Product, Guid> _productRepository;
        private readonly IStoreContextService _storeContextService;
        private readonly IBloomNetApiService _bloomNetApiService;
        private readonly IWireServiceSetupAppService _wireServiceSetupAppService;
        private readonly IMasDirectAppService _masDirectAppService;
        private readonly IFlowerShopNetworkAppService _flowerShopService;
        private readonly IShopBatchRepository _shopBatchRepository;
        private readonly IRepository<Store> _storeRepository;
        private readonly IRepository<StateProvince> _stateProvinceRepository;
        private readonly IRepository<Country> _countryRepository;

        public ShopAppService(
            IRepository<Shop, Guid> repository,
            IRepository<ShopDeliveryDetail, Guid> shopDeliveryDetailsRepository,
            IStringLocalizer<ClientPortalResource> stringLocalizer,
            IRepository<ShopProduct, Guid> shopProductRepository,
            IRepository<Product, Guid> productRepository,
            IStoreContextService storeContextService,
            IBloomNetApiService bloomNetApiService,
            IWireServiceSetupAppService wireServiceSetupAppService,
            IMasDirectAppService masDirectAppService,
            IFlowerShopNetworkAppService flowerShopService,
            IShopBatchRepository shopBatchRepository,
            IRepository<Store> storeRepository,
            IRepository<StateProvince> stateProvinceRepository,
            IRepository<Country> countryRepository
        )
            : base(repository)
        {
            GetPolicyName = ClientPortalPermissions.Shops.Default;
            GetListPolicyName = ClientPortalPermissions.Shops.Default;
            CreatePolicyName = ClientPortalPermissions.Shops.CreateAndEdit;
            UpdatePolicyName = ClientPortalPermissions.Shops.CreateAndEdit;
            DeletePolicyName = ClientPortalPermissions.Shops.Delete;
            _shopDeliveryDetailsRepository = shopDeliveryDetailsRepository;
            _stringLocalizer = stringLocalizer;
            _shopProductRepository = shopProductRepository;
            _storeContextService = storeContextService;
            _productRepository = productRepository;
            _bloomNetApiService = bloomNetApiService;
            _wireServiceSetupAppService = wireServiceSetupAppService;
            _masDirectAppService = masDirectAppService;
            _flowerShopService = flowerShopService;
            _shopBatchRepository = shopBatchRepository;
            _storeRepository = storeRepository;
            _stateProvinceRepository = stateProvinceRepository;
            _countryRepository = countryRepository;
        }

        public override async Task<PagedResultDto<ShopDto>> GetListAsync(GetShopListDto input)
        {
            await CheckGetListPolicyAsync();

            var query = await Repository.GetQueryableAsync();
            if (!input.Filter.IsNullOrWhiteSpace())
            {
                query = query.Where(c =>
                    c.Name.Contains(input.Filter)
                    || c.ShopCode.Contains(input.Filter)
                    || c.ZipCode.Contains(input.Filter)
                    || c.Phone.Contains(input.Filter)
                    || c.Email.Contains(input.Filter)
                );
            }
            if (input.WireServiceId > 0)
            {
                query = query.Where(c => c.WireServiceId == (WireService)input.WireServiceId);
            }
            var totalCount = await query.CountAsync(); // get total count before applying pagination
            query = query
                .OrderByIf<Shop, IQueryable<Shop>>(
                    !input.Sorting.IsNullOrWhiteSpace(),
                    input.Sorting
                )
                .PageBy(input.SkipCount, input.MaxResultCount);
            var queryResult = await AsyncExecuter.ToListAsync(query);

            var shopDtos = queryResult
                .Select(x =>
                {
                    var shopDto = ObjectMapper.Map<Shop, ShopDto>(x);
                    return shopDto;
                })
                .ToList();

            return new PagedResultDto<ShopDto>(totalCount, shopDtos);
        }

        public override async Task<ShopDto> GetAsync(Guid id)
        {
            await CheckGetPolicyAsync();

            var shopQuery = await Repository.GetQueryableAsync();
            var shop = await shopQuery
                .AsNoTracking()
                .Include(x => x.ShopDeliveryDetails)
                .Include(x => x.ShopProducts)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (shop is null)
                throw new UserFriendlyException(_stringLocalizer["Shop:ShopNotFoundException"]);

            var shopDto = ObjectMapper.Map<Shop, ShopDto>(shop);

            shopDto.ShopDeliveryDetails = await GetShopDeliveryDtoDetailListAsync(id);

            var inputProductListRequest = new ProductListRequestDto { ShopId = shop.Id };

            shopDto.ShopProductDtos = await GetShopProductsListAsync(inputProductListRequest);

            return shopDto;
        }

        public override async Task<ShopDto> CreateAsync(CreateUpdateShopDto input)
        {
            await CheckCreatePolicyAsync();

            var currentStore = await GetCurrentStore();

            var shop = ObjectMapper.Map<CreateUpdateShopDto, Shop>(input);
            shop.StoreId = currentStore.Id;

            await Repository.InsertAsync(shop);

            return ObjectMapper.Map<Shop, ShopDto>(shop);
        }

        public override async Task<ShopDto> UpdateAsync(Guid id, CreateUpdateShopDto input)
        {
            await CheckUpdatePolicyAsync();

            var shop = await Repository.GetAsync(s => s.Id == id);
            if (shop is null)
                throw new UserFriendlyException(_stringLocalizer["Shop:ShopNotFoundException"]);

            ObjectMapper.Map(input, shop);

            await Repository.UpdateAsync(shop);
            await UpdateDeliveryDetailsAsync(input.CreateUpdateShopDeliveryDetails, id);
            await CreateShopProductsAsync(input.CreateUpdateShopProducts, shop);

            return ObjectMapper.Map<Shop, ShopDto>(shop);
        }

        public override async Task DeleteAsync(Guid id)
        {
            await CheckDeletePolicyAsync();

            var store = await Repository.FirstOrDefaultAsync(e => e.Id == id);

            if (store is null)
                throw new UserFriendlyException(_stringLocalizer["Shop:ShopNotFoundException"]);

            await base.DeleteAsync(id);
        }

        public async Task<List<ProductDto>> GetProductsByCodeAsync(string code, Guid shopId)
        {
            await CheckGetPolicyAsync();

            var shop = await Repository.GetAsync(s => s.Id == shopId);
            if (shop is null)
                throw new UserFriendlyException(_stringLocalizer["Shop:ShopNotFoundException"]);

            var currentStore = await GetCurrentStore();
            var shopProductQuery = await _shopProductRepository.GetQueryableAsync();

            var shopProductIds = await shopProductQuery
                .Where(sp => sp.ShopId == shop.Id)
                .Select(sp => sp.ProductId)
                .ToListAsync();

            var productsNotInShop = await _productRepository.GetListAsync(p =>
                p.ProductCode.Contains(code)
                && !p.IsDeleted
                && p.StoreId == currentStore.Id
                && !shopProductIds.Contains(p.Id)
            );

            return ObjectMapper.Map<List<Product>, List<ProductDto>>(productsNotInShop);
        }

        public async Task<PagedResultDto<ProductDto>> GetShopProductsListAsync(
            ProductListRequestDto input
        )
        {
            await CheckGetPolicyAsync();

            var currentStore = await GetCurrentStore();

            var shop = await Repository.GetAsync(s => s.Id == input.ShopId);
            if (shop is null)
                throw new UserFriendlyException(_stringLocalizer["Shop:ShopNotFoundException"]);

            var shopProducts = await _shopProductRepository.GetListAsync(sp =>
                !sp.IsDeleted && sp.ShopId == input.ShopId
            );

            var shopProductMap = shopProducts.ToDictionary(
                sp => sp.ProductId,
                sp => sp.ProductMinPrice
            );

            var shopProductIds = shopProducts.Select(sp => sp.ProductId).ToList();

            var query = await _productRepository.GetQueryableAsync();

            query = query.Where(p =>
                shopProductIds.Contains(p.Id) && !p.IsDeleted && p.StoreId == currentStore.Id
            );

            var totalCount = await query.CountAsync();

            query = query
                .Skip(input.SkipCount)
                .Take(input.MaxResultCount)
                .OrderByDescending(x => x.CreationTime);

            var productList = await AsyncExecuter.ToListAsync(query);

            var productDtos = ObjectMapper.Map<List<Product>, List<ProductDto>>(productList);

            foreach (var dto in productDtos)
            {
                if (shopProductMap.TryGetValue(dto.Id, out var minPrice))
                {
                    dto.BasePrice = minPrice;
                }
            }

            return new PagedResultDto<ProductDto>(totalCount, productDtos);
        }

        public async Task<PagedResultDto<ShopLookupDto>> GetShopsByWireServiceAsync(
            GetShopListDto input
        )
        {
            var currentStoreId = (await _storeContextService.GetCurrentStoreOrThrowAsync()).Id;
            var query = await Repository.GetQueryableAsync();

            query = query.Where(c =>
                c.StoreId == currentStoreId && (int)c.WireServiceId == input.WireServiceId!.Value
            );

            if (!string.IsNullOrEmpty(input.Filter))
            {
                query = query.Where(e =>
                    e.ShopCode.Contains(input.Filter) || e.Name.Contains(input.Filter)
                );
            }

            var totalCount = await query.CountAsync();

            var shops = await query
                .OrderBy(e => e.ShopCode)
                .Skip(input.SkipCount)
                .Take(input.MaxResultCount)
                .AsNoTracking()
                .ToListAsync();

            var shopLookupDtos = ObjectMapper.Map<List<Shop>, List<ShopLookupDto>>(shops);

            return new PagedResultDto<ShopLookupDto>(totalCount, shopLookupDtos);
        }

        public async Task LiveShopSyncForBloomNetAsync(
            DateTime availableDate,
            string zipCode,
            string city = "",
            string state = ""
        )
        {
            var wireServiceSetup = await GetWireServiceSettingAsync(WireService.Bloomnet);

            var response = await _bloomNetApiService.GetShopsByAvailabilityDateAsync(
                wireServiceSetup.Username!,
                wireServiceSetup.Password!,
                wireServiceSetup.ShopCode!,
                availableDate.ToString("MM/dd/yyyy"),
                zipCode,
                city,
                state
            );

            var (shopsToInsert, shopsToUpdate) = await TransformBloomnetResponseToEntitiesAsync(
                response
            );

            await _shopBatchRepository.ProcessShopSyncAsync(
                shopsToInsert,
                shopsToUpdate,
                WireService.Bloomnet
            );
        }

        public async Task ShopSyncForBloomNetAsync()
        {
            var wireServiceSetup = await GetWireServiceSettingAsync(WireService.Bloomnet);

            var response = await _bloomNetApiService.GetAllShopsListAsync(
                wireServiceSetup.Username!,
                wireServiceSetup.Password!,
                wireServiceSetup.ShopCode!
            );

            var (shopsToInsert, shopsToUpdate) = await TransformBloomnetResponseToEntitiesAsync(
                response
            );

            await _shopBatchRepository.ProcessShopSyncAsync(
                shopsToInsert,
                shopsToUpdate,
                WireService.Bloomnet
            );
        }

        public async Task ShopSyncForMasDirectAsync()
        {
            var storeList = await _storeRepository.GetListAsync();
            var storeCountryIdList = storeList.Select(s => s.CountryId).ToList();

            var countryList = await _countryRepository.GetListAsync(c =>
                storeCountryIdList.Contains(c.Id)
            );
            var stateProvincesList = await _stateProvinceRepository.GetListAsync(s =>
                storeCountryIdList.Contains(s.CountryId)
            );
            var countryDict = countryList.ToImmutableDictionary(c => c.Id, c => c.TwoLetterIsoCode);
            var stateProvinceDict = stateProvincesList.ToImmutableDictionary(
                s => s.Id,
                s => s.Abbreviation
            );

            var wireServiceSetup = await GetWireServiceSettingAsync(WireService.MasDirect);
            var securityRequestDto = new SecurityRequestDto
            {
                Username = wireServiceSetup.Username!,
                Password = wireServiceSetup.Password!,
                MasDirectId = wireServiceSetup.ShopCode,
            };

            List<MasShop> masShopList = new();

            foreach (var item in storeList)
            {
                if (
                    !stateProvinceDict.ContainsKey(item.ProvinceId)
                    || !countryDict.ContainsKey(item.CountryId)
                )
                    continue;

                var response = await _masDirectAppService.GetShopListsAsync(
                    stateProvinceDict[item.ProvinceId],
                    item.City,
                    item.ZipCode,
                    countryDict[item.CountryId],
                    securityRequestDto
                );

                if (response is null)
                {
                    throw new UserFriendlyException(
                        _stringLocalizer["Shop:NoResponseFoundException"]
                    );
                }

                masShopList.AddRange(response.MasShops);
            }

            if (masShopList.Any())
                await InsertAndUpdateMasDirectShopSyncAsync(masShopList);
        }

        public async Task ShopSyncForFSNAsync()
        {
            var storeList = await _storeRepository.GetListAsync();
            var storeCountryIdList = storeList.Select(s => s.CountryId).ToList();

            var stateProvincesList = await _stateProvinceRepository.GetListAsync(s =>
                storeCountryIdList.Contains(s.CountryId)
            );
            var stateProvinceDict = stateProvincesList.ToImmutableDictionary(
                s => s.Id,
                s => s.Abbreviation
            );

            List<FSFloristSearchResult> floristResultList = new();
            foreach (var item in storeList)
            {
                if (!stateProvinceDict.ContainsKey(item.ProvinceId))
                    continue;

                var response = await _flowerShopService.GetShopListAsync(
                    item.City,
                    stateProvinceDict[item.ProvinceId],
                    item.ZipCode
                );

                if (response is null)
                {
                    throw new UserFriendlyException(
                        _stringLocalizer["Shop:NoResponseFoundException"]
                    );
                }

                floristResultList.AddRange(response.SearchResult);
            }

            if (floristResultList.Any())
                await InsertAndUpdateFSNShopSyncAsync(floristResultList);
        }

        public async Task ShopSyncForFTDAsync(IRemoteStreamContent file)
        {
            if (file is null || file.ContentLength <= 0)
                throw new UserFriendlyException(_stringLocalizer["Shop:FTD.FileUploadError"]);

            await using var stream = file.GetStream();
            using var reader = new StreamReader(stream);
            var xmlContent = await reader.ReadToEndAsync();
            var response = await XmlSerializer.DeserializeAsync<ShopResponseFtd>(xmlContent);
            if (response is null)
                throw new UserFriendlyException(_stringLocalizer["Shop:FTD.ParseError"]);

            var (shopsToInsert, shopsToUpdate) = await TransformFTDResponseToEntitiesAsync(
                response
            );

            await _shopBatchRepository.ProcessShopSyncAsync(
                shopsToInsert,
                shopsToUpdate,
                WireService.FTD
            );
        }

        public async Task ShopSyncForTelefloraAsync(IRemoteStreamContent file)
        {
            if (file is null || file.ContentLength <= 0)
                throw new UserFriendlyException(_stringLocalizer["Shop:FTD.FileUploadError"]);

            await using var stream = file.GetStream();
            using var reader = new StreamReader(stream);
            var jsonContent = await reader.ReadToEndAsync();
            var response = JsonConvert.DeserializeObject<List<ShopResponseTeleFlora>>(jsonContent);
            if (response is null)
                throw new UserFriendlyException(_stringLocalizer["Shop:Teleflora.ParseError"]);

            var primaryShops = response.Where(r => r.Group == ShopDefaults.ParentGroup).ToList();
            var (shopsToInsert, shopsToUpdate) = await TransformTelefloraResponseToEntitiesAsync(
                primaryShops
            );

            await _shopBatchRepository.ProcessShopSyncAsync(
                shopsToInsert,
                shopsToUpdate,
                WireService.Teleflora
            );
        }

        private async Task<List<ShopDeliveryDetailDto>> GetShopDeliveryDtoDetailListAsync(
            Guid shopId
        )
        {
            var deliverDetails = await _shopDeliveryDetailsRepository.GetListAsync(s =>
                s.ShopId == shopId
            );

            if (!deliverDetails.Any())
            {
                deliverDetails = new List<ShopDeliveryDetail>
                {
                    new ShopDeliveryDetail
                    {
                        WorkingDaySchedule = DayOfWeek.Sunday,
                        HolidaySchedule = DayOfWeek.Sunday,
                    },
                    new ShopDeliveryDetail
                    {
                        WorkingDaySchedule = DayOfWeek.Monday,
                        HolidaySchedule = DayOfWeek.Monday,
                    },
                    new ShopDeliveryDetail
                    {
                        WorkingDaySchedule = DayOfWeek.Tuesday,
                        HolidaySchedule = DayOfWeek.Tuesday,
                    },
                    new ShopDeliveryDetail
                    {
                        WorkingDaySchedule = DayOfWeek.Wednesday,
                        HolidaySchedule = DayOfWeek.Wednesday,
                    },
                    new ShopDeliveryDetail
                    {
                        WorkingDaySchedule = DayOfWeek.Thursday,
                        HolidaySchedule = DayOfWeek.Thursday,
                    },
                    new ShopDeliveryDetail
                    {
                        WorkingDaySchedule = DayOfWeek.Friday,
                        HolidaySchedule = DayOfWeek.Friday,
                    },
                    new ShopDeliveryDetail
                    {
                        WorkingDaySchedule = DayOfWeek.Saturday,
                        HolidaySchedule = DayOfWeek.Saturday,
                    },
                };
            }

            return new List<ShopDeliveryDetailDto>(
                deliverDetails
                    .Select(x =>
                    {
                        var deliveryDetailDto = ObjectMapper.Map<
                            ShopDeliveryDetail,
                            ShopDeliveryDetailDto
                        >(x);
                        deliveryDetailDto.WorkingDayName =
                            Enum.GetName(typeof(DayOfWeek), x.WorkingDaySchedule) ?? "";
                        deliveryDetailDto.HolidayName =
                            Enum.GetName(typeof(DayOfWeek), x.HolidaySchedule) ?? "";
                        return deliveryDetailDto;
                    })
                    .OrderBy(x => x.WorkingDaySchedule)
                    .ThenBy(x => x.HolidaySchedule)
                    .ToList()
            );
        }

        private async Task UpdateDeliveryDetailsAsync(
            List<CreateUpdateShopDeliveryDetailDto> createUpdateShopDeliveryDetails,
            Guid id
        )
        {
            var updateDeliveryDetailsList = new List<ShopDeliveryDetail>();
            var createDeliveryDetailsList = new List<ShopDeliveryDetail>();

            if (createUpdateShopDeliveryDetails.Any())
            {
                var deliveryDetailsDbList = await _shopDeliveryDetailsRepository.GetListAsync(d =>
                    d.ShopId == id
                );

                foreach (var item in createUpdateShopDeliveryDetails)
                {
                    var existingDeliveryDetail = deliveryDetailsDbList.FirstOrDefault(x =>
                        x.ShopId == id
                        && x.WorkingDaySchedule == item.WorkingDaySchedule
                        && x.HolidaySchedule == item.HolidaySchedule
                        && !x.IsDeleted
                    );
                    item.ShopId = id;

                    if (existingDeliveryDetail is null)
                    {
                        var newDeliveryDetail = ObjectMapper.Map<
                            CreateUpdateShopDeliveryDetailDto,
                            ShopDeliveryDetail
                        >(item);
                        createDeliveryDetailsList.Add(newDeliveryDetail);
                    }
                    else
                    {
                        ObjectMapper.Map(item, existingDeliveryDetail);
                        updateDeliveryDetailsList.Add(existingDeliveryDetail);
                    }
                }

                if (createDeliveryDetailsList.Any())
                    await _shopDeliveryDetailsRepository.InsertManyAsync(createDeliveryDetailsList);
                if (updateDeliveryDetailsList.Any())
                    await _shopDeliveryDetailsRepository.UpdateManyAsync(updateDeliveryDetailsList);
            }
        }

        private async Task CreateShopProductsAsync(
            List<CreateUpdateShopProductDto> createUpdateShopProducts,
            Shop shop
        )
        {
            var newShopProducts = createUpdateShopProducts
                .Select(productDto => new ShopProduct
                {
                    ShopId = shop.Id,
                    ProductId = productDto.ProductId,
                })
                .ToList();

            if (newShopProducts.Any())
                await _shopProductRepository.InsertManyAsync(newShopProducts);
        }

        private async Task<StoreDto> GetCurrentStore()
        {
            var currentStore =
                await _storeContextService.GetCurrentStoreAsync()
                ?? throw new UserFriendlyException(
                    _stringLocalizer["Store:StoreNotFoundException"]
                );
            return currentStore;
        }

        private static string ConvertTo24HourFormat(string? time)
        {
            if (string.IsNullOrEmpty(time))
                return string.Empty;

            _ = DateTime.TryParse(time, out var parsedTime);

            return parsedTime.ToString("HH:mm");
        }

        private async Task<WireServiceSetupDto> GetWireServiceSettingAsync(WireService wireService)
        {
            var wireServiceSetup = await _wireServiceSetupAppService.GetWireServiceSetupDtoAsync(
                wireService
            );

            if (wireServiceSetup is null)
                throw new UserFriendlyException(_stringLocalizer["Shop:WireServiceSetupNullError"]);
            if (
                string.IsNullOrEmpty(wireServiceSetup.Username)
                || string.IsNullOrEmpty(wireServiceSetup.Password)
                || string.IsNullOrEmpty(wireServiceSetup.ShopCode)
            )
            {
                throw new UserFriendlyException(_stringLocalizer["Shop:WireServiceSetupError"]);
            }

            return wireServiceSetup;
        }

        private async Task InsertAndUpdateMasDirectShopSyncAsync(List<MasShop> masShopList)
        {
            var currentStore = await GetCurrentStore();
            List<Shop> shopEntitiesToInsert = new();
            List<Shop> shopEntitiesToUpdate = new();

            var shopsList = await Repository.GetListAsync(s =>
                s.StoreId == currentStore.Id && s.WireServiceId == WireService.MasDirect
            );

            foreach (var response in masShopList)
            {
                var existingShop = shopsList.FirstOrDefault(s =>
                    s.MasDirectId == response.MasDirectId
                    && s.WireServiceId == WireService.MasDirect
                );

                _ = decimal.TryParse(response.MinOrderAmount, out var minOrderAmount);

                if (existingShop is not null)
                {
                    existingShop.Name = response.ShopName;
                    existingShop.Email = response.Email;
                    existingShop.ZipCode = response.Zip;
                    existingShop.OpenSunday =
                        ConvertYesNoToNullableBool(response.IsSundayOpen) ?? false;
                    existingShop.MinOrderAmount = minOrderAmount;

                    shopEntitiesToUpdate.Add(existingShop);
                }
                else
                {
                    var newShop = new Shop
                    {
                        Name = response.ShopName,
                        WireServiceId = WireService.MasDirect,
                        ZipCode = response.Zip,
                        ShopCode = string.Empty,
                        Email = response.Email,
                        IsShopInMAS = true,
                        OpenSunday = ConvertYesNoToNullableBool(response.IsSundayOpen) ?? false,
                        TenantId = CurrentTenant.Id,
                        StoreId = currentStore.Id,
                        MinOrderAmount = minOrderAmount,
                        MasDirectId = response.MasDirectId,
                    };

                    shopEntitiesToInsert.Add(newShop);
                }
            }

            if (shopEntitiesToInsert.Any())
                await Repository.InsertManyAsync(shopEntitiesToInsert);

            if (shopEntitiesToUpdate.Any())
                await Repository.UpdateManyAsync(shopEntitiesToUpdate);
        }

        private static bool? ConvertYesNoToNullableBool(string? input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return null;

            input = input.Trim().ToLowerInvariant();
            return input switch
            {
                "yes" => true,
                "no" => false,
                _ => null,
            };
        }

        private async Task InsertAndUpdateFSNShopSyncAsync(List<FSFloristSearchResult> fsnShopList)
        {
            var currentStore = await GetCurrentStore();
            var shopEntitiesToInsert = new List<Shop>();
            var shopEntitiesToUpdate = new List<Shop>();
            var shopsList = await Repository.GetListAsync(s =>
                s.StoreId == currentStore.Id && s.WireServiceId == WireService.FSN
            );

            foreach (var shopResponse in fsnShopList)
            {
                var existingShop = shopsList.FirstOrDefault(s =>
                    s.FSNId == shopResponse.Id
                    && s.Phone == shopResponse.PhoneNumber
                    && s.WireServiceId == WireService.FSN
                );

                if (existingShop is not null)
                {
                    existingShop.FSNId = shopResponse.Id;
                    existingShop.Phone = shopResponse.PhoneNumber;
                    existingShop.Name = shopResponse.Name;
                    existingShop.ZipCode = shopResponse.Zip;
                    existingShop.IsPreferred = shopResponse.Preferred;
                    existingShop.IsBlocked = shopResponse.Blocked;
                    existingShop.ShopCode = shopResponse.Id.ToString();

                    shopEntitiesToUpdate.Add(existingShop);
                }
                else
                {
                    var newShop = new Shop
                    {
                        FSNId = shopResponse.Id,
                        Phone = shopResponse.PhoneNumber,
                        Name = shopResponse.Name,
                        ZipCode = shopResponse.Zip,
                        IsShopInFSN = true,
                        IsPreferred = shopResponse.Preferred,
                        IsBlocked = shopResponse.Blocked,
                        WireServiceId = WireService.FSN,
                        ShopCode = shopResponse.Id.ToString(),
                        TenantId = CurrentTenant.Id,
                        StoreId = currentStore.Id,
                    };

                    shopEntitiesToInsert.Add(newShop);
                }
            }

            if (shopEntitiesToInsert.Any())
            {
                await Repository.InsertManyAsync(shopEntitiesToInsert);
            }

            if (shopEntitiesToUpdate.Any())
            {
                await Repository.UpdateManyAsync(shopEntitiesToUpdate);
            }
        }

        private async Task<(
            List<Shop> ShopsToInsert,
            List<Shop> ShopsToUpdate
        )> TransformBloomnetResponseToEntitiesAsync(MemberDirectoryInterfaceResponse response)
        {
            var currentStore = await GetCurrentStore();
            var shopsToInsert = new List<Shop>();
            var shopsToUpdate = new List<Shop>();

            var existingShops = await Repository.GetListAsync(s =>
                s.StoreId == currentStore.Id && s.WireServiceId == WireService.Bloomnet
            );
            var existingShopMap = existingShops.ToDictionary(s => s.ShopCode, s => s);

            foreach (var shopResponse in response.SearchShopResponse.Shops)
            {
                var shopKey = shopResponse.ShopCode;
                var existingShop = existingShopMap.ContainsKey(shopKey)
                    ? existingShopMap[shopKey]
                    : null;

                var shop =
                    existingShop
                    ?? new Shop
                    {
                        Name = shopResponse.Name,
                        ShopCode = shopResponse.ShopCode,
                        ZipCode = shopResponse.Address.Zip,
                        Phone = shopResponse.PhoneNumber,
                        Email = shopResponse.Email,
                        OpenSunday = shopResponse.SundayIndicator == HolidayStatus.Yes,
                        IsActive = shopResponse.ShopStatus == ShopStatus.Active,
                        ZipCodes = string.Join(",", shopResponse.ServicedZips),
                        StoreId = currentStore.Id,
                        WireServiceId = WireService.Bloomnet,
                        IsShopInBloomNet = true,
                        ShopDeliveryDetails = new List<ShopDeliveryDetail>(),
                    };

                if (existingShop != null)
                {
                    existingShop.Name = shopResponse.Name;
                    existingShop.ZipCode = shopResponse.Address.Zip;
                    existingShop.Phone = shopResponse.PhoneNumber;
                    existingShop.Email = shopResponse.Email;
                    existingShop.OpenSunday = shopResponse.SundayIndicator == HolidayStatus.Yes;
                    existingShop.IsActive = shopResponse.ShopStatus == ShopStatus.Active;
                    existingShop.ZipCodes = string.Join(",", shopResponse.ServicedZips);
                    shopsToUpdate.Add(existingShop);
                }
                else
                {
                    shopsToInsert.Add(shop);
                }

                var operationalHours = shopResponse.OperationalHours;
                var schedule = new[]
                {
                    operationalHours.NormalSchedule.Sunday,
                    operationalHours.NormalSchedule.Monday,
                    operationalHours.NormalSchedule.Tuesday,
                    operationalHours.NormalSchedule.Wednesday,
                    operationalHours.NormalSchedule.Thursday,
                    operationalHours.NormalSchedule.Friday,
                    operationalHours.NormalSchedule.Saturday,
                };

                var shopDeliveryDetailsToInsert = new List<ShopDeliveryDetail>();
                var shopDeliveryDetailsToUpdate = new List<ShopDeliveryDetail>();

                for (int i = 0; i < schedule.Length; i++)
                {
                    var existingDeliveryDetail = existingShop?.ShopDeliveryDetails.FirstOrDefault(
                        d => d.WorkingDaySchedule == (DayOfWeek)i
                    );

                    if (existingDeliveryDetail is not null)
                    {
                        existingDeliveryDetail.WorkingDayStartTime = ConvertTo24HourFormat(
                            schedule[i]?.OpenTime
                        );
                        existingDeliveryDetail.WorkingDayEndTime = ConvertTo24HourFormat(
                            schedule[i]?.CloseTime
                        );
                        existingDeliveryDetail.HolidayStartTime = ConvertTo24HourFormat(
                            schedule[i]?.OpenTime
                        );
                        existingDeliveryDetail.HolidayEndTime = ConvertTo24HourFormat(
                            schedule[i]?.CloseTime
                        );
                        existingDeliveryDetail.IsCloseOnWorkingDay = string.IsNullOrEmpty(
                            schedule[i]?.OpenTime
                        );
                        existingDeliveryDetail.IsCloseOnHoliday = string.IsNullOrEmpty(
                            schedule[i]?.OpenTime
                        );
                        shopDeliveryDetailsToUpdate.Add(existingDeliveryDetail);
                    }
                    else
                    {
                        var deliveryDetail = new ShopDeliveryDetail
                        {
                            WorkingDaySchedule = (DayOfWeek)i,
                            HolidaySchedule = (DayOfWeek)i,
                            WorkingDayStartTime = ConvertTo24HourFormat(schedule[i]?.OpenTime),
                            WorkingDayEndTime = ConvertTo24HourFormat(schedule[i]?.CloseTime),
                            HolidayStartTime = ConvertTo24HourFormat(schedule[i]?.OpenTime),
                            HolidayEndTime = ConvertTo24HourFormat(schedule[i]?.CloseTime),
                            IsCloseOnWorkingDay = string.IsNullOrEmpty(schedule[i]?.OpenTime),
                            IsCloseOnHoliday = string.IsNullOrEmpty(schedule[i]?.OpenTime),
                        };
                        shopDeliveryDetailsToInsert.Add(deliveryDetail);
                    }
                }

                if (existingShop is null)
                {
                    shop.ShopDeliveryDetails.AddRange(shopDeliveryDetailsToInsert);
                }
            }

            return (shopsToInsert, shopsToUpdate);
        }

        private async Task<(
            List<Shop> ShopsToInsert,
            List<Shop> ShopsToUpdate
        )> TransformFTDResponseToEntitiesAsync(ShopResponseFtd response)
        {
            var currentStore = await GetCurrentStore();
            var shopsToInsert = new List<Shop>();
            var shopsToUpdate = new List<Shop>();

            var shopQuery = await Repository.GetQueryableAsync();
            var existingShops = await shopQuery
                .AsNoTracking()
                .Where(s => s.StoreId == currentStore.Id && s.WireServiceId == WireService.FTD)
                .ToListAsync();

            var existingProducts = await _productRepository.GetListAsync(p =>
                p.StoreId == currentStore.Id
            );

            var holidayProducts = response
                .Members.SelectMany(m => m.Codifications)
                .Where(c => c.Category == ProductCategory.HOLIDAY && !string.IsNullOrEmpty(c.Code))
                .Select(c => new { c.Code, c.Description })
                .Distinct()
                .ToList();

            var newProducts = holidayProducts
                .Select(p => new Product
                {
                    ProductCode = p.Code,
                    Description = p.Description,
                    StoreId = currentStore.Id,
                })
                .ToList();

            var existingShopProducts = existingProducts
                .Where(p => holidayProducts.Any(uhp => uhp.Code == p.ProductCode))
                .ToList();

            if (existingShopProducts.Any())
            {
                await _productRepository.HardDeleteAsync(existingShopProducts);
            }

            if (newProducts.Any())
            {
                await _productRepository.InsertManyAsync(newProducts);
            }

            var productIdMap = newProducts.ToDictionary(p => p.ProductCode, p => p.Id);
            var existingShopMap = existingShops.ToDictionary(s => s.ShopCode);

            foreach (var shopResponse in response.Members)
            {
                var shopKey = shopResponse.Code;
                existingShopMap.TryGetValue(shopKey, out var existingShop);

                var shop = existingShop ?? CreateNewShop(shopResponse, currentStore.Id);
                if (existingShop is not null)
                {
                    UpdateShop(existingShop, shopResponse);
                    shopsToUpdate.Add(existingShop);
                }
                else
                {
                    shopsToInsert.Add(shop);
                }

                ProcessDeliveryDetails(shop, existingShop);
                ProcessShopProducts(shop, shopResponse, productIdMap);
            }

            return (shopsToInsert, shopsToUpdate);
        }

        private Shop CreateNewShop(Member shopResponse, Guid storeId)
        {
            return new Shop
            {
                Name = shopResponse.BusinessName,
                ShopCode = shopResponse.Code,
                ZipCode = shopResponse.Zip,
                Phone = shopResponse.PhoneNumbers.First().Number,
                ZipCodes = string.Join(",", shopResponse.ZipListings.Select(z => z.ZipCode)),
                StoreId = storeId,
                WireServiceId = WireService.FTD,
                IsShopInFTD = true,
                MinOrderAmount = shopResponse.MinimumOrderAmount.Amount,
                ShopDeliveryDetails = new List<ShopDeliveryDetail>(),
                ShopProducts = new List<ShopProduct>(),
            };
        }

        private static void UpdateShop(Shop existingShop, Member shopResponse)
        {
            existingShop.Name = shopResponse.BusinessName;
            existingShop.ZipCode = shopResponse.Zip;
            existingShop.Phone = shopResponse.PhoneNumbers.First().Number;
            existingShop.ZipCodes = string.Join(
                ",",
                shopResponse.ZipListings.Select(z => z.ZipCode)
            );
            existingShop.MinOrderAmount = shopResponse.MinimumOrderAmount.Amount;
        }

        private void ProcessDeliveryDetails(Shop shop, Shop? existingShop)
        {
            var shopDeliveryDetailsToInsert = new List<ShopDeliveryDetail>();

            for (int i = 0; i < 7; i++)
            {
                var existingDeliveryDetail = existingShop?.ShopDeliveryDetails.FirstOrDefault(d =>
                    d.WorkingDaySchedule == (DayOfWeek)i
                );

                if (existingDeliveryDetail is null)
                {
                    shopDeliveryDetailsToInsert.Add(
                        new ShopDeliveryDetail
                        {
                            WorkingDaySchedule = (DayOfWeek)i,
                            HolidaySchedule = (DayOfWeek)i,
                        }
                    );
                }
            }

            if (existingShop is null)
            {
                shop.ShopDeliveryDetails.AddRange(shopDeliveryDetailsToInsert);
            }
        }

        private void ProcessShopProducts(
            Shop shop,
            Member shopResponse,
            Dictionary<string, Guid> productIdMap
        )
        {
            var shopProductsToInsert = new List<ShopProduct>();
            var holidayProductCodes = new HashSet<string>();

            foreach (var item in shopResponse.Codifications)
            {
                if (
                    item.Category == ProductCategory.HOLIDAY
                    && !holidayProductCodes.Contains(item.Code)
                )
                {
                    if (productIdMap.TryGetValue(item.Code, out var productId))
                    {
                        shopProductsToInsert.Add(new ShopProduct { ProductId = productId });
                    }
                    holidayProductCodes.Add(item.Code);
                }
            }

            if (shop.ShopProducts.Count > 0)
            {
                shop.ShopProducts.Clear();
            }
            shop.ShopProducts.AddRange(shopProductsToInsert);
        }

        private async Task<(
            List<Shop> ShopsToInsert,
            List<Shop> ShopsToUpdate
        )> TransformTelefloraResponseToEntitiesAsync(List<ShopResponseTeleFlora> response)
        {
            var currentStore = await GetCurrentStore();
            var shopsToInsert = new List<Shop>();
            var shopsToUpdate = new List<Shop>();

            var shopQuery = await Repository.GetQueryableAsync();
            var existingShops = await shopQuery
                .AsNoTracking()
                .Where(s =>
                    s.StoreId == currentStore.Id && s.WireServiceId == WireService.Teleflora
                )
                .ToListAsync();

            var existingProducts = await _productRepository.GetListAsync(p =>
                p.StoreId == currentStore.Id
            );

            var productMap = BuildTelefloraProductMap();
            var newProducts = CreateNewTelefloraProducts(
                productMap,
                existingProducts,
                currentStore.Id
            );

            if (newProducts.Any())
            {
                await _productRepository.InsertManyAsync(newProducts);
                existingProducts.AddRange(newProducts);
            }

            var productIdMap = existingProducts.ToDictionary(p => p.ProductCode, p => p.Id);
            var existingShopMap = existingShops.ToDictionary(s => s.ShopCode, s => s);

            foreach (var shopResponse in response)
            {
                var shopKey = shopResponse.ShopCode;
                var existingShop = existingShopMap.TryGetValue(shopKey, out var shopVal)
                    ? shopVal
                    : null;

                var shop = CreateOrUpdateTelefloraShop(shopResponse, currentStore.Id, existingShop);

                if (existingShop is not null)
                    shopsToUpdate.Add(existingShop);
                else
                    shopsToInsert.Add(shop);

                ProcessTelefloraDeliveryDetails(shop, existingShop, shopResponse);
                ProcessTelefloraShopProducts(shop, shopResponse, productMap, productIdMap);
            }

            return (shopsToInsert, shopsToUpdate);
        }

        private static Dictionary<string, string> BuildTelefloraProductMap()
        {
            return new Dictionary<string, string>
            {
                { "MRK1", "Product1" },
                { "MRK2", "Product2" },
                { "MRK3", "Product3" },
                { "MRK4", "Product4" },
                { "MRK5", "Product5" },
                { "MRK6", "Product6" },
                { "MRK7", "Product7" },
                { "MRK8", "Product8" },
                { "MRK9", "Product9" },
            };
        }

        private List<Product> CreateNewTelefloraProducts(
            Dictionary<string, string> productMap,
            List<Product> existingProducts,
            Guid storeId
        )
        {
            var newProducts = new List<Product>();

            foreach (var kvp in productMap)
            {
                var productKey = kvp.Key;
                var description = kvp.Value;
                var formattedCode =
                    $"{productKey.ToLower()}-{description.ToLower().Replace(" ", "-")}";
                if (!existingProducts.Any(p => p.ProductCode == formattedCode))
                {
                    newProducts.Add(new Product { ProductCode = formattedCode, StoreId = storeId });
                }
            }

            return newProducts;
        }

        private Shop CreateOrUpdateTelefloraShop(
            ShopResponseTeleFlora response,
            Guid storeId,
            Shop? existingShop
        )
        {
            if (existingShop != null)
            {
                existingShop.Name = response.ShopName;
                existingShop.ZipCode = response.ShopZip;
                existingShop.Phone = response.PrimaryPhone;
                existingShop.MinOrderAmount = response.MinimumOrderAmount;
                existingShop.OpenSunday =
                    response.ClosingTimeSunday != ShopDefaults.ExistsIndicator;
                return existingShop;
            }

            return new Shop
            {
                Name = response.ShopName,
                ShopCode = response.ShopCode,
                ZipCode = response.ShopZip,
                Phone = response.PrimaryPhone,
                StoreId = storeId,
                WireServiceId = WireService.Teleflora,
                IsShopInTeleFlora = true,
                MinOrderAmount = response.MinimumOrderAmount,
                OpenSunday = response.ClosingTimeSunday != ShopDefaults.ExistsIndicator,
                ShopDeliveryDetails = new List<ShopDeliveryDetail>(),
                ShopProducts = new List<ShopProduct>(),
            };
        }

        private void ProcessTelefloraDeliveryDetails(
            Shop shop,
            Shop? existingShop,
            ShopResponseTeleFlora response
        )
        {
            var deliveryDetailsToInsert = new List<ShopDeliveryDetail>();

            for (int i = 0; i < 7; i++)
            {
                var existingDelivery = existingShop?.ShopDeliveryDetails.FirstOrDefault(d =>
                    d.WorkingDaySchedule == (DayOfWeek)i
                );

                string closingTime = i switch
                {
                    0 => response.ClosingTimeSunday,
                    1 => response.ClosingTimeMonday,
                    2 => response.ClosingTimeTuesday,
                    3 => response.ClosingTimeWednesday,
                    4 => response.ClosingTimeThursday,
                    5 => response.ClosingTimeFriday,
                    6 => response.ClosingTimeSaturday,
                    _ => string.Empty,
                };

                bool isClosed = closingTime.Trim().ToUpper() == ShopDefaults.ExistsIndicator;

                if (existingDelivery != null)
                {
                    existingDelivery.IsCloseOnWorkingDay = isClosed;
                    existingDelivery.IsCloseOnHoliday = isClosed;
                }
                else
                {
                    deliveryDetailsToInsert.Add(
                        new ShopDeliveryDetail
                        {
                            WorkingDaySchedule = (DayOfWeek)i,
                            HolidaySchedule = (DayOfWeek)i,
                            IsCloseOnWorkingDay = isClosed,
                            IsCloseOnHoliday = isClosed,
                        }
                    );
                }
            }

            if (existingShop is null)
            {
                shop.ShopDeliveryDetails.AddRange(deliveryDetailsToInsert);
            }
        }

        private void ProcessTelefloraShopProducts(
            Shop shop,
            ShopResponseTeleFlora response,
            Dictionary<string, string> productMap,
            Dictionary<string, Guid> productIdMap
        )
        {
            var shopProductsToInsert = new List<ShopProduct>();

            foreach (var kvp in productMap)
            {
                var productKey = kvp.Key;
                var description = kvp.Value;

                var propertyValue = response
                    .GetType()
                    .GetProperty(description)
                    ?.GetValue(response, null)
                    ?.ToString();

                if (
                    !string.IsNullOrWhiteSpace(propertyValue)
                    && propertyValue.Trim().ToUpper() == ShopDefaults.ExistsIndicator
                )
                {
                    var formattedCode =
                        $"{productKey.ToLower()}-{description.ToLower().Replace(" ", "-")}";

                    var amtKey = productKey.Replace("MRK", "Amount");
                    var amtProperty = response.GetType().GetProperty(amtKey);
                    decimal minPrice = 0;

                    if (amtProperty != null)
                    {
                        var amtValue = amtProperty.GetValue(response);
                        if (amtValue != null)
                            minPrice = (decimal)amtValue;
                    }

                    if (productIdMap.TryGetValue(formattedCode, out var productId))
                    {
                        shopProductsToInsert.Add(
                            new ShopProduct { ProductId = productId, ProductMinPrice = minPrice }
                        );
                    }
                }
            }

            if (shop.ShopProducts.Count > 0)
            {
                shop.ShopProducts.Clear();
            }
            shop.ShopProducts.AddRange(shopProductsToInsert);
        }
    }
}
