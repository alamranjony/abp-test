namespace MAS.FloraFire.ClientPortal.WireServices.WireServiceMessages;

public enum BloomNetMessageType
{
    Inquiry = 1,
    Ask,
    Response,
    CancelOrder,
    Reject,
    Forward,
    Denial,
    ConfirmDelivery,
    DeliveryOut,
    DisputeOrder,
    ConfirmOrder,
    ConfirmDispute,
    DenyDispute,
    RescindDispute,
    Acknowledgement,
    AcknowledgeOrder,
}
