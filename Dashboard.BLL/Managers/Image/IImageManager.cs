using Dashboard.Common;

namespace Dashboard.BLL
{
    public interface IImageManager
    {
        Task<GeneralResult<ImageUploadResultDto>> UploadImage(ImageUploadDto imageUploadDto, string basePath, string? schema, string? host);
    }
}