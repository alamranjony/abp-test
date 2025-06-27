using System.Xml.Serialization;

namespace MAS.FloraFire.ClientPortal.WireServices.BloomNet.RequestDto;

public class GeneralIdentifiers
{
    [XmlElement("bmtOrderNumber")]
    public string? BmtOrderNumber { get; set; }

    [XmlElement("bmtSeqNumberOfOrder")]
    public string? BmtSeqNumberOfOrder { get; set; }

    [XmlElement("bmtSeqNumberOfMessage")]
    public string? BmtSeqNumberOfMessage { get; set; }

    [XmlElement("externalShopOrderNumber")]
    public string? ExternalShopOrderNumber { get; set; }

    [XmlElement("externalShopMessageNumber")]
    public string? ExternalShopMessageNumber { get; set; }

    [XmlElement("inwireSequenceNo")]
    public string? InWireSequenceNo { get; set; }

    // The parameterless constructor is for XML serialization
    protected GeneralIdentifiers() { }

    public GeneralIdentifiers(
        string? bmtOrderNumber = null,
        string? bmtSeqNumberOfOrder = null,
        string? bmtSeqNumberOfMessage = null,
        string? externalShopOrderNumber = null,
        string? externalShopMessageNumber = null,
        string? inWireSequenceNo = null
    )
    {
        BmtOrderNumber = bmtOrderNumber;
        BmtSeqNumberOfOrder = bmtSeqNumberOfOrder;
        BmtSeqNumberOfMessage = bmtSeqNumberOfMessage;
        ExternalShopOrderNumber = externalShopOrderNumber;
        ExternalShopMessageNumber = externalShopMessageNumber;
        InWireSequenceNo = inWireSequenceNo;
    }
}
