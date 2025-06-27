using System;
using System.Xml.Serialization;

namespace MAS.FloraFire.ClientPortal.WireServices.Teleflora.Requests;

public class RequestHeader
{
    private const string Prefix = "uuid:";

    [XmlElement(Namespace = "http://schemas.xmlsoap.org/ws/2004/03/addressing")]
    public required string Action { get; set; }

    [XmlIgnore]
    public required Guid MessageId { get; set; }

    [XmlElement(Namespace = "http://schemas.xmlsoap.org/ws/2004/03/addressing")]
    public string MessageID
    {
        get => $"{Prefix}{MessageId.ToString()}";
        [Obsolete(
            "The 'MessageID' setter is only for XML serialization compatibility. To initialize the message id, set the 'MessageId' property directly.",
            error: true
        )]
        set =>
            throw new NotSupportedException(
                "Setting the 'MessageID' property is not supported. Use the 'MessageId' property to initialize the token."
            );
    }

    [XmlElement(Namespace = "http://schemas.xmlsoap.org/ws/2004/03/addressing")]
    public string To
    {
        get => "urn:TelefloraWebServices/Gateway";
        [Obsolete(
            "This setter exists only for XML serialization compatibility and should never be called directly.",
            error: true
        )]
        set => throw new NotSupportedException("Setting the 'To' property is not allowed.");
    }

    [XmlElement(Namespace = "http://schemas.xmlsoap.org/ws/2004/03/addressing")]
    public ReplyTo ReplyTo { get; set; } = new();

    [XmlElement(
        Namespace = "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd"
    )]
    public required Security Security { get; set; }
}
