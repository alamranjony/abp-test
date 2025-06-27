using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using MAS.FloraFire.ClientPortal.Common;
using MAS.FloraFire.ClientPortal.FileService;
using MAS.FloraFire.ClientPortal.Pictures;
using MAS.FloraFire.ClientPortal.Products;
using Microsoft.EntityFrameworkCore;
using Volo.Abp.Application.Services;
using Volo.Abp.Content;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Domain.Repositories;

namespace MAS.FloraFire.ClientPortal.Media
{
    public class PictureService : ApplicationService, IPictureService, ITransientDependency
    {
        #region Fields

        private readonly IRepository<Picture> _pictureRepository;
        private readonly IRepository<PictureBinary> _pictureBinaryRepository;
        private readonly IRepository<ProductPicture> _productPictureRepository;
        private readonly IFileService _fileService;
        #endregion

        #region Ctor

        public PictureService(
            IRepository<Picture> pictureRepository,
            IRepository<PictureBinary> pictureBinaryRepository,
            IRepository<ProductPicture> productPictureRepository,
            IFileService fileService
        )
        {
            _pictureRepository = pictureRepository;
            _pictureBinaryRepository = pictureBinaryRepository;
            _productPictureRepository = productPictureRepository;
            _fileService = fileService;
        }

        #endregion

        #region Utilities

        protected async Task<PictureBinary> UpdatePictureBinaryAsync(
            Picture picture,
            byte[] binaryData
        )
        {
            if (picture == null)
                throw new ArgumentNullException(nameof(picture));

            var pictureBinary = await _pictureBinaryRepository.FirstOrDefaultAsync(x =>
                x.PictureId == picture.Id
            );

            var isNew = pictureBinary == null;

            if (isNew)
                pictureBinary = new PictureBinary { PictureId = picture.Id };

            pictureBinary.BinaryData = binaryData;

            if (isNew)
                await _pictureBinaryRepository.InsertAsync(pictureBinary);
            else
                await _pictureBinaryRepository.UpdateAsync(pictureBinary);

            return pictureBinary;
        }

        protected async Task<byte[]> GetDownloadBitsAsync(IRemoteStreamContent file)
        {
            await using var fileStream = file.GetStream();
            await using var ms = new MemoryStream();
            await fileStream.CopyToAsync(ms);
            var fileBytes = ms.ToArray();

            return fileBytes;
        }

        protected string GetPictureContentTypeByFileExtension(string fileExtension)
        {
            string contentType = string.Empty;

            switch (fileExtension.ToLower())
            {
                case ".bmp":
                    contentType = MimeTypes.ImageBmp;
                    break;
                case ".gif":
                    contentType = MimeTypes.ImageGif;
                    break;
                case ".jpeg":
                case ".jpg":
                case ".jpe":
                case ".jfif":
                case ".pjpeg":
                case ".pjp":
                    contentType = MimeTypes.ImageJpeg;
                    break;
                case ".webp":
                    contentType = MimeTypes.ImageWebp;
                    break;
                case ".png":
                    contentType = MimeTypes.ImagePng;
                    break;
                case ".svg":
                    contentType = MimeTypes.ImageSvg;
                    break;
                case ".tiff":
                case ".tif":
                    contentType = MimeTypes.ImageTiff;
                    break;
                default:
                    break;
            }

            return contentType;
        }

        #endregion

        #region CRUD methods

        public virtual async Task<PictureDto> GetPictureByIdAsync(Guid pictureId)
        {
            var picture = await _pictureRepository.FirstOrDefaultAsync(x => x.Id == pictureId);

            return picture != null ? ObjectMapper.Map<Picture, PictureDto>(picture) : null;
        }

        public virtual async Task<PictureDto> InsertPictureAsync(
            IRemoteStreamContent formFile,
            string defaultFileName = ""
        )
        {
            var imgExt =
                new List<string>
                {
                    ".bmp",
                    ".gif",
                    ".webp",
                    ".jpeg",
                    ".jpg",
                    ".jpe",
                    ".jfif",
                    ".pjpeg",
                    ".pjp",
                    ".png",
                    ".tiff",
                    ".tif",
                    ".svg",
                } as IReadOnlyCollection<string>;

            var fileName = formFile.FileName;
            if (string.IsNullOrEmpty(fileName) && !string.IsNullOrEmpty(defaultFileName))
                fileName = defaultFileName;

            //remove path (passed in IE)
            fileName = Path.GetFileName(fileName);

            var contentType = formFile.ContentType;

            var fileExtension = Path.GetExtension(fileName);
            if (!string.IsNullOrEmpty(fileExtension))
                fileExtension = fileExtension.ToLowerInvariant();

            if (
                imgExt.All(ext =>
                    !ext.Equals(fileExtension, StringComparison.CurrentCultureIgnoreCase)
                )
            )
                return null;

            if (string.IsNullOrEmpty(contentType))
                contentType = GetPictureContentTypeByFileExtension(fileExtension);

            var picture = new Picture
            {
                MimeType = CommonHelper.EnsureNotNull(contentType),
                AltAttribute = Path.GetFileNameWithoutExtension(fileName),
            };

            await _pictureRepository.InsertAsync(picture);
            await UpdatePictureBinaryAsync(picture, await GetDownloadBitsAsync(formFile));

            return ObjectMapper.Map<Picture, PictureDto>(picture);
        }

        public virtual async Task DeletePictureByIdAsync(Guid id)
        {
            var picture = await _pictureRepository.FirstOrDefaultAsync(x => x.Id == id);
            if (picture != null)
            {
                var pictureBinary = await _pictureBinaryRepository.FirstOrDefaultAsync(x =>
                    x.PictureId == picture.Id
                );
                if (pictureBinary != null)
                    await _pictureBinaryRepository.DeleteAsync(pictureBinary);
                await _pictureRepository.DeleteAsync(picture);
            }
        }

        public virtual async Task<PictureBinaryDto> GetPictureBinaryByPictureIdAsync(Guid pictureId)
        {
            var pictureBinary = await _pictureBinaryRepository.FirstOrDefaultAsync(x =>
                x.PictureId == pictureId
            );

            return pictureBinary != null
                ? ObjectMapper.Map<PictureBinary, PictureBinaryDto>(pictureBinary)
                : null;
        }

        public async Task InsertPicturesAsync(
            Guid productId,
            List<CreateUpdatePictureDto> createUpdatePictureDtos
        )
        {
            var existingPictureMaps = await _productPictureRepository.GetListAsync(x =>
                x.ProductId == productId
            );

            var pictures = new List<Picture>();
            if (existingPictureMaps.Count > 0)
            {
                await _productPictureRepository.DeleteManyAsync(existingPictureMaps, true);

                var existingPictureMapIds = existingPictureMaps.Select(x => x.PictureId).ToList();
                pictures = await _pictureRepository.GetListAsync(x =>
                    existingPictureMapIds.Contains(x.Id)
                );
            }

            if (pictures.Count > 0)
                await _pictureRepository.DeleteManyAsync(pictures);

            var removeTasks = new List<Task>();
            foreach (var picture in pictures)
            {
                removeTasks.Add(_fileService.DeleteAsync(picture.Name!));
            }
            await Task.WhenAll(removeTasks);

            pictures = ObjectMapper.Map<List<CreateUpdatePictureDto>, List<Picture>>(
                createUpdatePictureDtos
            );

            await _pictureRepository.InsertManyAsync(pictures);

            var productPictures = pictures
                .Select(x => new ProductPicture { PictureId = x.Id, ProductId = productId })
                .ToList();

            await _productPictureRepository.InsertManyAsync(productPictures);

        #endregion
        }
    }
}
