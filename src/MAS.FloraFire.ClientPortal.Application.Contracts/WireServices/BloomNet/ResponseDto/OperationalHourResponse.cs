using System.Xml.Serialization;

namespace MAS.FloraFire.ClientPortal.WireServices.BloomNet.ResponseDto;

public class OperationalHourResponse
{
    [XmlElement("normalSchedule")]
    public required ScheduleResponse NormalSchedule { get; set; }

    [XmlElement("holidaySchedule")]
    public required ScheduleResponse HolidaySchedule { get; set; }
}
