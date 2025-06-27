using System.Xml.Serialization;

namespace MAS.FloraFire.ClientPortal.WireServices.Teleflora.Responses;

public class ResponseBody
{
    [XmlElement("AckTransactionsResponse", Namespace = "http://www.teleflora.com/webservices/")]
    public AcknowledgeTransactionsResponse? AcknowledgeTransactionsResponse { get; set; }

    [XmlElement(Namespace = "http://www.teleflora.com/webservices/")]
    public ReceiveTransactionsResponse? ReceiveTransactionsResponse { get; set; }

    [XmlElement(Namespace = "http://www.teleflora.com/webservices/")]
    public SendTransactionsResponse? SendTransactionsResponse { get; set; }
}
