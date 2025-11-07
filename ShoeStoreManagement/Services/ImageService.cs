using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace ShoeStoreManagement.Services
{
    public class ImageService
    {
        private readonly string _imagesFolder;
        private readonly string _resourcesFolder;

        public ImageService()
        {
            _imagesFolder = Path.Combine(Application.StartupPath, "ProductImages");
            _resourcesFolder = Path.Combine(Application.StartupPath, "Resources");

            if (!Directory.Exists(_imagesFolder))
                Directory.CreateDirectory(_imagesFolder);

            if (!Directory.Exists(_resourcesFolder))
                Directory.CreateDirectory(_resourcesFolder);
        }

        public string SaveImage(Image image, string productArticul)
        {
            var fileName = $"{productArticul}.jpg";
            var fullPath = Path.Combine(_imagesFolder, fileName);

            var resizedImage = ResizeImage(image, 300, 200);
            resizedImage.Save(fullPath, System.Drawing.Imaging.ImageFormat.Jpeg);

            return fileName;
        }

        public Image LoadImage(string imageName)
        {
            if (string.IsNullOrEmpty(imageName))
                return GetRandomProductImage() ?? CreateDefaultProductImage();

            var fullPath = Path.Combine(_imagesFolder, imageName);
            return File.Exists(fullPath) ? Image.FromFile(fullPath) : GetRandomProductImage() ?? CreateDefaultProductImage();
        }

        public Image GetRandomProductImage()
        {
            try
            {
                var imageFiles = Directory.GetFiles(_resourcesFolder, "*.jpg")
                                         .Concat(Directory.GetFiles(_resourcesFolder, "*.png"))
                                         .Concat(Directory.GetFiles(_resourcesFolder, "*.jpeg"))
                                         .Where(f => !f.EndsWith("app_icon.ico"))
                                         .ToArray();

                if (imageFiles.Length > 0)
                {
                    var random = new Random();
                    var randomImagePath = imageFiles[random.Next(imageFiles.Length)];
                    return ResizeImage(Image.FromFile(randomImagePath), 300, 200);
                }
            }
            catch
            {
                // В случае ошибки возвращаем null
            }
            return null;
        }

        private Image CreateDefaultProductImage()
        {
            Bitmap bmp = new Bitmap(300, 200);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.LightGray);
                g.DrawString("Изображение\nотсутствует",
                    new Font("Times New Roman", 14),
                    Brushes.Black, 80, 80);
            }
            return bmp;
        }

        public void DeleteImage(string imageName)
        {
            if (!string.IsNullOrEmpty(imageName))
            {
                var fullPath = Path.Combine(_imagesFolder, imageName);
                if (File.Exists(fullPath))
                    File.Delete(fullPath);
            }
        }

        private Image ResizeImage(Image image, int width, int height)
        {
            var destRect = new Rectangle(0, 0, width, height);
            var destImage = new Bitmap(width, height);

            destImage.SetResolution(image.HorizontalResolution, image.VerticalResolution);

            using (var graphics = Graphics.FromImage(destImage))
            {
                graphics.CompositingMode = System.Drawing.Drawing2D.CompositingMode.SourceCopy;
                graphics.CompositingQuality = System.Drawing.Drawing2D.CompositingQuality.HighQuality;
                graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
                graphics.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;

                graphics.DrawImage(image, destRect);
            }

            return destImage;
        }
    }
}
