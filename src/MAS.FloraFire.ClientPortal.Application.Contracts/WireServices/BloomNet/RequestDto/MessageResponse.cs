namespace MAS.FloraFire.ClientPortal.WireServices.BloomNet.RequestDto;

public class MessageResponse : MessageBase
{
    protected MessageResponse() { }

    public MessageResponse(
        string sendingShopCode,
        string receivingShopCode,
        string fulfillingShopCode,
        Identifiers identifiers,
        string messageCreateTimestamp,
        string messageText
    )
        : base(
            messageType: MessageType.Response,
            sendingShopCode: sendingShopCode,
            receivingShopCode: receivingShopCode,
            fulfillingShopCode: fulfillingShopCode,
            identifiers: identifiers,
            messageCreateTimestamp: messageCreateTimestamp,
            messageText: messageText
        ) { }
}
