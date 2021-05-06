using IranianShop.Service.Enums.Images;
using IranianShop.Service.Serivces.ApplicationServices.Interfaces;
using Microsoft.AspNetCore.Http;
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace IranianShop.Service.Serivces.ApplicationServices.Implementatino
{
    public class ImageService : IImageService
    {
        private string CommonPathImages { get => Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\Site\\SitePhotos\\"); }

        public bool CheckContentImage(IFormFile file)
        {
            int ImageMinimumBytes = 512;

            //-------------------------------------------
            //  Check the image mime types
            //-------------------------------------------
            if (file.ContentType.ToLower() != "image/jpg" &&
                        file.ContentType.ToLower() != "image/jpeg" &&
                        file.ContentType.ToLower() != "image/pjpeg" &&
                        file.ContentType.ToLower() != "image/gif" &&
                        file.ContentType.ToLower() != "image/x-png" &&
                        file.ContentType.ToLower() != "image/png")
            {
                return false;
            }

            //-------------------------------------------
            //  Check the image extension
            //-------------------------------------------
            if (Path.GetExtension(file.FileName).ToLower() != ".jpg"
                && Path.GetExtension(file.FileName).ToLower() != ".png"
                && Path.GetExtension(file.FileName).ToLower() != ".gif"
                && Path.GetExtension(file.FileName).ToLower() != ".jpeg")
            {
                return false;
            }

            //-------------------------------------------
            //  Attempt to read the file and check the first bytes
            //-------------------------------------------
            try
            {
                if (!file.OpenReadStream().CanRead)
                {
                    return false;
                }
                //------------------------------------------
                //check whether the image size exceeding the limit or not
                //------------------------------------------ 
                if (file.Length < ImageMinimumBytes)
                {
                    return false;
                }

                byte[] buffer = new byte[ImageMinimumBytes];
                file.OpenReadStream().Read(buffer, 0, ImageMinimumBytes);
                string content = System.Text.Encoding.UTF8.GetString(buffer);
                if (Regex.IsMatch(content, @"<script|<html|<head|<title|<body|<pre|<table|<a\s+href|<img|<plaintext|<cross\-domain\-policy",
                    RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.Multiline))
                {
                    return false;
                }
            }
            catch (Exception)
            {
                return false;
            }

            //-------------------------------------------
            //  Try to instantiate new Bitmap, if .NET will throw exception
            //  we can assume that it's not a valid image
            //-------------------------------------------
            try
            {
                using (var bitmap = new Bitmap(file.OpenReadStream()))
                {
                }
            }
            catch (Exception)
            {
                return false;
            }
            finally
            {
                file.OpenReadStream().Position = 0;
            }

            return true;
        }

        public async Task CreateMainImageAsync(string address, IFormFile file)
        {
            using (var stream = new FileStream(address, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }
        }

        public string PhotoPath(PhotoType photoType, ImageDirectoryName imageDirectoryName, string imageName)
        {
            return CommonPathImages + imageDirectoryName.ToString() + "\\" + photoType.ToString() + "\\" + imageName;
        }

        public void CreateThumbnailImage(string sourcePath, string targetPath)
        {
            string imageName = Path.GetFileName(sourcePath);
            Image image = Image.FromFile(sourcePath);
            var thumbImg = image.GetThumbnailImage(100, 100, new Image.GetThumbnailImageAbort(() => false), IntPtr.Zero);
            thumbImg.Save(targetPath + imageName, ImageFormat.Jpeg);
        }

        public string GenerateImageNameWithFormat(IFormFile file)
        {
            return Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
        }

        public bool DeletePhoto(PhotoType photoType, ImageDirectoryName imageDirectoryName, string imageName)
        {
            string photoPath = PhotoPath(photoType, imageDirectoryName, imageName);

            if (File.Exists(photoPath))
            {
                File.Delete(photoPath);
                return true;
            }
            return false;
        }

    }
}
