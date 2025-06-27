using System;
using System.Linq;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Deliveries;
using MAS.FloraFire.ClientPortal.Localization;
using MAS.FloraFire.ClientPortal.Orders;
using MAS.FloraFire.ClientPortal.Permissions;
using MAS.FloraFire.ClientPortal.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Volo.Abp;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace MAS.FloraFire.ClientPortal.Recipients
{
    public class RecipientAppService
        : CrudAppService<
            Recipient,
            RecipientDto,
            Guid,
            FilterPagedAndSortedResultRequestDto,
            CreateUpdateRecipientDto
        >,
            IRecipientAppService
    {
        private readonly IRepository<DeliveryDetail> _deliveryDetailsRepository;
        private readonly IDeliverySlotAppService _deliverySlotAppService;
        private readonly IStringLocalizer<ClientPortalResource> _stringLocalizer;

        public RecipientAppService(
            IRepository<Recipient, Guid> repository,
            IRepository<DeliveryDetail> deliveryDetailsRepository,
            IRepository<RecipientPersonalization> recipientPersonalizationRepository,
            IDeliverySlotAppService deliverySlotAppService,
            IStringLocalizer<ClientPortalResource> stringLocalizer
        )
            : base(repository)
        {
            GetPolicyName = ClientPortalPermissions.Orders.CreateAndEdit;
            GetListPolicyName = ClientPortalPermissions.Orders.CreateAndEdit;
            CreatePolicyName = ClientPortalPermissions.Orders.CreateAndEdit;
            DeletePolicyName = ClientPortalPermissions.Orders.CreateAndEdit;
            _deliveryDetailsRepository = deliveryDetailsRepository;
            _deliverySlotAppService = deliverySlotAppService;
            _stringLocalizer = stringLocalizer;
        }

        public override async Task<RecipientDto> CreateAsync(CreateUpdateRecipientDto input)
        {
            await CheckCreatePolicyAsync();

            var recipient = ObjectMapper.Map<CreateUpdateRecipientDto, Recipient>(input);
            recipient.TenantId = CurrentTenant.Id;

            var duplicateRecipient = await Repository.FirstOrDefaultAsync(r =>
                r.FirstName == recipient.FirstName
                && r.Address1 == recipient.Address1
                && (recipient.Email == null || r.Email == recipient.Email)
                && (recipient.PhoneNumber == null || r.PhoneNumber == recipient.PhoneNumber)
            );

            if (duplicateRecipient is not null)
                throw new UserFriendlyException(_stringLocalizer["Recipient:DuplicateError"]);

            await Repository.InsertAsync(recipient);

            var deliveryDetail = ObjectMapper.Map<
                CreateUpdateRecipientDeliveryDetailDto,
                DeliveryDetail
            >(input.CreateUpdateRecipientDeliveryDetailDto!);
            deliveryDetail.RecipientId = recipient.Id;
            deliveryDetail.TenantId = CurrentTenant.Id;
            if (input.CreateUpdateRecipientDeliveryDetailDto?.DeliveryZoneId != null)
            {
                deliveryDetail.DeliverySlotId =
                    await _deliverySlotAppService.GetDeliverySlotIdByDeliveryDateAndZoneIdAsync(
                        input.CreateUpdateRecipientDeliveryDetailDto.DeliveryFromDate,
                        input.CreateUpdateRecipientDeliveryDetailDto.DeliveryZoneId
                    );
            }

            await _deliveryDetailsRepository.InsertAsync(deliveryDetail);

            var recipientDto = ObjectMapper.Map<Recipient, RecipientDto>(recipient);
            recipientDto.RecipientDeliveryDetailDto = ObjectMapper.Map<
                DeliveryDetail,
                RecipientDeliveryDetailDto
            >(deliveryDetail);

            return recipientDto;
        }

        public override async Task<PagedResultDto<RecipientDto>> GetListAsync(
            FilterPagedAndSortedResultRequestDto input
        )
        {
            await CheckGetListPolicyAsync();

            var query = await Repository.GetQueryableAsync();

            if (!input.Filter.IsNullOrWhiteSpace())
            {
                query = query.Where(c =>
                    c.FirstName.Contains(input.Filter)
                    || c.LastName.Contains(input.Filter)
                    || c.Email.Contains(input.Filter)
                );
            }
            var totalCount = await query.CountAsync();
            query = ApplySorting(query, input);
            query = ApplyPaging(query, input);
            var queryResult = await AsyncExecuter.ToListAsync(query);

            var recipientDtos = queryResult
                .Select(x =>
                {
                    var recipientDto = ObjectMapper.Map<Recipient, RecipientDto>(x);
                    return recipientDto;
                })
                .ToList();

            return new PagedResultDto<RecipientDto>(totalCount, recipientDtos);
        }

        public async Task<PagedResultDto<RecipientDto>> GetRecipientByCustomerId(
            Guid id,
            FilterPagedAndSortedResultRequestDto? input
        )
        {
            await CheckGetPolicyAsync();

            var query = await Repository.GetQueryableAsync();
            query = query.Where(c => c.CustomerId == id);
            if (!input.Filter.IsNullOrWhiteSpace())
            {
                query = query.Where(c =>
                    c.FirstName.Contains(input.Filter)
                    || c.LastName.Contains(input.Filter)
                    || c.Email.Contains(input.Filter)
                );
            }
            var totalCount = await query.CountAsync();
            query = ApplySorting(query, input);
            query = ApplyPaging(query, input);
            var queryResult = await AsyncExecuter.ToListAsync(query);
            var recipientDtos = queryResult
                .Select(x =>
                {
                    var recipientDto = ObjectMapper.Map<Recipient, RecipientDto>(x);
                    return recipientDto;
                })
                .ToList();

            return new PagedResultDto<RecipientDto>(totalCount, recipientDtos);
        }

        public async Task<ShippingDetailsDto> GetShippingDetails(Guid recipientId)
        {
            await CheckGetPolicyAsync();

            var recipientQuery = await Repository.GetQueryableAsync();
            var deliveryDetailQuery = await _deliveryDetailsRepository.GetQueryableAsync();

            var recipient = await recipientQuery.FirstOrDefaultAsync(x => x.Id == recipientId);
            if (recipient == null)
                throw new UserFriendlyException("Recipient not found");

            var deliveryDetail = await deliveryDetailQuery.FirstOrDefaultAsync(x =>
                x.RecipientId == recipientId
            );
            if (deliveryDetail == null)
                throw new UserFriendlyException("Delivery detail not found");

            return new ShippingDetailsDto
            {
                RecipientDto = ObjectMapper.Map<Recipient, RecipientDto>(recipient!),
                DeliveryDetailsDto = ObjectMapper.Map<DeliveryDetail, RecipientDeliveryDetailDto>(
                    deliveryDetail!
                ),
                RecipientPersonalizationDtos = Enumerable
                    .Empty<RecipientPersonalizationDto>()
                    .ToList(),
            };
        }
    }
}
