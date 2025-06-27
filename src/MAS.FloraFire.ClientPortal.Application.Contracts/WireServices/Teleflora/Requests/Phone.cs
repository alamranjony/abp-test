using System.Xml.Serialization;

namespace MAS.FloraFire.ClientPortal.WireServices.Teleflora.Requests;

public class Phone
{
    [XmlAttribute]
    public required int Preference { get; set; }

    [XmlText]
    public required string Number { get; set; }
}
