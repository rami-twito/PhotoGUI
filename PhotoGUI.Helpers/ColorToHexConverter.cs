using System.Windows.Data;
using System;
using System.Globalization;
using System.Windows.Media;

namespace PhotoGUI.Helpers
{

    [ValueConversion(typeof(Color), typeof(string))]
    public class ColorToHexConverter : IValueConverter
    {
        public object Convert(object value, Type typeTarget, object param, CultureInfo culture)
        {
            Color c;
            if (value is Color)
            {
                c = (Color)value;
            }
            else
            {
                c = (Color)ColorConverter.ConvertFromString(value.ToString());
            }
            string s = string.Empty;

            if (c.R < 16) { s += '0'; }
            s += c.R.ToString("X");
            if (c.G < 16) { s += '0'; }
            s += c.G.ToString("X");
            if (c.B < 16) { s += '0'; }
            s += c.B.ToString("X");

            return s;
        }
        public object ConvertBack(object value, Type typeTarget, object param, CultureInfo culture)
        {
            string s = (string)value;
            if (s.Length != 6)
            {
                return Binding.DoNothing;
            }

            byte[] d = new byte[3];
            try
            {
                d[0] = byte.Parse(s.Substring(0, 2), NumberStyles.HexNumber);
                d[1] = byte.Parse(s.Substring(2, 2), NumberStyles.HexNumber);
                d[2] = byte.Parse(s.Substring(4, 2), NumberStyles.HexNumber);
            }
            catch
            {
                return Binding.DoNothing;
            }

            return Color.FromRgb(d[0], d[1], d[2]);
        }
    }
}
