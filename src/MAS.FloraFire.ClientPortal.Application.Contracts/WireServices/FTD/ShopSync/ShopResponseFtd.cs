namespace MAS.FloraFire.ClientPortal.WireServices.FTD.ShopSync;

using System.Collections.Generic;
using System.Xml.Serialization;

[XmlRoot(
    "FTD",
    Namespace = "http://iris01.ftdi.com/XML/ExternalMemberCodificationDefinition/v1.12"
)]
public class ShopResponseFtd
{
    [XmlElement("Member")]
    public List<Member> Members { get; set; } = [];
}
