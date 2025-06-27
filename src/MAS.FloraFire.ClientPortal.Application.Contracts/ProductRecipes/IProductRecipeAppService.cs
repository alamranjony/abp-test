using MAS.FloraFire.ClientPortal.Products;
using System;
using Volo.Abp.Application.Services;

namespace MAS.FloraFire.ClientPortal.ProductRecipes
{
    public interface IProductRecipeAppService
        : ICrudAppService<
            ProductRecipeDto,
            Guid,
            GetRecipeListDto,
            CreateUpdateProductRecipeDto
        >
    { }
}