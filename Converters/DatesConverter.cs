using System;
using System.Collections.Generic;
using System.Windows.Data;

namespace HotelManagement.Converters
{
    public class DatesConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            if (values[0] != null && values[1] != null)
            {
                object[] a = new object[3];
                a[0] = values[0];
                a[1] = values[1];
                a[2] = values[2];
                return a;
            }
            else return null;
        }
        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, System.Globalization.CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
