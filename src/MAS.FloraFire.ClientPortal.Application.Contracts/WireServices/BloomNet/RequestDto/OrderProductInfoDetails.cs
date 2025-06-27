using System.Xml.Serialization;

namespace MAS.FloraFire.ClientPortal.WireServices.BloomNet.RequestDto;

[XmlType("orderProductInfoDetails")]
public class OrderProductInfoDetails
{
    [XmlElement("units")]
    public int Uint { get; set; }

    [XmlElement("costOfSingleProduct")]
    public decimal CostOfSingleProduct { get; set; }

    [XmlElement("productCode")]
    public string ProductCode { get; set; }

    [XmlElement("productDescription")]
    public string ProductDescription { get; set; }

    [XmlElement("productSecondChoice")]
    public string? ProductSecondChoice { get; set; }

    [XmlElement("recipe")]
    public string? Recipe { get; set; }

    // The parameterless constructor is for XML serialization
    protected OrderProductInfoDetails() { }

    public OrderProductInfoDetails(
        int unit,
        decimal costOfSingleProduct,
        string productCode,
        string productDescription
    )
    {
        Uint = unit;
        CostOfSingleProduct = costOfSingleProduct;
        ProductCode = productCode;
        ProductDescription = productDescription;
    }
}
