namespace MAS.FloraFire.ClientPortal.WireServices.WireServiceMessages;

public enum FTDMessageType
{
    GeneralMessage = 200,
    Order,
    Receive,
    Reject,
    Cancel,
    ConfirmCancel,
    DenyCancel,
    Ask,
    Answer,
}
