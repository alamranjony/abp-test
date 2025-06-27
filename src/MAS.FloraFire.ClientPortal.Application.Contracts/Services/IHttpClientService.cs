using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;

namespace MAS.FloraFire.ClientPortal.Services;

public interface IHttpClientService
{
    Task<T?> GetAsync<T>([StringSyntax(StringSyntaxAttribute.Uri)] string requestUri);
    Task<T?> PostAsync<T>(
        [StringSyntax(StringSyntaxAttribute.Uri)] string requestUri,
        string jsonBody
    );
}
