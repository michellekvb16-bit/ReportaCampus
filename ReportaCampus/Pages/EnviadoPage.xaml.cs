using ReportaCampus.Services;

namespace ReportaCampus.Pages;

// Recibe el número del reporte desde la ruta "enviado?numero=14"
public partial class EnviadoPage : ContentPage, IQueryAttributable
{
    private int numero;

    public EnviadoPage()
    {
        InitializeComponent();
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("numero", out var valor) && int.TryParse(valor?.ToString(), out var n))
            numero = n;

        var reporte = AppState.Buscar(numero);
        if (reporte is null) return;
        LblCodigo.Text = reporte.Codigo;
        LblLugar.Text = reporte.Lugar;
        LblDanio.Text = reporte.Danio;
    }

    private async void OnVerReporteClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..", false);                        // cierra esta pantalla
        await Shell.Current.GoToAsync($"//reportes/detalle?numero={numero}"); // Mis reportes → Detalle
    }

    private async void OnVolverInicioTapped(object? sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync("..", false);
        await Shell.Current.GoToAsync("//inicio");
    }
}
