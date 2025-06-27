using System;
using System.Linq;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Permissions;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Application.Dtos;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace MAS.FloraFire.ClientPortal.CustomerComments
{
    public class CustomerCommentAppService
        : CrudAppService<
            CustomerComment,
            CustomerCommentDto,
            Guid,
            PagedAndSortedResultRequestDto,
            CreateUpdateCustomerCommentDto
        >,
            ICustomerCommentAppService
    {
        public CustomerCommentAppService(IRepository<CustomerComment, Guid> repository)
            : base(repository)
        {
            GetPolicyName = ClientPortalPermissions.Customers.CustomerComments;
            GetListPolicyName = ClientPortalPermissions.Customers.CustomerComments;
            CreatePolicyName = ClientPortalPermissions.Customers.CustomerComments;
            UpdatePolicyName = ClientPortalPermissions.Customers.CustomerComments;
            DeletePolicyName = ClientPortalPermissions.Customers.CustomerComments;
        }

        public async Task<PagedResultDto<CustomerCommentDto>> GetCustomerCommentsListAsync(Guid id)
        {
            var queryable = await Repository.GetQueryableAsync();

            var query =
                from comment in queryable
                where comment.CustomerId == id
                orderby comment.CreationTime
                select comment;

            var totalCount = await query.CountAsync();
            var queryResult = await query.ToListAsync();

            var transactionDtos = queryResult
                .Select(x =>
                {
                    return ObjectMapper.Map<CustomerComment, CustomerCommentDto>(x);
                })
                .ToList();

            return new PagedResultDto<CustomerCommentDto>(totalCount, transactionDtos);
        }
    }
}
