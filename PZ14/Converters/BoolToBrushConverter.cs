using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace HomeLibrary.Converters;

/// <summary>
/// Превращает bool в цвет текста: зелёный или серый.
/// </summary>
public class BoolToBrushConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        return value is true ? Brushes.SeaGreen : Brushes.Gray;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}
