using System.Collections.Generic;
using System.Xml.Serialization;
using MAS.FloraFire.ClientPortal.WireServices.BloomNet.ResponseDto;

namespace MAS.FloraFire.ClientPortal.WireServices.BloomNet.RequestDto;

public class MessagesOnOrder
{
    [XmlElement("messageCount")]
    public int MessageCount { get; set; }

    [XmlElement("messageOrder")]
    public List<MessageOrder>? MessageOrders { get; set; }

    [XmlElement("messageInqr")]
    public List<MessageInquiry>? MessageInquiries { get; set; }

    [XmlElement("messageRjct")]
    public List<MessageReject>? MessageRejects { get; set; }

    [XmlElement("messageDeni")]
    public List<MessageDenial>? MessageDenials { get; set; }

    [XmlElement("messageCanc")]
    public List<MessageCancel>? MessageCancels { get; set; }

    [XmlElement("messageAckf")]
    public List<MessageAcknowledgeOrder>? MessageAcknowledgeOrders { get; set; }

    [XmlElement("messageDspc")]
    public List<MessageConfirmDispute>? MessageConfirmDisputes { get; set; }

    [XmlElement("messageConf")]
    public List<MessageCancelConfirm>? MessageCancelConfirms { get; set; }

    [XmlElement("messageDlca")]
    public List<MessageDeliveryAttempted>? MessageDeliveryAttempteds { get; set; }

    [XmlElement("messageDlcf")]
    public List<MessageDeliveryConfirmation>? MessageDeliveryConfirmations { get; set; }

    [XmlElement("messageDspd")]
    public List<MessageDenyDispute>? MessageDenyDisputes { get; set; }

    [XmlElement("messageDspr")]
    public List<MessageRescindDispute>? MessageRescindDisputes { get; set; }

    [XmlElement("messageAckb")]
    public List<MessageAcknowledgmentResponse>? MessageAcknowledgmentResponses { get; set; }

    [XmlElement("messageDisp")]
    public List<MessageSendDispute>? MessageSendDisputes { get; set; }

    [XmlElement("messagePchg")]
    public List<MessagePriceChange>? MessagePriceChanges { get; set; }

    [XmlElement("messageDlou")]
    public List<MessageDeliveryOutbound>? MessageDeliveryOutbounds { get; set; }

    [XmlElement("messageResp")]
    public List<MessageResponse>? MessageResponses { get; set; }
}
