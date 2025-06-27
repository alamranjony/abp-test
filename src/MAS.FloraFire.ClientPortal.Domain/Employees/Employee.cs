using System;
using Volo.Abp.Domain.Entities.Auditing;
using Volo.Abp.Identity;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.Employees
{
    public class Employee : FullAuditedAggregateRoot<Guid>, IMultiTenant
    {
        public Guid? TenantId { get; set; }
        public required string FirstName { get; set; }
        public string? MiddleName { get; set; }
        public required string DisplayName { get; set; }
        public required string LastName { get; set; }
        public required string Address1 { get; set; }
        public string? Address2 { get; set; }
        public required string City { get; set; }
        public required string Zipcode { get; set; }
        public Guid StateProvinceId { get; set; }
        public Guid CountryId { get; set; }
        public DateTime? HireDate { get; set; }
        public DateTime? TerminationDate { get; set; }
        public Guid RoleValueId { get; set; }
        public Guid DepartmentValueId { get; set; }
        public Guid StatusValueId { get; set; }
        public Guid LocationId { get; set; }
        public decimal? PayoutAmount { get; set; }
        public bool IsEmployeeOrderReview { get; set; }
        public required string UserName { get; set; }
        public required string Password { get; set; }
        public required string Pin { get; set; }
        public string Email { get; set; } = string.Empty;
        public required string EmployeeId { get; set; }
        public required string ContactPersonName { get; set; }
        public required string ContactPersonPhone { get; set; }
        public Guid ContactPersonRelationValueId { get; set; }
        public string? Comment { get; set; }

        public IdentityUser User { get; set; }
        public Guid UserId { get; set; }
    }
}
