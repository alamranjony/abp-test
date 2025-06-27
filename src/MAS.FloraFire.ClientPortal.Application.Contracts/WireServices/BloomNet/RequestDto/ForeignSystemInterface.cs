using System.Xml.Serialization;

namespace MAS.FloraFire.ClientPortal.WireServices.BloomNet.RequestDto;

[XmlRoot("foreignSystemInterface")]
public class ForeignSystemInterface
{
    [XmlElement("security")]
    public Security Security { get; set; }

    [XmlElement("messagesOnOrder")]
    public MessagesOnOrder MessagesOnOrder { get; set; }

    // The parameterless constructor is for XML serialization
    protected ForeignSystemInterface() { }

    public ForeignSystemInterface(Security security, MessagesOnOrder messagesOnOrder)
    {
        Security = security;
        MessagesOnOrder = messagesOnOrder;
    }
}
