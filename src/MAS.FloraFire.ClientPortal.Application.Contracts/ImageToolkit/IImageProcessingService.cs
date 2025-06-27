using System.IO;
using System.Threading.Tasks;

namespace MAS.FloraFire.ClientPortal.ImageToolkit;

public interface IImageProcessingService
{
    Task<Stream> ResizeImage(Stream imageStream,int expectedResizedWidth);
}
