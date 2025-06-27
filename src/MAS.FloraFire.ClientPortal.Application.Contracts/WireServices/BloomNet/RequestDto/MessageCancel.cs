namespace MAS.FloraFire.ClientPortal.WireServices.BloomNet.RequestDto;

public class MessageCancel : MessageBase
{
    // The parameterless constructor is for XML serialization
    protected MessageCancel() { }

    public MessageCancel(
        string sendingShopCode,
        string receivingShopCode,
        string fulfillingShopCode,
        Identifiers identifiers,
        string? messageCreateTimestamp = null,
        string? messageText = null
    )
        : base(
            messageType: MessageType.Cancel,
            sendingShopCode: sendingShopCode,
            receivingShopCode: receivingShopCode,
            fulfillingShopCode: fulfillingShopCode,
            identifiers: identifiers,
            messageCreateTimestamp: messageCreateTimestamp,
            messageText: messageText
        ) { }
}
