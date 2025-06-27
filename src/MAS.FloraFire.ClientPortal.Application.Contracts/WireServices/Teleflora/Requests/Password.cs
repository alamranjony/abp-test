using System;
using System.Xml.Serialization;

namespace MAS.FloraFire.ClientPortal.WireServices.Teleflora.Requests;

public class Password
{
    [XmlAttribute]
    public string Type
    {
        get =>
            "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-username-token-profile-1.0#PasswordText";
        [Obsolete(
            "This setter exists only for XML serialization compatibility and should never be called directly.",
            error: true
        )]
        set => throw new NotSupportedException("Setting the 'Type' property is not allowed.");
    }

    [XmlText]
    public required string Value { get; set; }
}
