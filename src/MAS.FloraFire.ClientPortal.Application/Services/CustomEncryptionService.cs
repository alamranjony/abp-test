using System.IO;
using System.Text;
using MAS.FloraFire.ClientPortal.Defaults;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Security.Encryption;

namespace MAS.FloraFire.ClientPortal.Services;

[Dependency(ReplaceServices = true)]
[ExposeServices(typeof(IStringEncryptionService))]
public class CustomEncryptionService : StringEncryptionService
{
    private readonly string _passPhrase;
    private readonly byte[] _salt;

    public CustomEncryptionService(
        IOptions<AbpStringEncryptionOptions> options,
        IConfiguration config
    )
        : base(options)
    {
        _passPhrase = config.GetValue<string>(EncryptionDefaults.PassPhraseKey)!;
        var salt = config.GetValue<string>(EncryptionDefaults.SaltKey)!;
        _salt = Encoding.UTF8.GetBytes(salt);
    }

    public override string? Encrypt(
        string? plainText,
        string? passPhrase = null,
        byte[]? salt = null
    )
    {
        return base.Encrypt(plainText, _passPhrase, _salt);
    }

    public override string? Decrypt(
        string? cipherText,
        string? passPhrase = null,
        byte[]? salt = null
    )
    {
        return base.Decrypt(cipherText, _passPhrase, _salt);
    }
}
