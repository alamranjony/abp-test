using System.Xml.Serialization;

namespace MAS.FloraFire.ClientPortal.WireServices.FTD.ShopSync;

public class MinimumOrderAmount
{
    [XmlAttribute("holidayException")]
    public bool HolidayException { get; set; }

    [XmlText]
    public decimal Amount { get; set; }
}
