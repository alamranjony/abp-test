using System.Xml.Serialization;

namespace MAS.FloraFire.ClientPortal.WireServices.BloomNet.RequestDto;

public class Recipient
{
    [XmlElement("recipientFirstName")]
    public required string RecipientFirstName { get; set; }

    [XmlElement("recipientLastName")]
    public required string RecipientLastName { get; set; }

    [XmlElement("recipientAttention", IsNullable = true)]
    public string? RecipientAttention { get; set; }

    [XmlElement("recipientAddress1")]
    public required string RecipientAddress1 { get; set; }

    [XmlElement("recipientAddress2", IsNullable = true)]
    public string? RecipientAddress2 { get; set; }

    [XmlElement("recipientCity")]
    public required string RecipientCity { get; set; }

    [XmlElement("recipientState")]
    public required string RecipientState { get; set; }

    [XmlElement("recipientZipCode")]
    public required string RecipientZipCode { get; set; }

    [XmlElement("recipientCountryCode")]
    public required string RecipientCountryCode { get; set; }

    [XmlElement("recipientPhoneNumber")]
    public required string RecipientPhoneNumber { get; set; }
}
