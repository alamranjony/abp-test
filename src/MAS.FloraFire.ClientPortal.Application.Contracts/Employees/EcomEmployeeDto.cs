namespace MAS.FloraFire.ClientPortal.Employees;

public class EcomEmployeeDto
{
    public required string Name { get; set; }
    public required string Email { get; set; }
    public required string AddressLine1 { get; set; }
    public string? AddressLine2 { get; set; }
    public required string TwoLetterISOCode { get; set; }
    public required string Abbreviation { get; set; }
    public required string City { get; set; }
    public required string Zip { get; set; }
    public required string PhoneNumber { get; set; }
    public required string Password { get; set; }
}
