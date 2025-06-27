using System.ServiceModel.Channels;

namespace MAS.FloraFire.ClientPortal.Utils;

public class CustomTextMessageEncodingBindingElement : MessageEncodingBindingElement
{
    private readonly TextMessageEncodingBindingElement _innerElement;

    public CustomTextMessageEncodingBindingElement(TextMessageEncodingBindingElement innerElement)
    {
        _innerElement = innerElement;
    }

    public override MessageEncoderFactory CreateMessageEncoderFactory()
    {
        return new CustomTextMessageEncoderFactory(_innerElement.CreateMessageEncoderFactory());
    }

    public override BindingElement Clone()
    {
        return new CustomTextMessageEncodingBindingElement(
            (TextMessageEncodingBindingElement)_innerElement.Clone()
        );
    }

    public override MessageVersion MessageVersion
    {
        get => _innerElement.MessageVersion;
        set => _innerElement.MessageVersion = value;
    }

    public override IChannelFactory<TChannel> BuildChannelFactory<TChannel>(BindingContext context)
    {
        context.BindingParameters.Add(this);
        return context.BuildInnerChannelFactory<TChannel>();
    }

    public override bool CanBuildChannelFactory<TChannel>(BindingContext context)
    {
        return context.CanBuildInnerChannelFactory<TChannel>();
    }
}
