using Newtonsoft.Json;

namespace MAS.FloraFire.ClientPortal.WireServices.Teleflora.ShopSync;

public class ShopResponseTeleFlora
{
    [JsonProperty("PACT_NO")]
    public required string ShopCode { get; set; }

    [JsonProperty("GROUP")]
    public int Group { get; set; }

    [JsonProperty("STATE")]
    public required string State { get; set; }

    [JsonProperty("CITY")]
    public required string City { get; set; }

    [JsonProperty("COUNTRY")]
    public required string Country { get; set; }

    [JsonProperty("SHOP-NAME")]
    public required string ShopName { get; set; }

    [JsonProperty("PH1A")]
    public required string PrimaryPhone { get; set; }

    [JsonProperty("PH-CD1")]
    public required string PrimaryPhoneCode { get; set; }

    [JsonProperty("PHONE2")]
    public string SecondaryPhone { get; set; } = string.Empty;

    [JsonProperty("PH-CD2")]
    public string SecondaryPhoneCode { get; set; } = string.Empty;

    [JsonProperty("CLOSE_1")]
    public string ClosingTimeMonday { get; set; } = string.Empty;

    [JsonProperty("CLOSE_2")]
    public string ClosingTimeTuesday { get; set; } = string.Empty;

    [JsonProperty("CLOSE_3")]
    public string ClosingTimeWednesday { get; set; } = string.Empty;

    [JsonProperty("CLOSE_4")]
    public string ClosingTimeThursday { get; set; } = string.Empty;

    [JsonProperty("CLOSE_5")]
    public string ClosingTimeFriday { get; set; } = string.Empty;

    [JsonProperty("CLOSE_6")]
    public string ClosingTimeSaturday { get; set; } = string.Empty;

    [JsonProperty("CLOSE_7")]
    public string ClosingTimeSunday { get; set; } = string.Empty;

    [JsonProperty("MRK1")]
    public string Product1 { get; set; } = string.Empty;

    [JsonProperty("MRK2")]
    public string Product2 { get; set; } = string.Empty;

    [JsonProperty("MRK3")]
    public string Product3 { get; set; } = string.Empty;

    [JsonProperty("MRK4")]
    public string Product4 { get; set; } = string.Empty;

    [JsonProperty("MRK5")]
    public string Product5 { get; set; } = string.Empty;

    [JsonProperty("MRK6")]
    public string Product6 { get; set; } = string.Empty;

    [JsonProperty("MRK7")]
    public string Product7 { get; set; } = string.Empty;

    [JsonProperty("MRK8")]
    public string Product8 { get; set; } = string.Empty;

    [JsonProperty("MRK9")]
    public string Product9 { get; set; } = string.Empty;

    [JsonProperty("AMT1")]
    public decimal Amount1 { get; set; }

    [JsonProperty("AMT2")]
    public decimal Amount2 { get; set; }

    [JsonProperty("AMT3")]
    public decimal Amount3 { get; set; }

    [JsonProperty("AMT4")]
    public decimal Amount4 { get; set; }

    [JsonProperty("AMT5")]
    public decimal Amount5 { get; set; }

    [JsonProperty("AMT6")]
    public decimal Amount6 { get; set; }

    [JsonProperty("AMT7")]
    public decimal Amount7 { get; set; }

    [JsonProperty("AMT8")]
    public decimal Amount8 { get; set; }

    [JsonProperty("AMT9")]
    public decimal Amount9 { get; set; }

    [JsonProperty("SHOP-ZIP")]
    public required string ShopZip { get; set; }

    [JsonProperty("SHOP-CITY")]
    public required string ShopCity { get; set; }

    [JsonProperty("SHOP-STATE")]
    public required string ShopState { get; set; }

    [JsonProperty("X-MIN-ORD")]
    public decimal MinimumOrderAmount { get; set; }
}
