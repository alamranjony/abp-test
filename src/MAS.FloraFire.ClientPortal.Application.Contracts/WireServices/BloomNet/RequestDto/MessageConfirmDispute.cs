namespace MAS.FloraFire.ClientPortal.WireServices.BloomNet.RequestDto;

public class MessageConfirmDispute : MessageBase
{
    // The parameterless constructor is for XML serialization
    protected MessageConfirmDispute() { }

    public MessageConfirmDispute(
        string sendingShopCode,
        string receivingShopCode,
        string fulfillingShopCode,
        Identifiers identifiers,
        string messageCreateTimestamp,
        string messageText
    )
        : base(
            messageType: MessageType.DisputeConfirm,
            sendingShopCode: sendingShopCode,
            receivingShopCode: receivingShopCode,
            fulfillingShopCode: fulfillingShopCode,
            identifiers: identifiers,
            messageCreateTimestamp: messageCreateTimestamp,
            messageText: messageText
        ) { }
}
