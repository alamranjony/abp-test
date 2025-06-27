using MAS.FloraFire.ClientPortal.Pictures;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;
using Volo.Abp.Content;

namespace MAS.FloraFire.ClientPortal.Media
{
    public interface IPictureService : IApplicationService
    {
        Task<PictureDto> GetPictureByIdAsync(Guid pictureId);

        Task<PictureDto> InsertPictureAsync(
            IRemoteStreamContent formFile,
            string defaultFileName = ""
        );

        Task InsertPicturesAsync(
            Guid productId,
            List<CreateUpdatePictureDto> createUpdatePictureDtos
        );

        Task DeletePictureByIdAsync(Guid id);

        Task<PictureBinaryDto> GetPictureBinaryByPictureIdAsync(Guid pictureId);
    }
}
