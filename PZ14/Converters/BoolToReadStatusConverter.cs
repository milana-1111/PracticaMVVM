using System.Globalization;
using System.Windows.Data;

namespace HomeLibrary.Converters;

/// <summary>
/// Превращает bool в текст для таблицы.
/// </summary>
public class BoolToReadStatusConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return value is true ? "Прочитана" : "Не прочитана";
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}
