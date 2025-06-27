using System.IO;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Serialization;

namespace MAS.FloraFire.ClientPortal.Utils;

public static class XmlSerializer
{
    public static async Task<string> SerializeAsync<T>(T data, bool indent = true)
    {
        var serializer = new System.Xml.Serialization.XmlSerializer(typeof(T));
        var xmlSettings = new XmlWriterSettings
        {
            Async = true,
            OmitXmlDeclaration = true,
            Indent = indent,
        };

        var namespaces = new XmlSerializerNamespaces();
        namespaces.Add(string.Empty, string.Empty);

        await using var writer = new StringWriter();
        await using var xmlWriter = XmlWriter.Create(writer, xmlSettings);
        serializer.Serialize(xmlWriter, data, namespaces);

        return writer.ToString();
    }

    public static async Task<T?> DeserializeAsync<T>(string data)
    {
        var serializer = new System.Xml.Serialization.XmlSerializer(typeof(T));
        using var reader = new StringReader(data);

        return await Task.FromResult((T?)serializer.Deserialize(reader));
    }
}
