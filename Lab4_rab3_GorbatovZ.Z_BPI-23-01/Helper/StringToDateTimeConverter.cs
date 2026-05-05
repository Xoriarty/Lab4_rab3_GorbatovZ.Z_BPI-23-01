using System;
using System.Globalization;
using System.Windows.Data;

namespace Lab4_rab1_GorbatovZ.Z_BPI_23_01.Helper
{
    public class StringToDateTimeConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string dateString && !string.IsNullOrEmpty(dateString))
            {
                // Попробуйте разные форматы даты
                string[] formats = { "dd/MM/yyyy", "dd.MM.yyyy", "yyyy-MM-dd" };
                foreach (var format in formats)
                {
                    if (DateTime.TryParseExact(dateString, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
                    {
                        return date;
                    }
                }
            }
            return null;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is DateTime date)
            {
                return date.ToString("dd/MM/yyyy");
            }
            return "";
        }
    }
}