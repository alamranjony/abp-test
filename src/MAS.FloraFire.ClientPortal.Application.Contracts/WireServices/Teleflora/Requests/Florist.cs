using System.Collections.Generic;
using System.Xml.Serialization;

namespace MAS.FloraFire.ClientPortal.WireServices.Teleflora.Requests;

public class Florist
{
    [XmlElement]
    public required string Name { get; set; }

    [XmlElement]
    public required string City { get; set; }

    [XmlElement]
    public required string State { get; set; }

    [XmlArray("Phones")]
    [XmlArrayItem("Phone")]
    public List<Phone> Phones { get; set; } = [];

    [XmlElement]
    public Recipient? Recipient { get; set; }

    [XmlElement]
    public decimal Price { get; set; }

    [XmlElement]
    public string? DeliveryDate { get; set; }

    [XmlElement]
    public string? OrderDate { get; set; }

    [XmlElement]
    public string? SequenceNumber { get; set; }
}
