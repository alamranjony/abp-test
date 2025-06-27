namespace MAS.FloraFire.ClientPortal.Pictures;

public class CreateUpdatePictureDto
{
    public string? Name { get; set; }
    public string MimeType { get; set; }
    public PictureSizeType PictureSizeType { get; set; }
}
