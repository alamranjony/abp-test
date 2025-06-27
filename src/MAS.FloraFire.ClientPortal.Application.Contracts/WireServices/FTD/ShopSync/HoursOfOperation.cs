using System.Collections.Generic;
using System.Xml.Serialization;

namespace MAS.FloraFire.ClientPortal.WireServices.FTD.ShopSync;

public class HoursOfOperation
{
    [XmlElement("Monday")]
    public List<DayOfOperation> Monday { get; set; } = [];

    [XmlElement("Tuesday")]
    public List<DayOfOperation> Tuesday { get; set; } = [];

    [XmlElement("Wednesday")]
    public List<DayOfOperation> Wednesday { get; set; } = [];

    [XmlElement("Thursday")]
    public List<DayOfOperation> Thursday { get; set; } = [];

    [XmlElement("Friday")]
    public List<DayOfOperation> Friday { get; set; } = [];

    [XmlElement("Saturday")]
    public List<DayOfOperation> Saturday { get; set; } = [];

    [XmlElement("Sunday")]
    public List<DayOfOperation> Sunday { get; set; } = [];
}
