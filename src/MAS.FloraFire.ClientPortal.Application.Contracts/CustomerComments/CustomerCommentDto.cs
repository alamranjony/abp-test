using System;
using Volo.Abp.Application.Dtos;

namespace MAS.FloraFire.ClientPortal.CustomerComments
{
    public class CustomerCommentDto : AuditedEntityDto<Guid>
    {
        public required string Comment { get; set; }
        public Guid? CustomerId { get; set; }
        public bool CommentAsLocationNote { get; set; }
        public Guid? TenantId { get; set; }
    }
}
