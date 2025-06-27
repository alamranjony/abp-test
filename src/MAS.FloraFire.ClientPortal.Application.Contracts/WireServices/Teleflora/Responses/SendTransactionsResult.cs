using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace MAS.FloraFire.ClientPortal.WireServices.Teleflora.Responses;

public class SendTransactionsResult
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
    public string? TWSXMLVersion { get; set; }

    [XmlArray("Transactions")]
    [XmlArrayItem("Transaction")]
    public List<TransactionResponse> Transactions { get; set; } = [];

    [XmlElement]
    public OverallResult OverallResult { get; set; } = new();
}
