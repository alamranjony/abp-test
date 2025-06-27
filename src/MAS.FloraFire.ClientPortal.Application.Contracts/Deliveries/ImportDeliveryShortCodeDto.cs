namespace MAS.FloraFire.ClientPortal.Deliveries;

public class ImportDeliveryShortCodeDto
{
    public required string ShortCode { get; set; }
    public required string LocationName { get; set; }
    public required string Address1 { get; set; }
    public string? Address2 { get; set; }
    public required string Country { get; set; }
    public required string StateProvince { get; set; }
    public required string City { get; set; }
    public required string ZipCode { get; set; }
    public required string TypeofDelivery { get; set; }
    public DeliveryType DeliveryType { get; set; }
    public string? PhoneNumber { get; set; }
    public string? SpecialInstruction { get; set; }
    public bool UseDefaultDeliveryCharge { get; set; }
    public decimal SpecialDeliveryCharge { get; set; }
    public string? StoreCode { get; set; }
    public string? DeliveryZone { get; set; }
}
