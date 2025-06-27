using System.IO;
using System.Threading.Tasks;

namespace MAS.FloraFire.ClientPortal.FileService;

public interface IFileService
{
    Task UploadAsync(string name, Stream stream, bool overrideExisting = false);
    Task DeleteAsync(string name);
}
