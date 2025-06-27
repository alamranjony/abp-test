using System.Collections.Generic;
using Newtonsoft.Json;

namespace MAS.FloraFire.ClientPortal.WireServices.MasDirect;

public class MasShop
{
    [JsonProperty("FloristId")]
    public long FloristId { get; set; }

    [JsonProperty("ShopName")]
    public string ShopName { get; set; } = string.Empty;

    [JsonProperty("CountryCode")]
    public string CountryCode { get; set; } = string.Empty;

    [JsonProperty("MasDirectId")]
    public string MasDirectId { get; set; } = string.Empty;

    [JsonProperty("ContactName")]
    public string ContactName { get; set; } = string.Empty;

    [JsonProperty("AddressLine1")]
    public string AddressLine1 { get; set; } = string.Empty;

    [JsonProperty("AddressLine2")]
    public string AddressLine2 { get; set; } = string.Empty;

    [JsonProperty("City")]
    public string City { get; set; } = string.Empty;

    [JsonProperty("State")]
    public string State { get; set; } = string.Empty;

    [JsonProperty("Country")]
    public string Country { get; set; } = string.Empty;

    [JsonProperty("Zip")]
    public string Zip { get; set; } = string.Empty;

    [JsonProperty("Phone")]
    public string Phone { get; set; } = string.Empty;

    [JsonProperty("Email")]
    public string Email { get; set; } = string.Empty;

    [JsonProperty("Language")]
    public string Language { get; set; } = string.Empty;

    [JsonProperty("TimeZone")]
    public string TimeZone { get; set; } = string.Empty;

    [JsonProperty("CurrencyCode")]
    public string CurrencyCode { get; set; } = string.Empty;

    [JsonProperty("FloristStatus")]
    public string FloristStatus { get; set; } = string.Empty;

    [JsonProperty("IsSundayOpen")]
    public string? IsSundayOpen { get; set; }

    [JsonProperty("WebUrl")]
    public string WebUrl { get; set; } = string.Empty;

    [JsonProperty("MinOrderAmount")]
    public string MinOrderAmount { get; set; } = string.Empty;

    [JsonProperty("DeliveryFee")]
    public string DeliveryFee { get; set; } = string.Empty;

    [JsonProperty("SpecialMinAmount")]
    public string SpecialMinAmount { get; set; } = string.Empty;

    [JsonProperty("SpecialDeliveryFee")]
    public string SpecialDeliveryFee { get; set; } = string.Empty;

    [JsonProperty("Store")]
    public string Store { get; set; } = string.Empty;

    [JsonProperty("ClientId")]
    public string ClientId { get; set; } = string.Empty;

    [JsonProperty("FloristMemberships")]
    public List<FloristMemeberShip> FloristMemberships { get; set; } = [];
}
