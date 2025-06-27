using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Jpeg;
using SixLabors.ImageSharp.Processing;
using System.IO;
using System.Threading.Tasks;
using Volo.Abp.DependencyInjection;

namespace MAS.FloraFire.ClientPortal.ImageToolkit;

public class ImageProcessingService : IImageProcessingService, ITransientDependency
{
    public async Task<Stream> ResizeImage(Stream imageStream, int expectedResizedWidth)
    {
        using var imageResult = await Image.LoadAsync(imageStream);

        var width = imageResult.Width;
        var height = imageResult.Height;

        if (width > expectedResizedWidth)
        {
            height = (int)((double)expectedResizedWidth / width * height);
            width = expectedResizedWidth;
        }

        imageResult.Mutate(i => i.Resize(new Size(width, height)));

        var memoryStream = new MemoryStream();

        await imageResult.SaveAsync(memoryStream, new JpegEncoder());

        return memoryStream;
    }
}
