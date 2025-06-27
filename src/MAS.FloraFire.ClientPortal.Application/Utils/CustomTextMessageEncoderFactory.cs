using System.ServiceModel.Channels;

namespace MAS.FloraFire.ClientPortal.Utils;

public class CustomTextMessageEncoderFactory : MessageEncoderFactory
{
    private readonly MessageEncoderFactory _innerFactory;

    public CustomTextMessageEncoderFactory(MessageEncoderFactory innerFactory)
    {
        _innerFactory = innerFactory;
    }

    public override MessageEncoder Encoder => new CustomTextMessageEncoder(_innerFactory.Encoder);

    public override MessageVersion MessageVersion => _innerFactory.MessageVersion;
}
