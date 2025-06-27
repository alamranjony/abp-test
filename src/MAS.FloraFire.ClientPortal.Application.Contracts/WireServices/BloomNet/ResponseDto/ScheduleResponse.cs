using System.Xml.Serialization;

namespace MAS.FloraFire.ClientPortal.WireServices.BloomNet.ResponseDto;

public class ScheduleResponse
{
    [XmlElement("sunday")]
    public ScheduleTimingResponse? Sunday { get; set; }

    [XmlElement("monday")]
    public ScheduleTimingResponse? Monday { get; set; }

    [XmlElement("tuesday")]
    public ScheduleTimingResponse? Tuesday { get; set; }

    [XmlElement("wednesday")]
    public ScheduleTimingResponse? Wednesday { get; set; }

    [XmlElement("thursday")]
    public ScheduleTimingResponse? Thursday { get; set; }

    [XmlElement("friday")]
    public ScheduleTimingResponse? Friday { get; set; }

    [XmlElement("saturday")]
    public ScheduleTimingResponse? Saturday { get; set; }
}
