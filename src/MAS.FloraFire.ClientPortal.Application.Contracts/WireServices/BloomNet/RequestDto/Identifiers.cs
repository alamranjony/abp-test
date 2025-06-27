using System.Xml.Serialization;

namespace MAS.FloraFire.ClientPortal.WireServices.BloomNet.RequestDto;

public class Identifiers
{
    [XmlElement("generalIdentifiers")]
    public GeneralIdentifiers GeneralIdentifiers { get; set; }

    // The parameterless constructor is for XML serialization
    protected Identifiers() { }

    public Identifiers(GeneralIdentifiers generalIdentifiers)
    {
        GeneralIdentifiers = generalIdentifiers;
    }
}
