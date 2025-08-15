using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace HotelManagement.Converters
{
    public class ClientConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return (string)value == "Client" || (string)value == "Employee" || (string)value == "Administrator"
                ? Visibility.Visible
                : (object)Visibility.Collapsed;
        }
        public object ConvertBack(object value, Type targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
