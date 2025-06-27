using System.Collections.Generic;
using Newtonsoft.Json;

namespace MAS.FloraFire.ClientPortal.WireServices.MasDirect;

public class MasShopResponse
{
    [JsonProperty("Florists")]
    public List<MasShop> MasShops { get; set; } = [];
}
