using System.Xml.Serialization;

namespace MAS.FloraFire.ClientPortal.WireServices.BloomNet.ResponseDto;

public class PendingMessage
{
    [XmlElement("total")]
    public int Total { get; set; }

    [XmlElement("numOfOrderMessages")]
    public int NumOfOrderMessages { get; set; }

    [XmlElement("numOfAckfMessages")]
    public int NumOfAckfMessages { get; set; }

    [XmlElement("numOfGeneralMessages")]
    public int NumOfGeneralMessages { get; set; }
}
