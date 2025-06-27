using System;
using System.Xml.Serialization;

namespace MAS.FloraFire.ClientPortal.WireServices.Teleflora.Requests;

public class Timestamp
{
    private const string Prefix = "Timestamp-";

    [XmlIgnore]
    public required Guid TimestampId { get; set; }

    [XmlAttribute(
        Namespace = "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd"
    )]
    public string Id
    {
        get => $"{Prefix}{TimestampId.ToString()}";
        set
        {
            if (value.StartsWith(Prefix, StringComparison.Ordinal))
            {
                var guidPart = value[Prefix.Length..];
                if (Guid.TryParse(guidPart, out var parsedGuid))
                {
                    TimestampId = parsedGuid;
                }
                else
                {
                    throw new FormatException($"Invalid GUID format in Id: {value}");
                }
            }
            else
            {
                throw new ArgumentException(
                    $"Id must start with '{Prefix}' and contain a valid GUID: {value}"
                );
            }
        }
    }

    [XmlElement(
        Namespace = "http://docs.oasis-open.org/wss/2004/01/oasis-200401-wss-wssecurity-utility-1.0.xsd"
    )]
    public required DateTime Created { get; set; }
}
