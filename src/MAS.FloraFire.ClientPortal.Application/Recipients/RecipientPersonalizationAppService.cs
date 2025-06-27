using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Permissions;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace MAS.FloraFire.ClientPortal.Recipients;

public class RecipientPersonalizationAppService
    : CrudAppService<
        RecipientPersonalization,
        RecipientPersonalizationDto,
        Guid,
        PagedAndSortedResultRequestDto,
        CreateUpdateRecipientPersonalizationDto
    >,
        IRecipientPersonalizationAppService
{
    public RecipientPersonalizationAppService(
        IRepository<RecipientPersonalization, Guid> repository
    )
        : base(repository)
    {
        GetPolicyName = ClientPortalPermissions.Orders.CreateAndEdit;
        GetListPolicyName = ClientPortalPermissions.Orders.CreateAndEdit;
        CreatePolicyName = ClientPortalPermissions.Orders.CreateAndEdit;
        DeletePolicyName = ClientPortalPermissions.Orders.CreateAndEdit;
    }

    public async Task<List<RecipientPersonalizationDto>> CreateRecipientPersonalizationAsync(
        List<CreateUpdateRecipientPersonalizationDto> createUpdateRecipientPersonalizationDtos
    )
    {
        var recipientPersonalizations = ObjectMapper.Map<
            List<CreateUpdateRecipientPersonalizationDto>,
            List<RecipientPersonalization>
        >(createUpdateRecipientPersonalizationDtos);
        await Repository.InsertManyAsync(recipientPersonalizations);

        return ObjectMapper.Map<List<RecipientPersonalization>, List<RecipientPersonalizationDto>>(
            recipientPersonalizations
        );
    }

    public async Task<
        List<RecipientPersonalizationDto>
    > UpdateRecipientPersonalizationsBySubOrderIdAsync(
        Guid subOrderId,
        List<CreateUpdateRecipientPersonalizationDto> createUpdateRecipientPersonalizationDtos
    )
    {
        await CheckUpdatePolicyAsync();

        var query = await Repository.GetQueryableAsync();
        var existingPersonalizations = await query
            .AsNoTracking()
            .Where(x => x.SubOrderId == subOrderId)
            .ToListAsync();

        var existingPersonalizationIds = existingPersonalizations.Select(x => x.Id).ToHashSet();
        var allDtoIds = createUpdateRecipientPersonalizationDtos.Select(x => x.Id).ToHashSet();

        var dtosToUpdate = createUpdateRecipientPersonalizationDtos
            .Where(x => x.Id.HasValue && existingPersonalizationIds.Contains(x.Id.Value))
            .ToList();

        var personalizationsToUpdate = ObjectMapper.Map<
            List<CreateUpdateRecipientPersonalizationDto>,
            List<RecipientPersonalization>
        >(dtosToUpdate);

        await Repository.UpdateManyAsync(personalizationsToUpdate);

        var newPersonalizations = createUpdateRecipientPersonalizationDtos
            .Where(x => x.Id is null)
            .Select(
                ObjectMapper.Map<CreateUpdateRecipientPersonalizationDto, RecipientPersonalization>
            )
            .ToList();
        await Repository.InsertManyAsync(newPersonalizations);

        var personalizationsToDelete = existingPersonalizations
            .Where(x => !allDtoIds.Contains(x.Id))
            .ToList();
        await Repository.DeleteManyAsync(personalizationsToDelete);

        var updatedPersonalizations = personalizationsToUpdate
            .Concat(newPersonalizations)
            .OrderBy(x => x.CreationTime)
            .ToList();

        return ObjectMapper.Map<List<RecipientPersonalization>, List<RecipientPersonalizationDto>>(
            updatedPersonalizations
        );
    }

    public async Task<List<RecipientPersonalizationDto>> GetPersonalizationsBySubOrderIdAsync(
        Guid subOrderId
    )
    {
        var personalizations = await Repository.GetListAsync(x => x.SubOrderId == subOrderId);

        var personalizationDtos = ObjectMapper.Map<
            List<RecipientPersonalization>,
            List<RecipientPersonalizationDto>
        >(personalizations);

        return personalizationDtos;
    }

    public async Task DeleteBySubOrderIdAsync(Guid subOrderId)
    {
        var recipientPersonalizations = await Repository.GetListAsync(x =>
            x.SubOrderId == subOrderId
        );
        await Repository.DeleteManyAsync(recipientPersonalizations);
    }
}
