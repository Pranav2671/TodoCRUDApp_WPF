using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace TodoCRUDApp.Converters
{
    public class BoolToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value is bool boolValue && boolValue ?
                new SolidColorBrush(Color.FromRgb(72, 187, 120)) : // Green
                new SolidColorBrush(Color.FromRgb(245, 101, 101)); // Red
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}