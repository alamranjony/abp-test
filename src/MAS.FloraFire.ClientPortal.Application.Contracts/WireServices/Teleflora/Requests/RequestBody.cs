using System.Xml.Serialization;

namespace MAS.FloraFire.ClientPortal.WireServices.Teleflora.Requests;

public class RequestBody
{
    [XmlIgnore]
    private object? _transaction;

    [XmlElement(
        ElementName = "AckTransactions",
        Namespace = "http://www.teleflora.com/webservices/"
    )]
    public AcknowledgeTransaction? AcknowledgeTransaction
    {
        get => _transaction as AcknowledgeTransaction;
        set => _transaction = value;
    }

    [XmlElement(
        ElementName = "ReceiveTransactions",
        Namespace = "http://www.teleflora.com/webservices/"
    )]
    public ReceiveTransaction? ReceiveTransaction
    {
        get => _transaction as ReceiveTransaction;
        set => _transaction = value;
    }

    [XmlElement(
        ElementName = "SendTransactions",
        Namespace = "http://www.teleflora.com/webservices/"
    )]
    public SendTransaction? SendTransaction
    {
        get => _transaction as SendTransaction;
        set => _transaction = value;
    }

    public bool ShouldSerializeAcknowledgeTransaction() => _transaction is AcknowledgeTransaction;

    public bool ShouldSerializeReceiveTransaction() => _transaction is ReceiveTransaction;

    public bool ShouldSerializeSendTransaction() => _transaction is SendTransaction;
}
