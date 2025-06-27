namespace MAS.FloraFire.ClientPortal.WireServices.BloomNet.RequestDto;

public class MessageDenial : MessageBase
{
    // The parameterless constructor is for XML serialization
    protected MessageDenial() { }

    public MessageDenial(
        string sendingShopCode,
        string receivingShopCode,
        string fulfillingShopCode,
        Identifiers identifiers,
        string messageCreateTimestamp,
        string messageText
    )
        : base(
            messageType: MessageType.Denial,
            sendingShopCode: sendingShopCode,
            receivingShopCode: receivingShopCode,
            fulfillingShopCode: fulfillingShopCode,
            identifiers: identifiers,
            messageCreateTimestamp: messageCreateTimestamp,
            messageText: messageText
        ) { }
}
