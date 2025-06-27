using System;
using System.Xml.Serialization;

namespace MAS.FloraFire.ClientPortal.WireServices.Teleflora.Requests;

public class ReplyTo
{
    [XmlElement(Namespace = "http://schemas.xmlsoap.org/ws/2004/03/addressing")]
    public string Address
    {
        get => "http://schemas.xmlsoap.org/ws/2004/03/addressing/role/anonymous";
        [Obsolete(
            "This setter exists only for XML serialization compatibility and should never be called directly.",
            error: true
        )]
        set => throw new NotSupportedException("Setting the 'Address' property is not allowed.");
    }
}
