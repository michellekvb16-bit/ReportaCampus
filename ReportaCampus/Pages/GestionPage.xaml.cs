using ReportaCampus.Controls;
using ReportaCampus.Models;
using ReportaCampus.Services;

namespace ReportaCampus.Pages;

public partial class GestionPage : ContentPage
{
    public GestionPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        ActualizarContadores();
        ConstruirLista();
    }

    private void ActualizarContadores()
    {
        var reportes = AppState.Reportes;
        LblSinAsignar.Text = reportes.Count(r => r.Tecnico is null && r.Estado != EstadoReporte.Resuelto).ToString();
        LblEnProceso.Text = reportes.Count(r => r.Tecnico is not null && r.Estado != EstadoReporte.Resuelto).ToString();
        LblResueltos.Text = reportes.Count(r => r.Estado == EstadoReporte.Resuelto).ToString();
    }

    // Reportes sin técnico, primero los más urgentes
    private void ConstruirLista()
    {
        ListaPorAsignar.Children.Clear();

        var porAsignar = AppState.Reportes
            .Where(r => r.Tecnico is null && r.Estado != EstadoReporte.Resuelto)
            .OrderByDescending(r => r.Urgencia)
            .ThenByDescending(r => r.Numero);

        foreach (var reporte in porAsignar)
        {
            var tarjeta = new TarjetaAsignacion(reporte);
            tarjeta.Asignado += (_, _) => ActualizarContadores();
            ListaPorAsignar.Add(tarjeta);
        }

        LblVacio.IsVisible = ListaPorAsignar.Children.Count == 0;
    }

    // Atajo para la demo: vuelve a la vista de María
    private async void OnAvatarTapped(object? sender, TappedEventArgs e)
        => await Shell.Current.GoToAsync("//inicio");
}
