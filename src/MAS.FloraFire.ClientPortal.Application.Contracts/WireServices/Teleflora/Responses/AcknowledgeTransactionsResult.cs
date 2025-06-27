using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace MAS.FloraFire.ClientPortal.WireServices.Teleflora.Responses;

public class AcknowledgeTransactionsResult
{
    [XmlAttribute("GUID")]
    public Guid GuidId { get; set; }

    [XmlAttribute("UserID")]
    public required string UserId { get; set; }

    [XmlAttribute]
    public required string Password { get; set; }

    [XmlAttribute]
    public int TransactionCount { get; set; }

    [XmlAttribute]
    public int WaitTimeBeforeNextCall { get; set; }

    [XmlAttribute]
    public string? TWSXMLVersion { get; set; }

    [XmlAttribute]
    public string? CommsSoftwareVersion { get; set; }

    [XmlAttribute]
    public string? CommsVendor { get; set; }

    [XmlAttribute]
    public string? SoftwareVersion { get; set; }

    [XmlAttribute]
    public string? DatabaseVersion { get; set; }

    [XmlArray("Transactions")]
    [XmlArrayItem("Transaction")]
    public List<TransactionResponse> Transactions { get; set; } = [];

    [XmlElement]
    public OverallResult OverallResult { get; set; } = new();
}
