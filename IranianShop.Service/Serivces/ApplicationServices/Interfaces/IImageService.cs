using IranianShop.Service.Enums.Images;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

namespace IranianShop.Service.Serivces.ApplicationServices.Interfaces
{
    public interface IImageService
    {
        string GenerateImageNameWithFormat(IFormFile file);
        bool CheckContentImage(IFormFile file);
        string PhotoPath(PhotoType photoType, ImageDirectoryName imageDirectoryName, string imageName);
        Task CreateMainImageAsync(string address, IFormFile file);
        void CreateThumbnailImage(string sourcePath, string targetPath);
        bool DeletePhoto(PhotoType photoType, ImageDirectoryName imageDirectoryName, string imageName);
    }
}
