namespace MAS.FloraFire.ClientPortal.Messages;

public sealed class Token
{
    public Token(string key, object value)
        : this(key, value, false) { }

    public Token(string key, object value, bool neverHtmlEncoded)
    {
        Key = key;
        Value = value;
        NeverHtmlEncoded = neverHtmlEncoded;
    }

    public string Key { get; }
    public object Value { get; }
    public bool NeverHtmlEncoded { get; }

    public override string ToString()
    {
        return $"{Key}: {Value}";
    }
}
