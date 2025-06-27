using System.Collections.Generic;
using System.Xml.Serialization;
using MAS.FloraFire.ClientPortal.WireServices.BloomNet.RequestDto;

namespace MAS.FloraFire.ClientPortal.WireServices.BloomNet.ResponseDto;

public class MessageAcknowledgmentResponse : MessageBase
{
    [XmlArray("errors")]
    [XmlArrayItem("error")]
    public List<ErrorResponse>? Errors { get; set; }

    // The parameterless constructor is for XML serialization
    protected MessageAcknowledgmentResponse() { }

    public MessageAcknowledgmentResponse(
        MessageType messageType,
        string sendingShopCode,
        string receivingShopCode,
        string fulfillingShopCode,
        Identifiers identifiers,
        string? messageCreateTimestamp = null,
        List<ErrorResponse>? errors = null
    )
        : base(
            messageType: messageType,
            sendingShopCode: sendingShopCode,
            receivingShopCode: receivingShopCode,
            fulfillingShopCode: fulfillingShopCode,
            identifiers: identifiers,
            messageCreateTimestamp: messageCreateTimestamp,
            messageText: null
        )
    {
        Errors = errors;
    }
}
