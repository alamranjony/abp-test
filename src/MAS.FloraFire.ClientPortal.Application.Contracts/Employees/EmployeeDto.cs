using MAS.FloraFire.ClientPortal.PhoneDirectories;
using System;
using Volo.Abp.Application.Dtos;
using Volo.Abp.MultiTenancy;

namespace MAS.FloraFire.ClientPortal.Employees;

public class EmployeeDto : FullAuditedEntityDto<Guid>, IMultiTenant
{
    public Guid? TenantId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string? MiddleName { get; set; }
    public string LastName { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string Address1 { get; set; } = string.Empty;
    public string? Address2 { get; set; }
    public string City { get; set; } = string.Empty;
    public string Zipcode { get; set; } = string.Empty;
    public Guid StateProvinceId { get; set; }
    public string StateProvince { get; set; } = string.Empty;
    public Guid CountryId { get; set; }
    public string Country { get; set; } = string.Empty;
    public DateTime? HireDate { get; set; }
    public DateTime? TerminationDate { get; set; }
    public Guid RoleValueId { get; set; }
    public string Role { get; set; } = string.Empty;
    public Guid DepartmentValueId { get; set; }
    public string Department { get; set; } = string.Empty;
    public Guid StatusValueId { get; set; }
    public string Status { get; set; } = string.Empty;
    public Guid LocationId { get; set; }
    public string StoreName { get; set; } = string.Empty;
    public decimal? PayoutAmount { get; set; }
    public bool IsEmployeeOrderReview { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Pin { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string EmployeeId { get; set; } = string.Empty;
    public string ContactPersonName { get; set; } = string.Empty;
    public string ContactPersonPhone { get; set; } = string.Empty;
    public Guid ContactPersonRelationValueId { get; set; }
    public string ContactPersonRelation { get; set; } = string.Empty;
    public string? Comment { get; set; }
    public NumberType PhoneNumberType { get; set; }
    public string PhoneNumberTypeName => PhoneNumberType.ToString();
    public string PhoneNumber { get; set; } = string.Empty;
    public Guid UserId { get; set; }
}
