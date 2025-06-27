using System;
using System.ComponentModel.DataAnnotations;
using MAS.FloraFire.ClientPortal.PhoneDirectories;

namespace MAS.FloraFire.ClientPortal.Employees;

public class CreateUpdateEmployeeDto
{
    [Required]
    [StringLength(200)]
    public required string FirstName { get; set; }

    [StringLength(200)]
    public string? MiddleName { get; set; }

    [Required]
    [StringLength(200)]
    public required string LastName { get; set; }

    [Required]
    [StringLength(500)]
    public required string DisplayName { get; set; }

    [StringLength(500)]
    public required string Address1 { get; set; }

    [StringLength(500)]
    public string? Address2 { get; set; }

    [StringLength(500)]
    public required string City { get; set; }

    [StringLength(20)]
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

    [Required]
    [StringLength(500)]
    public required string UserName { get; set; }

    [Required]
    [StringLength(100)]
    public required string Password { get; set; }

    [Required]
    [StringLength(10)]
    public required string Pin { get; set; }
    public string Email { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    public required string EmployeeId { get; set; }

    [Required]
    [StringLength(200)]
    public required string ContactPersonName { get; set; }

    [Required]
    [StringLength(50)]
    public required string ContactPersonPhone { get; set; }

    public Guid ContactPersonRelationValueId { get; set; }

    public string? Comment { get; set; }

    [Required]
    public NumberType PhoneNumberType { get; set; }

    [Required]
    [StringLength(50)]
    public required string PhoneNumber { get; set; }

    public Guid? UserId { get; set; }
    public bool IsActive { get; set; }
}
