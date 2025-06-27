namespace MAS.FloraFire.ClientPortal.WireServices.FlowerShopNetwork;

public static class FlowerShopNetworkUrls
{
    public const string Key = "WireServices:FlowerShopNetworkBaseUrl";
    public const string GetTokenUrl = "/API/ForeignSystem.apiGetPosToken?username={0}&password={1}";

    /// <summary>
    /// Fetches incoming orders waiting to be accepted or refused.
    /// </summary>
    public const string ReceiveOrdersUrl = "/RelayOrder.apiReceiveOrders?__token={0}";
    public const string SearchFloristUrl = "/RelayUtil.apiSearchFlorists?__token={0}";
    public const string SendOrderUrl = "/RelayOrder.apiSendOrder";

    /// <summary>
    /// Retrieves details of a specific order (sent or received).
    /// </summary>
    public const string GetOrderUrl = "/RelayOrder.apiGetOrder";
    public const string AcceptOrderUrl = "/RelayOrder.apiAcceptOrder";
    public const string RefuseOrderUrl = "/RelayOrder.apiRefuseOrder";
    public const string ConfirmDeliveryUrl = "/RelayOrder.apiConfirmDelivery";
    public const string GetDeliveryConfirmationUrl = "/RelayOrder.apiGetDeliveryConfirmation";
}
