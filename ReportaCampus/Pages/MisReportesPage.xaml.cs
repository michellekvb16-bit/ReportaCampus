using ReportaCampus.Models;
using ReportaCampus.Services;

namespace ReportaCampus.Pages;

public partial class MisReportesPage : ContentPage
{
    private bool verActivos = true;

    public MisReportesPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        Mostrar();
    }

    private void OnActivosClicked(object? sender, EventArgs e) { verActivos = true; Mostrar(); }

    private void OnResueltosClicked(object? sender, EventArgs e) { verActivos = false; Mostrar(); }

    private void Mostrar()
    {
        var mios = AppState.Reportes.Where(r => r.EsMio).ToList();
        int activos = mios.Count(r => r.Estado != EstadoReporte.Resuelto);
        int resueltos = mios.Count - activos;

        BtnActivos.Text = $"Activos · {activos}";
        BtnResueltos.Text = $"Resueltos · {resueltos}";
        PintarPestania(BtnActivos, verActivos);
        PintarPestania(BtnResueltos, !verActivos);

        // Agrupa por fecha (HOY, ESTA SEMANA, OCTUBRE...) en orden del más nuevo al más viejo
        var grupos = mios
            .Where(r => verActivos ? r.Estado != EstadoReporte.Resuelto : r.Estado == EstadoReporte.Resuelto)
            .OrderByDescending(r => r.Numero)
            .GroupBy(r => r.Grupo)
            .Select(g => new GrupoReportes(g.Key, g))
            .ToList();

        ListaReportes.ItemsSource = null;
        ListaReportes.ItemsSource = grupos;
    }

    private static void PintarPestania(Button boton, bool seleccionada)
    {
        boton.BackgroundColor = seleccionada ? Colors.White : Colors.Transparent;
        boton.TextColor = seleccionada ? Paleta.Tinta : Paleta.TextoSuave;
        boton.FontFamily = seleccionada ? Paleta.FuenteTitulo : Paleta.FuenteTexto;
    }

    private async void OnReporteTapped(object? sender, TappedEventArgs e)
    {
        if (sender is BindableObject vista && vista.BindingContext is Reporte reporte)
            await Shell.Current.GoToAsync($"detalle?numero={reporte.Numero}");
    }
}
