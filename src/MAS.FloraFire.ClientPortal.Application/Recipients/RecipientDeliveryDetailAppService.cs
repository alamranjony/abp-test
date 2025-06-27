using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Localization;
using MAS.FloraFire.ClientPortal.Permissions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Entities;
using Volo.Abp.Domain.Repositories;

namespace MAS.FloraFire.ClientPortal.Recipients;

public class RecipientDeliveryDetailAppService
    : CrudAppService<
        DeliveryDetail,
        RecipientDeliveryDetailDto,
        Guid,
        PagedAndSortedResultRequestDto,
        CreateUpdateRecipientDeliveryDetailDto
    >,
        IRecipientDeliveryDetailAppService
{
    private readonly IStringLocalizer<ClientPortalResource> _stringLocalizer;

    public RecipientDeliveryDetailAppService(
        IRepository<DeliveryDetail, Guid> repository,
        IStringLocalizer<ClientPortalResource> stringLocalizer
    )
        : base(repository)
    {
        GetPolicyName = ClientPortalPermissions.Orders.CreateAndEdit;
        GetListPolicyName = ClientPortalPermissions.Orders.CreateAndEdit;
        CreatePolicyName = ClientPortalPermissions.Orders.CreateAndEdit;
        DeletePolicyName = ClientPortalPermissions.Orders.CreateAndEdit;
        _stringLocalizer = stringLocalizer;
    }

    public async Task<RecipientDeliveryDetailDto> GetRecipientDeliveryDetail(Guid recipientId)
    {
        var deliveryDetail = await Repository.FirstOrDefaultAsync(detail =>
            detail.RecipientId == recipientId
        );

        if (deliveryDetail == null)
        {
            throw new EntityNotFoundException(_stringLocalizer["DeliveryDetailNotFound"]);
        }

        var deliveryDetailDto = ObjectMapper.Map<DeliveryDetail, RecipientDeliveryDetailDto>(
            deliveryDetail
        );
        return deliveryDetailDto;
    }

    public async Task<List<RecipientDeliveryDetailDto>> GetRecipientDeliveryDetailDtosByIdsAsync(
        Guid[] ids
    )
    {
        var deliveryDetails = await (await Repository.GetQueryableAsync())
            .AsNoTracking()
            .Where(e => ids.Contains(e.Id))
            .ToListAsync();

        return ObjectMapper.Map<List<DeliveryDetail>, List<RecipientDeliveryDetailDto>>(
            deliveryDetails
        );
    }
}
