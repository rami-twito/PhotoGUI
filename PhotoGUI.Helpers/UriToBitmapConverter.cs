using System;
using System.Windows.Data;
using System.Windows.Media.Imaging;

using PhotoGUI.Configuration;

namespace PhotoGUI.Helpers
{
    public class UriToBitmapConverter : IValueConverter
    {
        private string ImageQuality = ConfigurationManager.ImageQuality;
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            try
            {
                BitmapImage bi = new BitmapImage();
                bi.BeginInit();
                bi.DecodePixelWidth = (int.Parse(ImageQuality)*100);
                bi.CacheOption = BitmapCacheOption.OnLoad;
                bi.UriSource = new Uri(value.ToString());
                bi.EndInit();
                return bi;
            }
            catch { }
            return null;
        }


        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            throw new Exception("The method or operation is not implemented.");
        }
    }
}
