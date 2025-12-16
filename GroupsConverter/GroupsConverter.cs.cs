using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Data;

namespace AddressBook.Converters
{
    public class GroupsConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is List<string> groups && groups.Count > 0)
            {
                return string.Join(", ", groups);
            }
            return "Нет групп";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}