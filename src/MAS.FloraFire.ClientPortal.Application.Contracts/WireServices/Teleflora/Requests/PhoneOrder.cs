using System.Xml.Serialization;

namespace MAS.FloraFire.ClientPortal.WireServices.Teleflora.Requests;

public class PhoneOrder
{
    [XmlAttribute]
    public required string VSC { get; set; }

    [XmlAttribute]
    public required decimal Price { get; set; }

    [XmlAttribute]
    public required int OccasionCode { get; set; }

    [XmlAttribute]
    public required string Date { get; set; }

    [XmlAttribute]
    public required string RecipientName { get; set; }
}
