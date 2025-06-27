using System;
using System.Xml.Serialization;

namespace MAS.FloraFire.ClientPortal.WireServices.Teleflora.Requests;

public class UsernameToken
{
    private const string Prefix = "SecurityToken-";

    [XmlIgnore]
    public required Guid TokenId { get; set; }

    [XmlAttribute(
        Namespace = "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd"
    )]
    public string Id
    {
        get => $"{Prefix}{TokenId.ToString()}";
        [Obsolete(
            "The 'Id' setter is only for XML serialization compatibility. To initialize the token, set the 'TokenId' property directly.",
            error: true
        )]
        set =>
            throw new NotSupportedException(
                "Setting the 'Id' property is not supported. Use the 'TokenId' property to initialize the token."
            );
    }

    [XmlElement(
        Namespace = "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd"
    )]
    public required string Username { get; set; }

    [XmlElement(
        Namespace = "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-secext-1.0.xsd"
    )]
    public required Password Password { get; set; }

    [XmlElement(
        Namespace = "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd"
    )]
    public required DateTime Created { get; set; }
}
