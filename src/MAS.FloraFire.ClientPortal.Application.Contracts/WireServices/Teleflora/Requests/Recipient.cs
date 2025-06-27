using System.Collections.Generic;
using System.Xml.Serialization;

namespace MAS.FloraFire.ClientPortal.WireServices.Teleflora.Requests;

public class Recipient
{
    [XmlElement]
    public required string FirstName { get; set; }

    [XmlElement]
    public required string LastName { get; set; }

    [XmlArray("AddressLines")]
    [XmlArrayItem("AddressLine")]
    public required List<AddressLine> AddressLines { get; set; }

    [XmlElement]
    public required string City { get; set; }

    [XmlElement]
    public required string State { get; set; }

    [XmlElement]
    public required string PostalCode { get; set; }

    [XmlElement]
    public string Country { get; set; } = string.Empty;

    [XmlElement]
    public string Email { get; set; } = string.Empty;

    [XmlArray("Phones")]
    [XmlArrayItem("Phone")]
    public List<Phone> Phones { get; set; } = [];
}
