using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Windows.Media.Imaging;
using PhotoGUI.Configuration;

namespace PhotosLoader
{
    public class FileInfoEx 
    {
        public FileInfo FileInfo { get; set; }
        private string ImageQuality = ConfigurationManager.ImageQuality;

        public FileInfoEx(string fileName)
        {
            FileInfo = new FileInfo(fileName);
        }

        public BitmapImage FileImage {
            get { return setImageSource(FileInfo.FullName); }
        }

        public BitmapImage setImageSource(string imageFullPath)
        {
            if (imageFullPath == null) return null;
            try
            {
                BitmapImage bi = new BitmapImage();
                bi.BeginInit();
                bi.DecodePixelWidth = (2 * 100);

                bi.CacheOption = BitmapCacheOption.None;
                bi.UriSource = new Uri(imageFullPath);
                bi.EndInit();
                return bi;
            }
            catch (Exception ex)
            {
                Logger.Logger.Current.WriteToFile(ex);
                return null;
            }
        }
    }
}
