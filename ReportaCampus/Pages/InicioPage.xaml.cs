using ReportaCampus.Models;
using ReportaCampus.Services;

namespace ReportaCampus.Pages;

public partial class InicioPage : ContentPage
{
    public InicioPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        LblFecha.Text = AppState.FechaHoy();
        LblSaludo.Text = $"{AppState.Saludo()}, {AppState.NombreUsuario}";

        var ultimo = AppState.UltimoActivo;
        TarjetaUltimo.IsVisible = ultimo is not null;
        LblSinReportes.IsVisible = ultimo is null;
        TarjetaUltimo.BindingContext = null; // fuerza a refrescar los datos
        TarjetaUltimo.BindingContext = ultimo;
    }

    private async void OnAlgoDaniadoTapped(object? sender, TappedEventArgs e)
        => await Shell.Current.GoToAsync("//asistente");

    private async void OnVerTodoTapped(object? sender, TappedEventArgs e)
        => await Shell.Current.GoToAsync("//reportes");

    private async void OnUltimoTapped(object? sender, TappedEventArgs e)
    {
        if (TarjetaUltimo.BindingContext is Reporte reporte)
            await Shell.Current.GoToAsync($"detalle?numero={reporte.Numero}");
    }

    // Atajo para la demo: cambia a la vista del administrador
    private async void OnAvatarTapped(object? sender, TappedEventArgs e)
        => await Shell.Current.GoToAsync("//gestion");
}
