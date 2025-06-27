using System;
using System.Xml.Serialization;

namespace MAS.FloraFire.ClientPortal.WireServices.Teleflora.Requests;

public class Transaction
{
    [XmlAttribute]
    public required Guid TransactionGuid { get; set; }

    [XmlAttribute]
    public required string LocalTime { get; set; }

    [XmlAttribute]
    public int SortIndex { get; set; }

    [XmlAttribute]
    public string? BundleId { get; set; }

    [XmlAttribute]
    public required string TransactionType { get; set; }

    [XmlAttribute]
    public string DestinationId { get; set; } = TelefloraDefaults.DestinationId;

    [XmlAttribute]
    public string SourceId { get; set; } = TelefloraDefaults.SourceId;

    [XmlElement]
    public CDataContent? Header { get; set; }

    [XmlElement]
    public CDataContent? Body { get; set; }
}
