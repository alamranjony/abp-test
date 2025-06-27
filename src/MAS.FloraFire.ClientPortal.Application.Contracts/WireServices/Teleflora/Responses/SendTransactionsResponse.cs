using System.Xml.Serialization;

namespace MAS.FloraFire.ClientPortal.WireServices.Teleflora.Responses;

public class SendTransactionsResponse
{
    [XmlElement]
    public required SendTransactionsResult SendTransactionsResult { get; set; }
}