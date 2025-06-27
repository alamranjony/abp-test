using System.Collections.Generic;
using System.Xml.Serialization;

namespace MAS.FloraFire.ClientPortal.WireServices.Teleflora.Requests;

[XmlRoot("Order")]
public class OrderRequest
{
    public OrderRequest()
    {
        XmlNamespaces = new XmlSerializerNamespaces();
        XmlNamespaces.Add("Dove", "http://www.teleflora.com/Dove");
    }

    [XmlNamespaceDeclarations]
    public XmlSerializerNamespaces XmlNamespaces { get; }

    [XmlAttribute]
    public string Confirmation { get; set; } = string.Empty;

    [XmlAttribute]
    public string AutoForward { get; set; } = string.Empty;

    [XmlAttribute]
    public string Operator { get; set; } = string.Empty;

    [XmlAttribute]
    public OccasionCode OccassionCode { get; set; }

    [XmlElement("SendingFlorist")]
    public required Florist Florist { get; set; }

    [XmlElement]
    public required Recipient Recipient { get; set; }

    [XmlArray("CardMessageLines")]
    [XmlArrayItem("CardMessage")]
    public List<CardMessage> CardMessages { get; set; } = [];

    [XmlArray("Products")]
    [XmlArrayItem("Product")]
    public List<Product> Products { get; set; } = [];

    [XmlArray("Instructions")]
    [XmlArrayItem("Instruction")]
    public List<Instruction> Instructions { get; set; } = [];

    [XmlElement]
    public string? Price { get; set; }

    [XmlElement]
    public string? DeliveryDate { get; set; }

    [XmlElement]
    public string? OrderDate { get; set; }
}

public class CardMessage
{
    [XmlAttribute]
    public int Line { get; set; }

    [XmlText]
    public string Message { get; set; } = string.Empty;
}

public class Product
{
    [XmlAttribute]
    public string ProductCode { get; set; } = string.Empty;

    [XmlAttribute]
    public int Index { get; set; }

    [XmlArray("DescLine")]
    [XmlArrayItem("DescLine")]
    public List<DescriptionLine> DescriptionLines { get; set; } = [];
}

public class DescriptionLine
{
    [XmlAttribute]
    public int Sort { get; set; }

    [XmlText]
    public string Description { get; set; } = string.Empty;
}

public class Instruction
{
    [XmlAttribute]
    public int Line { get; set; }

    [XmlText]
    public string Message { get; set; } = string.Empty;
}
