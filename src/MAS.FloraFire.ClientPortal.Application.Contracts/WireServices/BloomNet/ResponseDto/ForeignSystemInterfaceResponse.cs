using System.Collections.Generic;
using System.Xml.Serialization;
using MAS.FloraFire.ClientPortal.WireServices.BloomNet.RequestDto;

namespace MAS.FloraFire.ClientPortal.WireServices.BloomNet.ResponseDto;

[XmlRoot("foreignSystemInterface")]
public class ForeignSystemInterfaceResponse
{
    [XmlArray("errors")]
    [XmlArrayItem("error")]
    public List<ErrorResponse>? Errors { get; set; }

    [XmlElement("messagesOnOrder")]
    public List<MessagesOnOrder> MessagesOnOrder { get; set; } = [];

    [XmlElement("pendingMessages")]
    public PendingMessage? PendingMessages { get; set; }
}
