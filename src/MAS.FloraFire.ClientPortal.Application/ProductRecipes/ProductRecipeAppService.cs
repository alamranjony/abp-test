using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Localization;
using MAS.FloraFire.ClientPortal.Products;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace MAS.FloraFire.ClientPortal.ProductRecipes
{
    public class ProductRecipeAppService
        : CrudAppService<
            ProductRecipe,
            ProductRecipeDto,
            Guid,
            GetRecipeListDto,
            CreateUpdateProductRecipeDto
        >,
            IProductRecipeAppService
    {
        private readonly IRepository<Product> _productRepository;
        private readonly IStringLocalizer<ClientPortalResource> _localizer;

        public ProductRecipeAppService(
            IRepository<ProductRecipe, Guid> repository,
            IRepository<Product> productRepository,
            IStringLocalizer<ClientPortalResource> localizer
        )
            : base(repository)
        {
            _productRepository = productRepository;
            _localizer = localizer;
        }

        private async Task<IQueryable<ProductRecipe>> GetProductRecipeQueryAsync()
        {
            return await Repository.GetQueryableAsync();
        }

        public override async Task<ProductRecipeDto> CreateAsync(CreateUpdateProductRecipeDto input)
        {
            var query = await GetProductRecipeQueryAsync();

            query = query.Where(c =>
                c.MasterProductId == input.MasterProductId && c.ProductId == input.ProductId
            );
            var existingRecipe = await AsyncExecuter.FirstOrDefaultAsync(query);
            if (existingRecipe != null)
                throw new UserFriendlyException(_localizer["Recipe.ProductExist"]);

            return await base.CreateAsync(input);
        }

        public async Task<int> AddExistingRecipeAsync(
            Guid masterProductId,
            Guid existingRecipeProductId
        )
        {
            var existingRecipes = await (await GetProductRecipeQueryAsync())
                .Where(c => c.MasterProductId == existingRecipeProductId)
                .AsNoTracking()
                .ToListAsync();

            var recipesToAddList = new List<ProductRecipe>();

            foreach (var item in existingRecipes)
            {
                var isRecipeExist = await (await GetProductRecipeQueryAsync()).AnyAsync(c =>
                    c.MasterProductId == masterProductId && c.ProductId == item.ProductId
                );

                if (!isRecipeExist)
                {
                    var newRecipe = new ProductRecipe
                    {
                        MasterProductId = masterProductId,
                        ProductId = item.ProductId,
                        BasePrice = item.BasePrice,
                        Quantity = item.Quantity,
                        TotalPrice = item.TotalPrice,
                        Comments = item.Comments
                    };
                    recipesToAddList.Add(newRecipe);
                }
            }

            if (recipesToAddList.Count > 0)
                await Repository.InsertManyAsync(recipesToAddList);

            return recipesToAddList.Count;
        }

        public override async Task<PagedResultDto<ProductRecipeDto>> GetListAsync(
            GetRecipeListDto input
        )
        {
            var queryable = await GetProductRecipeQueryAsync();

            var query =
                from recipe in queryable
                join product in await _productRepository.GetQueryableAsync()
                    on recipe.ProductId equals product.Id
                select new { recipe, product };

            query = query
                .Where(c => c.recipe.MasterProductId == input.ProductId)
                .Skip(input.SkipCount)
                .Take(input.MaxResultCount);

            var queryResult = await AsyncExecuter.ToListAsync(query);
            var totalCount = await query.CountAsync();

            var recipeDtos = queryResult
                .Select(x =>
                {
                    var recipeDto = ObjectMapper.Map<ProductRecipe, ProductRecipeDto>(x.recipe);
                    recipeDto.ProductCode = x.product.ProductCode;
                    recipeDto.Description = x.product.Description;
                    return recipeDto;
                })
                .ToList();

            return new PagedResultDto<ProductRecipeDto>(totalCount, recipeDtos);
        }
    }
}
