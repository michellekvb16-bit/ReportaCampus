using System.Globalization;
using ReportaCampus.Models;
using ReportaCampus.Services;

namespace ReportaCampus.Converters;

// Convierte un estado (o una urgencia) en su color.
// ConverterParameter: "fondo", "texto" o "anillo".
public class EstadoAColorConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        string parte = parameter as string ?? "fondo";
        return value switch
        {
            EstadoReporte estado => Paleta.Estado(estado, parte),
            Urgencia urgencia => Paleta.Urgencia(urgencia, parte),
            _ => Paleta.Tinta
        };
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
