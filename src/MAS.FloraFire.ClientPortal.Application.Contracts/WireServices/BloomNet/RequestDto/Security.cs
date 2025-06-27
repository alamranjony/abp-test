using System.Xml.Serialization;

namespace MAS.FloraFire.ClientPortal.WireServices.BloomNet.RequestDto;

public class Security
{
    [XmlElement("username")]
    public string Username { get; set; }

    [XmlElement("password")]
    public string Password { get; set; }

    [XmlElement("shopCode")]
    public string ShopCode { get; set; }

    // The parameterless constructor is for XML serialization
    protected Security() { }

    public Security(string username, string password, string shopCode)
    {
        Username = username;
        Password = password;
        ShopCode = shopCode;
    }
}
