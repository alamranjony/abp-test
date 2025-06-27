using System.Xml.Serialization;

namespace MAS.FloraFire.ClientPortal.WireServices.Teleflora.Requests;

public class TFETransactionHeader
{
    [XmlElement]
    public string ReceiverPSC { get; set; } = string.Empty;

    [XmlElement]
    public string ReceiverVSC { get; set; } = string.Empty;

    [XmlElement]
    public string ReceiverSequenceNumber { get; set; } = string.Empty;

    [XmlElement]
    public string SenderPSC { get; set; } = string.Empty;

    [XmlElement]
    public string SenderVSC { get; set; } = string.Empty;

    [XmlElement]
    public string SenderSequenceNumber { get; set; } = string.Empty;

    [XmlElement]
    public string Tid { get; set; } = string.Empty;
}
