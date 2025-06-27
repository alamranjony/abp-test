using System.Xml.Serialization;

namespace MAS.FloraFire.ClientPortal.WireServices.BloomNet.RequestDto;

public class RedeliveryDetails
{
    [XmlElement("notes")]
    public string? Notes { get; set; }
}
