using System;
using System.IO;
using System.ServiceModel.Channels;

namespace MAS.FloraFire.ClientPortal.Utils;

public class CustomTextMessageEncoder : MessageEncoder
{
    private readonly MessageEncoder _innerEncoder;

    public CustomTextMessageEncoder(MessageEncoder innerEncoder)
    {
        _innerEncoder = innerEncoder;
    }

    public override string ContentType => "application/xml; charset=utf-8";

    public override string MediaType => "application/xml";

    public override MessageVersion MessageVersion => _innerEncoder.MessageVersion;

    public override Message ReadMessage(
        ArraySegment<byte> buffer,
        BufferManager bufferManager,
        string contentType
    )
    {
        return _innerEncoder.ReadMessage(buffer, bufferManager, contentType);
    }

    public override Message ReadMessage(Stream stream, int maxSizeOfHeaders, string contentType)
    {
        return _innerEncoder.ReadMessage(stream, maxSizeOfHeaders, contentType);
    }

    public override ArraySegment<byte> WriteMessage(
        Message message,
        int maxMessageSize,
        BufferManager bufferManager,
        int messageOffset
    )
    {
        return _innerEncoder.WriteMessage(message, maxMessageSize, bufferManager, messageOffset);
    }

    public override void WriteMessage(Message message, Stream stream)
    {
        _innerEncoder.WriteMessage(message, stream);
    }

    public override bool IsContentTypeSupported(string contentType)
    {
        return base.IsContentTypeSupported(contentType)
            || contentType.Contains("application/xml", StringComparison.CurrentCultureIgnoreCase)
            || contentType.Contains("text/xml", StringComparison.OrdinalIgnoreCase);
    }
}
