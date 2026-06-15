using System;
using System.Globalization;

namespace Dock;

public class StatusToColorConverter : Microsoft.Maui.Controls.IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        var s = value as string ?? string.Empty;

        if (s.Equals("Andamento", StringComparison.OrdinalIgnoreCase))
            return Colors.Green;

        if (s.Equals("Finalizado", StringComparison.OrdinalIgnoreCase) || s.Equals("Finalizados", StringComparison.OrdinalIgnoreCase))
            return Colors.Blue;

        if (s.Equals("Reprovado", StringComparison.OrdinalIgnoreCase) || s.Equals("Reprovados", StringComparison.OrdinalIgnoreCase))
            return Colors.Red;

        return Colors.Gray;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}
