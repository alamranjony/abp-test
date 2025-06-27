using System;
using System.Xml.Serialization;

namespace MAS.FloraFire.ClientPortal.WireServices.BloomNet.RequestDto;

public class DeliveryDetails
{
    [XmlIgnore]
    public DateTime DeliveryDate { get; set; }

    [XmlElement("deliveryDate")]
    public string DeliveryDateString
    {
        get => DeliveryDate.ToString("MM/dd/yyyy");
        set
        {
            if (!DateTime.TryParse(value, out var deliveryDate))
            {
                throw new FormatException($"Invalid date format: {value}");
            }
            DeliveryDate = deliveryDate;
        }
    }

    [XmlElement("specialInstruction")]
    public string SpecialInstruction { get; set; }

    // The parameterless constructor is for XML serialization
    protected DeliveryDetails() { }

    public DeliveryDetails(DateTime deliveryDate, string specialInstruction)
    {
        DeliveryDate = deliveryDate;
        SpecialInstruction = specialInstruction;
    }
}
