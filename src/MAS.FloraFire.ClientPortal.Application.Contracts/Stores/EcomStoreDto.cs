namespace MAS.FloraFire.ClientPortal.Stores
{
    public class EcomStoreDto
    {
        public string StoreCode { get; set; }
        public string StoreName { get; set; }
        public string ContactName { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public string? AddressCont { get; set; }
        public string? TwoLetterISOCode { get; set; }
        public string? Abbreviation { get; set; }
        public string City { get; set; }
        public string Zip { get; set; }
        public string PhoneNumber { get; set; }
        public string TimeZoneId { get; set; }
        public string? FaxNumber { get; set; }
        public bool IsPrimaryStore { get; set; }
        public bool IsAddOnMasDirectory { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }
    }
}
