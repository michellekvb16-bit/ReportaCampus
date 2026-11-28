using Microsoft.Maui.Controls.Shapes;
using ReportaCampus.Models;
using ReportaCampus.Services;

namespace ReportaCampus.Controls;

// Uso: <controls:BarraFlotante Activa="inicio" />  o  <controls:BarraFlotante Modo="admin" Activa="gestion" />
public partial class BarraFlotante : ContentView
{
    public static readonly BindableProperty ActivaProperty = BindableProperty.Create(
        nameof(Activa), typeof(string), typeof(BarraFlotante), "inicio",
        propertyChanged: (vista, _, _) => ((BarraFlotante)vista).Construir());

    public static readonly BindableProperty ModoProperty = BindableProperty.Create(
        nameof(Modo), typeof(string), typeof(BarraFlotante), "usuario",
        propertyChanged: (vista, _, _) => ((BarraFlotante)vista).Construir());

    public string Activa { get => (string)GetValue(ActivaProperty); set => SetValue(ActivaProperty, value); }
    public string Modo { get => (string)GetValue(ModoProperty); set => SetValue(ModoProperty, value); }

    private record Item(string Ruta, string Icono, string Titulo);

    private static readonly Item[] ItemsUsuario =
    {
        new("inicio", "inicio", "Inicio"),
        new("asistente", "chat", "Remi"),
        new("reportes", "lista", "Reportes")
    };

    private static readonly Item[] ItemsAdmin =
    {
        new("gestion", "tablero", "Tablero"),
        new("tecnicos", "personas", "Técnicos"),
        new("resumen", "lista", "Resumen")
    };

    public BarraFlotante()
    {
        InitializeComponent();
        Construir();
    }

    private void Construir()
    {
        if (Contenedor is null) return;
        Contenedor.Children.Clear();

        var items = Modo == "admin" ? ItemsAdmin : ItemsUsuario;
        for (int i = 0; i < items.Length; i++)
        {
            var item = items[i];
            bool activo = item.Ruta == Activa;

            var fila = new HorizontalStackLayout
            {
                Spacing = 6,
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.Center
            };
            fila.Add(new Image
            {
                Source = $"ic_{item.Icono}_{(activo ? "oscuro" : "claro")}.png",
                WidthRequest = 20,
                HeightRequest = 20
            });
            if (activo)
            {
                fila.Add(new Label
                {
                    Text = item.Titulo,
                    FontFamily = Paleta.FuenteTitulo,
                    FontSize = 13,
                    TextColor = Paleta.Tinta,
                    VerticalOptions = LayoutOptions.Center
                });
            }

            var pastilla = new Border
            {
                StrokeThickness = 0,
                StrokeShape = new RoundRectangle { CornerRadius = 22 },
                BackgroundColor = activo ? Paleta.Menta : Colors.Transparent,
                Padding = new Thickness(16, 0),
                HeightRequest = 44,
                HorizontalOptions = LayoutOptions.Center,
                Content = fila
            };

            var toque = new TapGestureRecognizer();
            toque.Tapped += async (_, _) => await Navegar(item.Ruta);
            pastilla.GestureRecognizers.Add(toque);

            Contenedor.Add(pastilla, i, 0);
        }
    }

    private async Task Navegar(string ruta)
    {
        if (ruta == Activa) return;

        switch (ruta)
        {
            case "tecnicos":
                var carga = AppState.Tecnicos.Select(t =>
                    $"{t.Nombre}: {AppState.Reportes.Count(r => r.Tecnico == t && r.Estado != EstadoReporte.Resuelto)} en proceso");
                await Shell.Current.DisplayAlert("Técnicos", string.Join("\n", carga), "OK");
                break;

            case "resumen":
                int total = AppState.Reportes.Count;
                int resueltos = AppState.Reportes.Count(r => r.Estado == EstadoReporte.Resuelto);
                await Shell.Current.DisplayAlert("Resumen",
                    $"{total} reportes en total\n{resueltos} resueltos\n{total - resueltos} abiertos", "OK");
                break;

            default:
                await Shell.Current.GoToAsync($"//{ruta}");
                break;
        }
    }
}
