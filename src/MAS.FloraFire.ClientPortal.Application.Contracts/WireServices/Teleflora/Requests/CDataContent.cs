using System.Xml;
using System.Xml.Serialization;

namespace MAS.FloraFire.ClientPortal.WireServices.Teleflora.Requests;

public class CDataContent
{
    [XmlIgnore]
    public string? Content { get; set; }

    [XmlText]
    public XmlNode[]? CDataXml
    {
        get
        {
            var document = new XmlDocument();
            return [document.CreateCDataSection(Content)];
        }
        set
        {
            if (value == null || value.Length == 0)
            {
                Content = string.Empty;
                return;
            }
            Content = value[0].Value;
        }
    }
}
