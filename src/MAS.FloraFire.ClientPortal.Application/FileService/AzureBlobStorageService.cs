using System.IO;
using System.Threading.Tasks;
using Volo.Abp.BlobStoring;

namespace MAS.FloraFire.ClientPortal.FileService;

public class AzureBlobStorageService : IFileService
{
    private readonly IBlobContainer _blobContainer;

    public AzureBlobStorageService(IBlobContainer blobContainer)
    {
        _blobContainer = blobContainer;
    }

    public async Task UploadAsync(string name, Stream stream, bool overrideExisting = false)
    {
        await _blobContainer.SaveAsync(name, stream, overrideExisting: true);
    }

    public async Task DeleteAsync(string name)
    {
        await _blobContainer.DeleteAsync(name);
    }
}
