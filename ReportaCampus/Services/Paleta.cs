using Microsoft.Maui.Graphics;
using ReportaCampus.Models;

namespace ReportaCampus.Services;

// Colores del sistema visual (los mismos de App.xaml) para usar desde C#
public static class Paleta
{
    public static readonly Color VerdeAzulado = Color.FromArgb("#0F5257");
    public static readonly Color Coral = Color.FromArgb("#F2765E");
    public static readonly Color Tinta = Color.FromArgb("#10282A");
    public static readonly Color Menta = Color.FromArgb("#D5ECE6");
    public static readonly Color Fondo = Color.FromArgb("#EEF3F1");
    public static readonly Color Ambar = Color.FromArgb("#C99A1A");
    public static readonly Color TextoSuave = Color.FromArgb("#5C6F70");
    public static readonly Color GrisSuave = Color.FromArgb("#E3E9E7");

    // Colores de cada estado: parte = "fondo", "texto" o "anillo"
    public static Color Estado(EstadoReporte estado, string parte) => (estado, parte) switch
    {
        (EstadoReporte.Pendiente, "fondo") => Color.FromArgb("#FCE3DE"),
        (EstadoReporte.Pendiente, "texto") => Color.FromArgb("#B2412C"),
        (EstadoReporte.Pendiente, _) => Coral,
        (EstadoReporte.EnProceso, "fondo") => Color.FromArgb("#FBEFC8"),
        (EstadoReporte.EnProceso, "texto") => Color.FromArgb("#8A6A0B"),
        (EstadoReporte.EnProceso, _) => Ambar,
        (EstadoReporte.Resuelto, "fondo") => Menta,
        _ => VerdeAzulado
    };

    // Colores de la urgencia: parte = "fondo" o "texto"
    public static Color Urgencia(Urgencia urgencia, string parte) => (urgencia, parte) switch
    {
        (Models.Urgencia.Alta, "fondo") => Color.FromArgb("#FCE3DE"),
        (Models.Urgencia.Alta, _) => Color.FromArgb("#B2412C"),
        (Models.Urgencia.Media, "fondo") => Color.FromArgb("#FBEFC8"),
        (Models.Urgencia.Media, _) => Color.FromArgb("#8A6A0B"),
        (Models.Urgencia.Baja, "fondo") => GrisSuave,
        _ => TextoSuave
    };

    // Nombres de las fuentes definidas en App.xaml
    public static string FuenteTitulo => Fuente("FuenteTitulo", "OpenSansSemibold");
    public static string FuenteTexto => Fuente("FuenteTexto", "OpenSansRegular");

    private static string Fuente(string clave, string porDefecto) =>
        Application.Current?.Resources.TryGetValue(clave, out var valor) == true && valor is string nombre
            ? nombre
            : porDefecto;
}
