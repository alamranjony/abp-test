namespace MAS.FloraFire.ClientPortal.WireServices.MasDirect;

public enum MessageType
{
    FloristOrder = 0,
    Inquiry = 1,
    Response = 2,
    CancelOrder = 3, // Sender
    RejectOrder = 4, // Fulfiller
    ForwardOrder = 5,
    General = 6,
    DenialOfCancel = 7,
    Dispute = 9,
    Reserved = 10,
    Confirmation = 11,
    Information = 12,
    RecMessage = 13, // System Reserved
    ReportOfOrder = 14, // System Reserved
    DenyDispute = 15, // Fulfiller
    CancelDispute = 16, // Sender
    PriceChange = 18,
    SystemAcknowledgement = 23,
    DeliveryOut = 25,
    DeliveryConfirmation = 26,
    OfflineAfterHours = 27,
    InternetOrder = 28,
    ServiceAfterHours = 29,
    OfflineOrder = 30,
    GiftCard = 31,
    PromoGiftCard = 32,
}
