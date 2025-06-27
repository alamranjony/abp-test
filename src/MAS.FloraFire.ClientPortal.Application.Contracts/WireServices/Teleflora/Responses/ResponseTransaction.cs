using System;
using System.Xml.Serialization;
using MAS.FloraFire.ClientPortal.WireServices.Teleflora.Requests;

namespace MAS.FloraFire.ClientPortal.WireServices.Teleflora.Responses;

public class TransactionResponse
{
    [XmlAttribute]
    public Guid TransactionGuid { get; set; }

    [XmlAttribute]
    public string LocalTime { get; set; } = string.Empty;

    [XmlAttribute]
    public int SortIndex { get; set; }

    [XmlAttribute]
    public string BundleId { get; set; } = string.Empty;

    [XmlAttribute]
    public string TransactionType { get; set; } = string.Empty;

    [XmlAttribute]
    public string DestinationId { get; set; } = string.Empty;

    [XmlAttribute]
    public string SourceId { get; set; } = string.Empty;

    [XmlElement]
    public Result? Result { get; set; }

    [XmlElement]
    public CDataContent? Header { get; set; }

    [XmlElement]
    public CDataContent? Body { get; set; }
}
