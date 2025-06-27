using System.Collections.Generic;
using System.Xml.Serialization;

namespace MAS.FloraFire.ClientPortal.WireServices.BloomNet.RequestDto;

public class OrderDetails
{
    [XmlElement("orderNumber")]
    public string OrderNumber { get; set; }

    [XmlElement("occasionCode")]
    public int OccasionCode { get; set; }

    [XmlElement("totalCostOfMerchandise")]
    public decimal TotalCostOfMerchandise { get; set; }

    [XmlArray("orderProductsInfo")]
    public List<OrderProductInfoDetails> OrderProductsInfo { get; set; }

    [XmlElement("orderCardMessage")]
    public string? OrderCardMessage { get; set; }

    // The parameterless constructor is for XML serialization
    protected OrderDetails() { }

    public OrderDetails(
        string orderNumber,
        int occasionCode,
        decimal totalCostOfMerchandise,
        List<OrderProductInfoDetails> orderProductsInfo,
        string? orderCardMessage = null
    )
    {
        OrderNumber = orderNumber;
        OccasionCode = occasionCode;
        TotalCostOfMerchandise = totalCostOfMerchandise;
        OrderProductsInfo = orderProductsInfo;
        OrderCardMessage = orderCardMessage;
    }
}
