namespace MAS.FloraFire.ClientPortal.WireServices.WireServiceMessages;

public enum MasDirectMessageType
{
    Ask = 50,
    Response,
    Cancel,
    RefuseOrder,
    GeneralMessage,
    Deny,
    Reject,
    MessageDispute,
    ConfirmationMessage,
    Validation,
    DNR,
    Inclog,
    RescindDispute,
    Inquiry,
    ConfirmDenial,
    PriceChange,
    ConfirmCancel,
    Acknowledgement,
    InternetOrder,
    ServiceOrder,
    DeliveryOut,
    DeliveryConfirmation,
}
