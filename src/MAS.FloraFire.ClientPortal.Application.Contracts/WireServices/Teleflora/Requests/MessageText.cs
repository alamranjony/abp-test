using System.Xml.Serialization;

namespace MAS.FloraFire.ClientPortal.WireServices.Teleflora.Requests;

public class MessageText
{
    [XmlAttribute]
    public int Line { get; set; }

    [XmlText]
    public string Message { get; set; } = string.Empty;
}
