using ImageMagick;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using PMS.Services.Infrastructure;
using System;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PMS.Services.Services
{
    public interface IImageProcessingService
    {
        void CompressAndSaveAsBitmap(string inputFilePath, string outputFilePath);
        void CompressAndSaveImage(Stream imageStream, string path);
        ImageFormat GetImageFormat(byte[] imageBytes);
        Task<string> UploadImage(IFormFile imageFile, string name);
    }

    public class ImageProcessingService : IImageProcessingService
    {
        private const int COMPRESSED_IMAGE_HEIGHT = 100;
        private const int COMPRESSED_IMAGE_WIDTH = 100;
        private const int COMPRESSED_IMAGE_QUALITY = 25;

        private static readonly byte[] BYTE_BMP = Encoding.ASCII.GetBytes("BM");     // BMP
        private static readonly byte[] BYTE_GIF = Encoding.ASCII.GetBytes("GIF");    // GIF
        private static readonly byte[] BYTE_PNG = new byte[] { 137, 80, 78, 71 };    // PNG
        private static readonly byte[] BYTE_TIFF = new byte[] { 73, 73, 42 };         // TIFF
        private static readonly byte[] BYTE_TIFF2 = new byte[] { 77, 77, 42 };         // TIFF
        private static readonly byte[] BYTE_JPEG = new byte[] { 255, 216, 255, 224 }; // jpeg
        private static readonly byte[] BYTE_JPEG2 = new byte[] { 255, 216, 255, 225 }; // jpeg canon


        private readonly IConfiguration _configuration;
        private IHostEnvironment _hostEnvironment;

        public ImageProcessingService(IConfiguration configuration, IHostEnvironment hostEnvironment)
        {
            _configuration = configuration;
            _hostEnvironment = hostEnvironment;
        }

        public void CompressAndSaveAsBitmap(string inputFilePath, string outputFilePath)
        {
            var imageBytes = File.ReadAllBytes(inputFilePath);

            int imageQuality = 50;
            int imageSize = 500;
            using (var image = new MagickImage(inputFilePath))
            {
                image.Format = MagickFormat.Jpg;
                image.Resize(imageSize, imageSize);
                image.Quality = imageQuality;
                image.Write(outputFilePath);
            }
        }

        public ImageFormat GetImageFormat(byte[] imageBytes)
        {
            if (BYTE_BMP.SequenceEqual(imageBytes.Take(BYTE_BMP.Length)))
                return ImageFormat.Bmp;

            if (BYTE_GIF.SequenceEqual(imageBytes.Take(BYTE_GIF.Length)))
                return ImageFormat.Gif;

            if (BYTE_PNG.SequenceEqual(imageBytes.Take(BYTE_PNG.Length)))
                return ImageFormat.Png;

            if (BYTE_TIFF.SequenceEqual(imageBytes.Take(BYTE_TIFF.Length)))
                return ImageFormat.Tiff;

            if (BYTE_TIFF2.SequenceEqual(imageBytes.Take(BYTE_TIFF2.Length)))
                return ImageFormat.Tiff;

            if (BYTE_JPEG.SequenceEqual(imageBytes.Take(BYTE_JPEG.Length)))
                return ImageFormat.Jpeg;

            if (BYTE_JPEG2.SequenceEqual(imageBytes.Take(BYTE_JPEG2.Length)))
                return ImageFormat.Jpeg;

            return null;
        }

        public void CompressAndSaveImage(Stream imageStream, string path)
        {
            using (var image = new MagickImage(imageStream))
            {
                image.Format = MagickFormat.Jpg;
                image.Quality = COMPRESSED_IMAGE_QUALITY;
                image.Write(path);
            }
        }

        public async Task<string> UploadImage(IFormFile imageFile, string name)
        {
            if (imageFile == null)
                return string.Empty;

            if (imageFile.Length > 0)
            {
                string fileName = name + Path.GetExtension(imageFile.FileName);
                string filePath = Path.Combine(_hostEnvironment.ContentRootPath, _configuration["PmsSettings:ImagePath"], Path.GetFileName(fileName));

                if (imageFile.Length > int.Parse(_configuration["PmsSettings:Image.SizeLimit"]))
                {
                    try
                    {
                        CompressAndSaveImage(imageFile.OpenReadStream(), filePath);
                    }
                    catch (Exception ex)
                    {
                        await imageFile.SaveToFile(filePath);
                    }
                }
                else
                {
                    await imageFile.SaveToFile(filePath);
                }

                return fileName;
            }

            return string.Empty;
        }
    }
}