using System.Xml.Serialization;

namespace MAS.FloraFire.ClientPortal.WireServices.Teleflora.Responses;

public class AcknowledgeTransactionsResponse
{
    [XmlElement("AckTransactionsResult")]
    public required AcknowledgeTransactionsResult AcknowledgeTransactionsResult { get; set; }
}