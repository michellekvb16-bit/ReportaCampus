using System.Collections.ObjectModel;
using ReportaCampus.Models;
using ReportaCampus.Services;

namespace ReportaCampus.Pages;

// Remi arma el reporte conversando: edificio → aula → qué se dañó → resumen
public partial class AsistentePage : ContentPage
{
    private static readonly string[] Edificios = { "Sistemas", "Química", "Eléctrica", "Biblioteca" };
    private static readonly string[] Aulas = { "Aula 102", "Aula 204", "Lab. Redes", "Baños P1" };
    private static readonly string[] Danios = { "Proyector", "Computadora", "Mobiliario", "Otra cosa" };

    private readonly ObservableCollection<MensajeChat> mensajes = new();
    private int paso;                // 0 edificio · 1 aula · 2 daño · 3 resumen
    private string edificio = "", aula = "", danio = "", foto = "Sin foto";
    private bool reiniciarAlVolver = true;
    private bool ocupado;

    public AsistentePage()
    {
        InitializeComponent();
        ListaMensajes.ItemsSource = mensajes;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (reiniciarAlVolver)
            await Reiniciar();
    }

    private async Task Reiniciar()
    {
        reiniciarAlVolver = false;
        mensajes.Clear();
        paso = 0;
        edificio = aula = danio = "";
        foto = "Sin foto";
        TarjetaResumen.IsVisible = false;

        mensajes.Add(MensajeChat.Sistema($"Hoy, {DateTime.Now:HH:mm}"));
        await DecirRemi($"Hola {AppState.NombreUsuario}, te ayudo a reportarlo. ¿En qué edificio estás?", Edificios);
    }

    // Remi "escribe" medio segundo y luego responde
    private async Task DecirRemi(string texto, string[]? opciones)
    {
        MostrarOpciones(null);
        ocupado = true;
        await Task.Delay(500);
        mensajes.Add(MensajeChat.Bot(texto));
        ocupado = false;
        MostrarOpciones(opciones);
    }

    // Crea los botones de respuesta rápida dentro del FlexLayout
    private void MostrarOpciones(string[]? opciones)
    {
        Respuestas.Children.Clear();
        if (opciones is null) return;

        foreach (var opcion in opciones)
        {
            var boton = new Button
            {
                Text = opcion,
                BackgroundColor = Colors.White,
                TextColor = Paleta.VerdeAzulado,
                BorderColor = Paleta.VerdeAzulado,
                BorderWidth = 1.5,
                CornerRadius = 18,
                FontFamily = Paleta.FuenteTitulo,
                FontSize = 13,
                HeightRequest = 38,
                MinimumHeightRequest = 0,
                Padding = new Thickness(14, 0),
                Margin = new Thickness(4)
            };
            boton.Clicked += async (_, _) => await Responder(opcion);
            Respuestas.Add(boton);
        }
    }

    private async Task Responder(string texto)
    {
        texto = texto.Trim();
        if (texto.Length == 0 || ocupado || paso > 2) return;

        mensajes.Add(MensajeChat.Usuario(texto));
        switch (paso)
        {
            case 0:
                edificio = texto;
                paso = 1;
                await DecirRemi("¿Y en qué aula o laboratorio?", Aulas);
                break;
            case 1:
                aula = texto;
                paso = 2;
                await DecirRemi("Perfecto. ¿Qué se dañó?", Danios);
                break;
            case 2:
                danio = texto;
                paso = 3;
                await DecirRemi("Listo, esto es lo que voy a enviar a Mantenimiento:", null);
                MostrarResumen();
                break;
        }
    }

    private void MostrarResumen()
    {
        LblLugar.Text = $"{edificio} · {aula}";
        LblDanio.Text = danio;
        LblFoto.Text = foto;
        TarjetaResumen.IsVisible = true;
    }

    private async void OnEnviarTapped(object? sender, TappedEventArgs e) => await EnviarTexto();

    private async void OnEntryCompleted(object? sender, EventArgs e) => await EnviarTexto();

    private async Task EnviarTexto()
    {
        var texto = TxtMensaje.Text ?? "";
        TxtMensaje.Text = "";
        await Responder(texto);
    }

    // Simula adjuntar una foto (la cámara real se conecta en otra versión)
    private void OnCamaraTapped(object? sender, TappedEventArgs e)
    {
        if (foto == "Con foto") return;
        foto = "Con foto";
        mensajes.Add(MensajeChat.Usuario("Adjunté una foto del daño"));
        if (paso == 3) LblFoto.Text = foto;
    }

    private async void OnCambiarClicked(object? sender, EventArgs e) => await Reiniciar();

    private async void OnConfirmarClicked(object? sender, EventArgs e)
    {
        var reporte = AppState.CrearReporte(edificio, aula, danio, foto);
        reiniciarAlVolver = true; // la próxima vez empieza una conversación nueva
        await Shell.Current.GoToAsync($"enviado?numero={reporte.Numero}");
    }

    private async void OnVolverTapped(object? sender, TappedEventArgs e)
        => await Shell.Current.GoToAsync("//inicio");
}
