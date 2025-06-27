using System.Xml.Serialization;

namespace MAS.FloraFire.ClientPortal.WireServices.BloomNet.ResponseDto;

public class ScheduleTimingResponse
{
    [XmlElement("openTime")]
    public string? OpenTime { get; set; }

    [XmlElement("closeTime")]
    public string? CloseTime { get; set; }
}
