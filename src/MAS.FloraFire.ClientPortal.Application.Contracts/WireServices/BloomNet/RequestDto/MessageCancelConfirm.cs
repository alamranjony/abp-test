namespace MAS.FloraFire.ClientPortal.WireServices.BloomNet.RequestDto;

public class MessageCancelConfirm : MessageBase
{
    // The parameterless constructor is for XML serialization
    protected MessageCancelConfirm() { }

    public MessageCancelConfirm(
        string sendingShopCode,
        string receivingShopCode,
        string fulfillingShopCode,
        Identifiers identifiers,
        string? messageCreateTimestamp,
        string? messageText
    )
        : base(
            messageType: MessageType.CancelConfirmation,
            sendingShopCode: sendingShopCode,
            receivingShopCode: receivingShopCode,
            fulfillingShopCode: fulfillingShopCode,
            identifiers: identifiers,
            messageCreateTimestamp: messageCreateTimestamp,
            messageText: messageText
        ) { }
}
