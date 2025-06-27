using System.Xml.Serialization;

namespace MAS.FloraFire.ClientPortal.WireServices.Teleflora.Responses;

public class ReceiveTransactionsResponse
{
    [XmlElement]
    public required ReceiveTransactionsResult ReceiveTransactionsResult { get; set; }
}
