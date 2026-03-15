using Dashboard.Common;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dashboard.BLL
{
    public class ImageManager : IImageManager
    {
        public ImageManager()
        {
        }

        public async Task<GeneralResult<ImageUploadResultDto>> UploadImage(ImageUploadDto imageUploadDto, string basePath,
            string? schema,
            string? host)
        {
            if (string.IsNullOrWhiteSpace(schema) || string.IsNullOrWhiteSpace(host))
            {
                return GeneralResult<ImageUploadResultDto>.FailResult("Missing schema or host");
            }

            var file = imageUploadDto.File;
            var fileExtention = Path.GetExtension(file.FileName).ToLower();
            var cleanName = Path.GetFileNameWithoutExtension(file.FileName).Replace(" ", "-").ToLower();
            var newFileName = $"{cleanName}-{Guid.NewGuid()}-{fileExtention}";
            var directoryPath = Path.Combine(basePath, "Files");
            if (!Directory.Exists(directoryPath))
            {
                Directory.CreateDirectory(directoryPath);
            }

            var fullFilePath = Path.Combine(directoryPath, newFileName);
            using (var stream = new FileStream(fullFilePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }
            var url = $"{schema}://{host}/Files/{newFileName}";
            var imageUploadResultDto = new ImageUploadResultDto(url);
            return GeneralResult<ImageUploadResultDto>.SuccessResult(imageUploadResultDto);


        }
    }
}
