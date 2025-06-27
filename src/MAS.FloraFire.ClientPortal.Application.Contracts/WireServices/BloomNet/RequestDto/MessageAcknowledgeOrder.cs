namespace MAS.FloraFire.ClientPortal.WireServices.BloomNet.RequestDto;

public class MessageAcknowledgeOrder : MessageBase
{
    // The parameterless constructor is for XML serialization
    protected MessageAcknowledgeOrder() { }

    public MessageAcknowledgeOrder(
        string sendingShopCode,
        string receivingShopCode,
        string fulfillingShopCode,
        Identifiers identifiers,
        string messageCreateTimestamp
    )
        : base(
            messageType: MessageType.Acknowledgement,
            sendingShopCode: sendingShopCode,
            receivingShopCode: receivingShopCode,
            fulfillingShopCode: fulfillingShopCode,
            identifiers: identifiers,
            messageCreateTimestamp: messageCreateTimestamp,
            messageText: null
        ) { }
}
