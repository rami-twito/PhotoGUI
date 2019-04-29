using System.Linq;
using System.Text;
using System.Windows.Data;
using System.Windows.Media;
using System;


namespace PhotoGUI.Helpers
{
    [ValueConversion(typeof(int), typeof(Boolean))]
    public class CountToBooleanConverter : IValueConverter
    {
        #region IValueConverter Members

        public object Convert(object value, Type targetType, object parameter,
            System.Globalization.CultureInfo culture)
        {
            if (targetType != typeof(Boolean))
                throw new InvalidOperationException("The target must be a Boolean");

            return ((int)value > 0 );
        }

        public object ConvertBack(object value, Type targetType, object parameter,
            System.Globalization.CultureInfo culture)
        {
            throw new NotSupportedException();
        }

        #endregion
    }

}