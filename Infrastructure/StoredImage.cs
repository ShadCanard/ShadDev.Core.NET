using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Cache;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media.Imaging;

namespace ShadDev.Core.NET.Infrastructure
{
    [Serializable]
    public class StoredImage : StoredData
    {
        public StoredImage()
        {

        }

        public BitmapImage Image
        {
            get
            {
                return GetImage();
            }
        }

        public BitmapImage GetImage()
        {
            string TempFilePath = LoadFile();
            if (!string.IsNullOrWhiteSpace(TempFilePath))
            {
                BitmapImage _image = new BitmapImage();
                _image.BeginInit();
                _image.CacheOption = BitmapCacheOption.None;
                _image.UriCachePolicy = new RequestCachePolicy(RequestCacheLevel.BypassCache);
                _image.CacheOption = BitmapCacheOption.OnLoad;
                _image.CreateOptions = BitmapCreateOptions.IgnoreImageCache;
                _image.UriSource = new Uri(LoadFile());
                _image.EndInit();
                return _image;
            }
            else
                return null;
        }

        public void SetImage(string ImagePath)
        {
            SaveFile(ImagePath);
        }

        public void SaveImage(string ImagePath)
        {
            BitmapEncoder encoder = new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(GetImage()));

            using (var fileStream = new System.IO.FileStream(ImagePath, System.IO.FileMode.Create))
            {
                encoder.Save(fileStream);
            }
        }

        public void SaveToClipboard()
        {
            Clipboard.SetImage(GetImage());
        }

        public void LoadFromClipboard()
        {
            var BitmapSource = Clipboard.GetImage();
            JpegBitmapEncoder encoder = new JpegBitmapEncoder();
            encoder.QualityLevel = 100;
            using (MemoryStream stream = new MemoryStream())
            {
                encoder.Frames.Add(BitmapFrame.Create(BitmapSource));
                encoder.Save(stream);
                DataContent = stream.ToArray();
            }
        }
    }
}