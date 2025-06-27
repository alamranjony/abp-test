using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace MAS.FloraFire.ClientPortal.WireServices.Teleflora.Requests;

public class IncomingEnvelope
{
    [XmlAttribute("GUID")]
    public required Guid GuidId { get; set; }

    [XmlAttribute("UserID")]
    public required string UserId { get; set; }

    [XmlAttribute]
    public required string Password { get; set; }

    [XmlAttribute]
    public int TransactionCount
    {
        get => Transactions?.Count ?? 0;
        [Obsolete(
            "The 'TransactionCount' setter is for XML serialization compatibility only and should not be set manually. The value is derived from the 'Transactions' list.",
            error: true
        )]
        set =>
            throw new NotSupportedException(
                "Setting the 'TransactionCount' property is not supported. The value is automatically calculated based on the number of items in the 'Transactions' list."
            );
    }

    [XmlAttribute]
    public string TWSXMLVersion { get; set; } = string.Empty;

    [XmlAttribute]
    public string DatabaseVersion { get; set; } = string.Empty;

    [XmlAttribute]
    public string CommsVendor { get; set; } = string.Empty;

    [XmlAttribute]
    public string CommsSoftwareVersion { get; set; } = string.Empty;

    [XmlAttribute]
    public string SoftwareVendor { get; set; } = string.Empty;

    [XmlAttribute]
    public string SoftwareVersion { get; set; } = string.Empty;

    [XmlArray("Transactions")]
    [XmlArrayItem("Transaction")]
    public List<Transaction>? Transactions { get; set; }
}
