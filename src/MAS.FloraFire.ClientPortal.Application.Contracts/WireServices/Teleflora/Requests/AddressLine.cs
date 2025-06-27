using System.Xml.Serialization;

namespace MAS.FloraFire.ClientPortal.WireServices.Teleflora.Requests;

public class AddressLine
{
    [XmlAttribute]
    public required int Line { get; set; }

    [XmlText]
    public required string Address { get; set; }
}
